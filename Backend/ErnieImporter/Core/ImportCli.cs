using System.Text;
using Npgsql;

namespace ErnieImporter.Core;

internal record ImportOptions(string Input, int Owner, bool Strict, bool Apply, bool UpdateNutrition, bool UpdateRoles)
{
    // For seed, the owner can be a new user whose identity is generated during the transaction.
    public int Owner { get; set; } = Owner;
}
internal delegate Task DatabaseWork(NpgsqlConnection db, NpgsqlTransaction tx);

internal record ImportCommand(string Name, Func<ImportOptions, DatabaseWork> Prepare,
    bool NeedsOwner = false, bool AllowStrict = false, bool IncludeInAll = true);

internal static class ImportCli
{
    private const string Usage = """
        dotnet run --project ErnieImporter -- <command> [options]
        Commands: foods, recipes, tags, diets, allergens, users, all (catalog only), seed (catalog + users)
        No mode       Preview the selected files offline
        --check       Check one importer against the database in read-only mode
        --apply       Commit the selected import in one transaction
        --owner ID    Required for database operations on recipes, tags or all
        --owner-login LOGIN  Select the recipe owner by exact login for seed
        --strict      Skip negative carbohydrates (foods, all or seed)
        --input PATH  Override one file (the users file for seed)
        users         Read Data/users.json or --input PATH, separately from all
        --update-nutrition  Replace supplied non-null nutrition targets and meals
        --update-roles      Change explicitly supplied roles on existing users
        """;

