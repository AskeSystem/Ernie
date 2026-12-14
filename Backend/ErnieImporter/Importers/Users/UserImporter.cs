using ErnieImporter.Core;
using Npgsql;
using NpgsqlTypes;

namespace ErnieImporter.Importers.Users;

internal static class UserImporter
{
    public static DatabaseWork Prepare(ImportOptions options)
    {
        var rows = UserFile.Read(options.Input);
        Console.WriteLine($"Users: {rows.Length}. Nutrition profiles: {rows.Count(u => u.NutritionProfile != null)}.");
        Console.WriteLine($"Requested links: {rows.Sum(u => u.Allergens?.Length ?? 0)} allergens, " +
            $"{rows.Sum(u => u.Diets?.Length ?? 0)} diets, {rows.Sum(u => u.AvoidedFoods?.Length ?? 0)} avoided foods.");
        if (rows.Any(r => r.SupabaseUserId == UserFile.ExampleId))
            Console.WriteLine("Example UUID detected. Use the real Auth UUID for a live account.");
        Console.WriteLine($"Explicit roles: {rows.Count(r => r.Role != null)}. " +
            (options.UpdateRoles ? "Existing roles can change." : "Existing roles are preserved."));
        Console.WriteLine(options.UpdateNutrition
            ? "Existing profiles: update supplied non-null fields."
            : "Existing profiles: fill missing targets only. Existing preferences are preserved.");
        return (db, tx) => new Writer(db, tx, options).RunAsync(rows);
    }

    private sealed class Writer(NpgsqlConnection db, NpgsqlTransaction tx, ImportOptions options)
    {
        private NpgsqlCommand Command(string sql, params object[] values)
        {
            var cmd = new NpgsqlCommand(sql, db, tx);
            foreach (var value in values) cmd.Parameters.AddWithValue(value);
            return cmd;
        }

        public async Task RunAsync(UserRow[] rows)
        {
            // Validate identity and food references before the first write.
            var existing = await MatchAccounts(rows);
            var changes = await PlanRoles(rows, existing);
            var foods = await MatchFoods(rows.SelectMany(r => r.AvoidedFoods ?? []).Distinct().ToArray());
            Console.WriteLine($"New users: {rows.Length - existing.Count}. Existing: {existing.Count}.");
            var allergens = await EnsureNames(rows.SelectMany(r => r.Allergens ?? []), true);
            var diets = await EnsureNames(rows.SelectMany(r => r.Diets ?? []), false);
            int createdProfiles = 0, changedProfiles = 0, links = 0;
            foreach (var row in rows)
            {
                int? id = existing.TryGetValue(row.SupabaseUserId, out var current) ? current : null;
                if (options.Apply && !id.HasValue)
                {
                    // Leaving the column out preserves its PostgreSQL default.
                    await using var insert = Command(row.Role is null
                        ? "INSERT INTO public.users (login, supabase_user_id) VALUES ($1, $2) RETURNING id"
                        : "INSERT INTO public.users (login, supabase_user_id, role) VALUES ($1, $2, $3) RETURNING id",
                        row.Login, row.SupabaseUserId);
                    if (row.Role != null) insert.Parameters.AddWithValue(NpgsqlDbType.Unknown, row.Role);
                    id = (int)(await insert.ExecuteScalarAsync())!;
                }
                else if (options.Apply && id is int userId && changes.TryGetValue(userId, out var previous))
                {
                    // A concurrent role or identity change must not be overwritten.
                    await using var change = Command("""
                        UPDATE public.users SET role = $5
                        WHERE id = $1 AND supabase_user_id = $2 AND login = $3
                          AND role::text IS NOT DISTINCT FROM $4
                        """, userId, row.SupabaseUserId, row.Login);
                    change.Parameters.AddWithValue(NpgsqlDbType.Text, (object?)previous ?? DBNull.Value);
                    change.Parameters.AddWithValue(NpgsqlDbType.Unknown, row.Role!);
                    if (await change.ExecuteNonQueryAsync() != 1)
                        throw new InvalidOperationException("The account or role changed. Check the file and retry.");
                }
                if (row.NutritionProfile is { } profile)
                {
                    var (created, changed) = await SaveProfile(id, profile);
                    createdProfiles += created;
                    changedProfiles += changed;
                }
                links += await AddLinks(id, "users_to_allergens", "allergen_id",
                    (row.Allergens ?? []).Select(x => allergens[x]).ToArray());
                links += await AddLinks(id, "users_to_diets", "diet_id",
                    (row.Diets ?? []).Select(x => diets[x]).ToArray());
                links += await AddLinks(id, "avoided_food", "food_id",
                    (row.AvoidedFoods ?? []).Select(x => foods[x]).ToArray());
            }
            Console.WriteLine($"New profiles: {createdProfiles}. Changed profiles: {changedProfiles}. New preference links: {links}.");
        }

