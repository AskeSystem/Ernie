using System.ComponentModel.DataAnnotations;
using System.Data;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [Route("api/tags")]
    public sealed class TagsController : CurrentUserController
    {
        private readonly ApplicationDbContext _db;

        public TagsController(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        private IQueryable<RecipeTag> MyLinks
        {
            get
            {
                return _db.RecipeTags.Where(t => t.Recipe.OwnerId == CurrentUserId);
            }
        }

        private IQueryable<Tag> MyTags
        {
            get
            {
                return _db.Tags.Where(t => MyLinks.Any(link => link.TagId == t.Id));
            }
        }

        // GET: /api/tags
        [HttpGet]
        public Task<List<NamedItem<int>>> List(CancellationToken ct)
        {
            return MyTags.OrderBy(t => t.Name).ThenBy(t => t.Id)
                .Select(t => new NamedItem<int>(t.Id, t.Name)).ToListAsync(ct);
        }

        // GET: /api/tags/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<NamedItem<int>>> Get(int id, CancellationToken ct)
        {
            var tag = await MyTags.SingleOrDefaultAsync(t => t.Id == id, ct);
            if (tag is null)
            {
                return NotFound();
            }

            return Ok(new NamedItem<int>(tag.Id, tag.Name));
        }

        // POST: /api/tags
        [HttpPost]
        public async Task<ActionResult<NamedItem<int>>> Create(CreateTagRequest request, CancellationToken ct)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            if (!await RecipeFields.ActiveRecipes(_db).AnyAsync(r => r.Id == request.RecipeId && r.OwnerId == CurrentUserId, ct))
            {
                return NotFound("Recipe not found.");
            }

            var name = request.Name.Trim();
            // Ignore case within this collection only. Sharing requires identical spelling.
            var tag = await TagNames.Matching(_db, name)
                .Where(t => MyLinks.Any(link => link.TagId == t.Id))
                .OrderBy(t => t.Id).FirstOrDefaultAsync(ct);
            var inCollection = tag is not null;
            tag ??= await _db.Tags.SingleOrDefaultAsync(t => t.Name == name, ct) ?? new Tag { Name = name };

            if (!inCollection || !await MyLinks.AnyAsync(link => link.TagId == tag.Id && link.RecipeId == request.RecipeId, ct))
            {
                _db.RecipeTags.Add(new RecipeTag { RecipeId = request.RecipeId, Tag = tag });
                await _db.SaveChangesAsync(ct);
            }

            await tx.CommitAsync(ct);
            var result = new NamedItem<int>(tag.Id, tag.Name);
            return inCollection ? Ok(result) : CreatedAtAction(nameof(Get), new { tag.Id }, result);
        }

        // PUT: /api/tags/{id}
        [HttpPut("{id:int}")]
        public async Task<ActionResult<NamedItem<int>>> Rename(int id, NameRequest request, CancellationToken ct)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var tag = await MyTags.SingleOrDefaultAsync(t => t.Id == id, ct);
            if (tag is null)
            {
                return NotFound();
            }

            var name = request.Name.Trim();
            if (tag.Name == name)
            {
                return Ok(new NamedItem<int>(tag.Id, tag.Name));
            }

            var matches = TagNames.Matching(_db, name);
            if (await matches.AnyAsync(t => t.Id != id && MyLinks.Any(link => link.TagId == t.Id), ct))
            {
                return Conflict("That tag already exists in your collection.");
            }

            // The current schema shares name rows. Move only this user's links when the old or new name is shared.
            var target = await _db.Tags.SingleOrDefaultAsync(t => t.Name == name, ct);
            var shared = await _db.RecipeTags.AnyAsync(t => t.TagId == id && t.Recipe.OwnerId != CurrentUserId, ct);
            if (target is null && !shared)
            {
                tag.Name = name;
                target = tag;
            }
            else
            {
                target ??= new Tag { Name = name };
                var links = await MyLinks.Where(t => t.TagId == id).ToListAsync(ct);
                _db.RecipeTags.RemoveRange(links);
                _db.RecipeTags.AddRange(links.Select(t => new RecipeTag { RecipeId = t.RecipeId, Tag = target }));
                if (!shared)
                {
                    _db.Tags.Remove(tag);
                }
            }

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return Ok(new NamedItem<int>(target.Id, target.Name));
        }

        // DELETE: /api/tags/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            if (await MyLinks.Where(t => t.TagId == id).ExecuteDeleteAsync(ct) == 0)
            {
                return NotFound();
            }

            await _db.Tags.Where(t => t.Id == id && !_db.RecipeTags.Any(link => link.TagId == id)).ExecuteDeleteAsync(ct);
            await tx.CommitAsync(ct);
            return NoContent();
        }
    }

    internal static class TagNames
    {
        public static IQueryable<Tag> Matching(ApplicationDbContext db, string name)
        {
            // PostgreSQL folds the parameter and the stored name using the same rules.
            return db.Tags.FromSqlInterpolated(
                $"SELECT * FROM public.tags WHERE lower(name) = lower({name})");
        }

        public static IQueryable<string> DistinctInputs(ApplicationDbContext db, string[] names)
        {
            // Keep the first submitted spelling for each database-folded name, including new tags.
            return db.Database.SqlQuery<string>($"""
                SELECT DISTINCT ON (lower(n.name)) n.name AS "Value"
                FROM unnest({names}::text[]) WITH ORDINALITY AS n(name, pos)
                ORDER BY lower(n.name), n.pos
                """);
        }
    }

    public sealed record CreateTagRequest([Required, MaxLength(128)] string Name, long RecipeId);
}