    public static async Task<int> RunAsync(string[] args, ImportCommand[] commands)
    {
        if (args.Length == 0 || args.Contains("--help"))
        {
            Console.WriteLine(Usage);
            return 0;
        }
        try
        {
            var name = args[0].ToLowerInvariant();
            bool all = name == "all";
            bool seed = name == "seed";
            var selected = commands.Where(c => seed || (all ? c.IncludeInAll : c.Name == name)).ToArray();
            if (selected.Length == 0) throw new InvalidDataException(Usage);
            bool needsOwner = selected.Any(c => c.NeedsOwner);
            bool allowStrict = selected.Any(c => c.AllowStrict);
            string? input = null, ownerLogin = null;
            int owner = 0;
            bool apply = false, check = false, strict = false, updateNutrition = false, updateRoles = false;
            var seen = new HashSet<string>();
            for (int i = 1; i < args.Length; i++)
            {
                if (!seen.Add(args[i])) throw new InvalidDataException(Usage);
                switch (args[i])
                {
                    case "--input" when !all && i + 1 < args.Length && !args[i+1].StartsWith("--"):
                        input = Path.GetFullPath(args[++i]);
                        break;
                    case "--owner-login" when seed && i + 1 < args.Length:
                        ownerLogin = args[++i];
                        if (string.IsNullOrWhiteSpace(ownerLogin) || ownerLogin.StartsWith("--"))
                            throw new InvalidDataException("Supply an exact login for --owner-login.");
                        break;
                    case "--owner" when needsOwner && i + 1 < args.Length:
                        if (!int.TryParse(args[++i], out owner) || owner <= 0)
                            throw new InvalidDataException("Use a positive integer from public.users.id.");
                        break;
                    case "--update-roles" when name == "users" || seed: updateRoles = true; break;
                    case "--update-nutrition" when name == "users" || seed: updateNutrition = true; break;
                    case "--strict" when allowStrict: strict = true; break;
                    case "--apply": apply = true; break;
                    case "--check": check = true; break;
                    default: throw new InvalidDataException(Usage);
                }
            }
            if (apply && check) throw new InvalidDataException("Select either --check or --apply.");
            if (seed && owner != 0 && ownerLogin != null)
                throw new InvalidDataException("Choose either --owner or --owner-login.");
            if (seed && owner == 0 && ownerLogin == null && apply)
                throw new InvalidDataException("Supply --owner-login LOGIN or --owner ID for seed.");
            if (needsOwner && !seed && owner == 0 && (check || apply))
                throw new InvalidDataException("Supply --owner with the integer public.users.id.\n" + Usage);

            if (check && (all || seed))
                throw new InvalidDataException("Use --check with a single importer. For an offline preview, omit --check and --apply.");

            // Validate every file before opening a database connection.
            var jobs = selected.Select(c =>
            {
                string? customFile = seed && c.Name != "users" ? null : input;
                string path = customFile ?? (c.Name == "users"
                    ? UserFilePath()
                    : Path.Combine(AppContext.BaseDirectory, "Data", c.Name + ".json"));
                var options = new ImportOptions(path, owner, strict, apply, updateNutrition, updateRoles);
                return (c.NeedsOwner, Options: options, Run: c.Prepare(options));
            }).ToArray();
            if (!apply && !check)
            {
                Console.WriteLine("Offline preview. No connection opened.");
                return 0;
            }

            var connection = Environment.GetEnvironmentVariable("ERNIE_CONNECTION_STRING");
            if (string.IsNullOrWhiteSpace(connection)) connection = PromptForConnection();
            NpgsqlConnectionStringBuilder settings;
            try { settings = new NpgsqlConnectionStringBuilder(connection); }
            catch (ArgumentException) { throw new InvalidDataException("Invalid Npgsql connection string."); }
            if (string.IsNullOrWhiteSpace(settings.Host) || string.IsNullOrWhiteSpace(settings.Database))
                throw new InvalidDataException("Specify Host and Database in the Npgsql connection string.");
            Console.WriteLine($"Target: {settings.Host}:{settings.Port} / {settings.Database}");
            await using var db = new NpgsqlConnection(settings.ConnectionString);
            await db.OpenAsync();
            await using var tx = await db.BeginTransactionAsync();
            if (check)
            {
                await using var readOnly = new NpgsqlCommand("SET TRANSACTION READ ONLY", db, tx);
                await readOnly.ExecuteNonQueryAsync();
            }
            else
            {
                // Take the shared catalog lock before the per-owner lock in combined runs.
                if (selected.Any(c => !c.NeedsOwner))
                {
                    await using var catalog = new NpgsqlCommand(
                        "SELECT pg_catalog.pg_advisory_xact_lock(187011, 1003)", db, tx);
                    await catalog.ExecuteNonQueryAsync();
                }
                if (seed)
                {
                    // Food references must exist before users, and users before recipes.
                    foreach (var job in jobs.Where(j => !j.NeedsOwner)) await job.Run(db, tx);
                    if (ownerLogin != null)
                    {
                        await using var lookup = new NpgsqlCommand(
                            "SELECT id FROM public.users WHERE login = $1 LIMIT 2", db, tx);
                        lookup.Parameters.AddWithValue(ownerLogin);
                        await using var reader = await lookup.ExecuteReaderAsync();
                        if (!await reader.ReadAsync())
                            throw new InvalidDataException("Owner login not found. Check the login in users.json.");
                        owner = reader.GetInt32(0);
                        if (await reader.ReadAsync())
                            throw new InvalidDataException("Duplicate owner login. Use --owner with the correct ID.");
                    }
                    foreach (var job in jobs.Where(j => j.NeedsOwner)) job.Options.Owner = owner;
                }
                if (needsOwner)
                {
                    await using var guard = new NpgsqlCommand(
                        "SELECT pg_catalog.pg_advisory_xact_lock(187012, $1)", db, tx);
                    guard.Parameters.AddWithValue(owner);
                    await guard.ExecuteNonQueryAsync();
                }
            }
            if (needsOwner)
            {
                await using var user = new NpgsqlCommand("SELECT login FROM public.users WHERE id = $1", db, tx);
                user.Parameters.AddWithValue(owner);
                if (await user.ExecuteScalarAsync() is not string login)
                    throw new InvalidDataException($"No visible user with ID {owner}.");
                Console.WriteLine($"Owner: {login} (ID {owner})");
            }

            foreach (var job in jobs)
                if (!seed || job.NeedsOwner) await job.Run(db, tx);
            if (apply)
            {
                await tx.CommitAsync();
                Console.WriteLine("Committed.");
            }
            else
            {
                await tx.RollbackAsync();
                Console.WriteLine("Check completed. No changes made.");
            }
            return 0;
        }
        catch (PostgresException ex)
        {
            Console.Error.WriteLine($"PostgreSQL {ex.SqlState}: {ex.MessageText}");
            return 1;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.Message);
            return 1;
        }
    }

    // Private user data is deliberately excluded from build and publish output.
    private static string UserFilePath()
    {
        foreach (var path in new[] { "Data/users.json", "ErnieImporter/Data/users.json" })
            if (File.Exists(path)) return Path.GetFullPath(path);
        throw new FileNotFoundException(
            "Copy Data/users.example.json to Data/users.json and replace the example values, or specify --input PATH.");
    }

    private static string PromptForConnection()
    {
        if (Console.IsInputRedirected)
            throw new InvalidOperationException("Set ERNIE_CONNECTION_STRING for noninteractive use.");
    
        Console.Write("Paste your Npgsql connection string (hidden), then press Enter: ");
        var value = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter) break;
            if (key.Key == ConsoleKey.Backspace && value.Length > 0) value.Length--;
            else if (!char.IsControl(key.KeyChar)) value.Append(key.KeyChar);
        }
        Console.WriteLine();
        return value.ToString();
    }
}