        private async Task<Dictionary<int, string?>> PlanRoles(UserRow[] rows, Dictionary<Guid, int> existing)
        {
            var changes = new Dictionary<int, string?>();
            await using var metadata = Command("""
                SELECT attnotnull AND NOT atthasdef
                FROM pg_catalog.pg_attribute
                WHERE attrelid = 'public.users'::regclass AND attname = 'role' AND NOT attisdropped
                """);
            var required = await metadata.ExecuteScalarAsync();
            if (required == null)
            {
                if (rows.Any(r => r.Role != null))
                    throw new InvalidDataException("Column public.users.role is missing. Apply the role migration first.");
                return changes;
            }
            if (required is true && rows.Any(r => r.Role == null && !existing.ContainsKey(r.SupabaseUserId)))
                throw new InvalidDataException("public.users.role is required and has no default. Supply role for each new user.");

            var supplied = rows.Where(r => r.Role != null).ToArray();
            if (supplied.Length == 0) return changes;
            // Decode values with the actual column type, even in a read-only check.
            // Existing account roles are compared using the database's canonical text.
            await using var compare = Command("""
                SELECT u.id, u.role::text,
                       (jsonb_populate_record(NULL::public.users, jsonb_build_object('role', r.value))).role::text
                FROM unnest($1::uuid[], $2::text[]) AS r(uuid, value)
                LEFT JOIN public.users u ON u.supabase_user_id = r.uuid
                """, supplied.Select(r => r.SupabaseUserId).ToArray(), supplied.Select(r => r.Role!).ToArray());
            await using var reader = await compare.ExecuteReaderAsync();
            int differences = 0;
            while (await reader.ReadAsync())
            {
                if (reader.IsDBNull(0)) continue;
                string? current = reader.IsDBNull(1) ? null : reader.GetString(1);
                if (current == reader.GetString(2)) continue;
                differences++;
                if (options.UpdateRoles) changes.Add(reader.GetInt32(0), current);
            }
            Console.WriteLine($"Existing role changes planned: {changes.Count}. " +
                $"Differences skipped: {differences - changes.Count}.");
            return changes;
        }

        private async Task<Dictionary<Guid, int>> MatchAccounts(UserRow[] rows)
        {
            var byUuid = rows.ToDictionary(r => r.SupabaseUserId);
            var byLogin = rows.ToDictionary(r => r.Login, StringComparer.OrdinalIgnoreCase);
            var result = new Dictionary<Guid, int>();
            await using var cmd = Command("""
                SELECT id, login, supabase_user_id FROM public.users
                WHERE supabase_user_id = ANY($1)
                   OR lower(login) IN (SELECT lower(t.name) FROM unnest($2::text[]) AS t(name))
                """, byUuid.Keys.ToArray(), byLogin.Keys.ToArray());
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                string login = reader.GetString(1);
                var uuid = reader.GetGuid(2);
                if (!byUuid.TryGetValue(uuid, out var row) || !string.Equals(row.Login, login, StringComparison.Ordinal))
                    throw new InvalidDataException("A login or UUID conflicts with an existing user. Check the exact login and Supabase UUID together.");
                result.Add(uuid, reader.GetInt32(0));
            }
            return result;
        }

        private async Task<Dictionary<AvoidedFood, long>> MatchFoods(AvoidedFood[] required)
        {
            var matches = new Dictionary<AvoidedFood, long>();
            if (required.Length == 0) return matches;
            await using var cmd = Command("""
                SELECT f.name, c.name, f.id FROM public.food f
                JOIN public.category c ON c.id = f.category_id
                WHERE f.name = ANY($1)
                """, (object)required.Select(f => f.Food).ToArray());
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var key = new AvoidedFood(reader.GetString(0), reader.GetString(1));
                if (!matches.TryAdd(key, reader.GetInt64(2))) matches[key] = 0;
            }
            foreach (var item in required)
                if (matches.GetValueOrDefault(item) == 0)
                    throw new InvalidDataException($"Missing or ambiguous avoided food: {item.Food} / {item.Category}. Import foods first or correct the name.");
            return matches;
        }

        private async Task<Dictionary<string, int>> EnsureNames(IEnumerable<string> source, bool allergen)
        {
            string table = allergen ? "allergens" : "diets";
            var requested = source.ToHashSet(StringComparer.OrdinalIgnoreCase);
            var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            if (requested.Count == 0) return result;
            await using var query = Command($"SELECT id, name FROM public.{table}");
            await using (var reader = await query.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    string name = reader.GetString(1);
                    if (requested.Contains(name) && !result.TryAdd(name, reader.GetInt32(0)))
                        throw new InvalidDataException($"Ambiguous name in {table}: {name}.");
                }
            }

            var missing = requested.Where(x => !result.ContainsKey(x)).ToArray();
            Console.WriteLine($"New {table}: {missing.Length}.");
            if (!options.Apply)
            {
                // In check mode an absent label always represents a new link.
                foreach (var name in missing) result.Add(name, 0);
            }
            else if (missing.Length > 0)
            {
                await using var insert = Command($"""
                    INSERT INTO public.{table} (name) SELECT unnest($1::text[]) RETURNING name, id
                    """, (object)missing);
                await using var reader = await insert.ExecuteReaderAsync();
                while (await reader.ReadAsync()) result.Add(reader.GetString(0), reader.GetInt32(1));
            }
            return result;
        }

        private async Task<(int Created, int Changed)> SaveProfile(int? owner, NutritionProfile input)
        {
            NutritionProfile? current = null;
            if (owner.HasValue)
            {
                var sql = """
                    SELECT daily_calories_target, daily_proteins_target_g, daily_fats_target_g,
                           daily_carbohydrates_target_g, meals_per_day
                    FROM public.nutrition_profile WHERE owner_id = $1
                    """;
                await using var get = Command(sql, owner.Value);
                await using var reader = await get.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    decimal? Value(int i) => reader.IsDBNull(i) ? null : reader.GetDecimal(i);
                    current = new(Value(0), Value(1), Value(2), Value(3), reader.GetInt32(4));
                }
            }
            decimal? Merge(decimal? original, decimal? supplied) =>
                options.UpdateNutrition ? supplied ?? original : original ?? supplied;
            var target = new NutritionProfile(
                Merge(current?.DailyCaloriesTarget, input.DailyCaloriesTarget),
                Merge(current?.DailyProteinsTargetG, input.DailyProteinsTargetG),
                Merge(current?.DailyFatsTargetG, input.DailyFatsTargetG),
                Merge(current?.DailyCarbohydratesTargetG, input.DailyCarbohydratesTargetG),
                current is null || options.UpdateNutrition || current.MealsPerDay == 0
                    ? input.MealsPerDay ?? current?.MealsPerDay ?? 0 : current.MealsPerDay);
            if (current == target) return (0, 0);
            if (options.Apply)
            {
                const string insert = """
                    INSERT INTO public.nutrition_profile
                    (owner_id, daily_calories_target, daily_proteins_target_g, daily_fats_target_g,
                     daily_carbohydrates_target_g, meals_per_day)
                    VALUES ($1, $2, $3, $4, $5, $6)
                    """;
                // Abort if another writer edited the profile after we read it.
                const string update = """
                    UPDATE public.nutrition_profile SET daily_calories_target=$2, daily_proteins_target_g=$3,
                        daily_fats_target_g=$4, daily_carbohydrates_target_g=$5, meals_per_day=$6
                    WHERE owner_id=$1 AND daily_calories_target IS NOT DISTINCT FROM $7
                      AND daily_proteins_target_g IS NOT DISTINCT FROM $8
                      AND daily_fats_target_g IS NOT DISTINCT FROM $9
                      AND daily_carbohydrates_target_g IS NOT DISTINCT FROM $10 AND meals_per_day=$11
                    """;
                await using var cmd = Command(current is null ? insert : update, owner!.Value);
                void AddValues(NutritionProfile p)
                {
                    foreach (var value in new[] { p.DailyCaloriesTarget, p.DailyProteinsTargetG,
                                 p.DailyFatsTargetG, p.DailyCarbohydratesTargetG })
                        cmd.Parameters.AddWithValue(NpgsqlDbType.Numeric, (object?)value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue(p.MealsPerDay!.Value);
                }
                AddValues(target);
                if (current != null) AddValues(current);
                if (await cmd.ExecuteNonQueryAsync() != 1)
                    throw new InvalidOperationException("The nutrition profile changed during import. Recheck and retry.");
            }
            return current is null ? (1, 0) : (0, 1);
        }

        private async Task<int> AddLinks<T>(int? owner, string table, string key, T[] ids)
        {
            // Table and column names are constants from RunAsync. All values are parameters.
            if (ids.Length == 0 || !owner.HasValue) return ids.Length;
            string sql = options.Apply
                ? $"INSERT INTO public.{table} (user_id, {key}) SELECT $1, unnest($2) ON CONFLICT DO NOTHING"
                : $"SELECT count(*) FROM public.{table} WHERE user_id = $1 AND {key} = ANY($2)";
            await using var cmd = Command(sql, owner.Value, ids);
            if (options.Apply) return await cmd.ExecuteNonQueryAsync();
            return ids.Length - (int)(long)(await cmd.ExecuteScalarAsync())!;
        }
    }
}
