using System.ComponentModel.DataAnnotations;
using Backend.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    public abstract class NamedCatalogController<TEntity, TKey> : ApiControllerBase
        where TEntity : class
        where TKey : struct
    {
        private readonly ApplicationDbContext _db;
        private readonly int _nameLimit;

        protected NamedCatalogController(ApplicationDbContext db, int nameLimit)
        {
            _db = db;
            _nameLimit = nameLimit;
        }

        protected abstract TEntity CreateItem(string name);
        private NamedItem<TKey> ToDto(TEntity item)
        {
            var entry = _db.Entry(item);
            var id = entry.Property<TKey>("Id").CurrentValue;
            var name = entry.Property<string>("Name").CurrentValue;
            return new NamedItem<TKey>(id, name);
        }

        [HttpGet]
        public virtual async Task<List<NamedItem<TKey>>> List(CancellationToken ct)
        {
            return await _db.Set<TEntity>()
                .OrderBy(item => EF.Property<string>(item, "Name"))
                .Select(item => new NamedItem<TKey>(
                    EF.Property<TKey>(item, "Id"),
                    EF.Property<string>(item, "Name")))
                .ToListAsync(ct);
        }

        [HttpGet("{id}")]
        public virtual async Task<ActionResult<NamedItem<TKey>>> Get(TKey id, CancellationToken ct)
        {
            var item = await _db.Set<TEntity>().FindAsync([id], ct);
            if (item is null)
            {
                return NotFound();
            }

            return Ok(ToDto(item));
        }

        [Authorize(Roles = CatalogRoles)]
        [HttpPost]
        public virtual async Task<ActionResult<NamedItem<TKey>>> Create(NameRequest request, CancellationToken ct)
        {
            var name = request.Name.Trim();
            if (name.Length > _nameLimit)
            {
                return BadRequest($"Name must be at most {_nameLimit} characters.");
            }

            var item = CreateItem(name);
            _db.Add(item);
            await _db.SaveChangesAsync(ct);
            var dto = ToDto(item);
            return CreatedAtAction(nameof(Get), new { dto.Id }, dto);
        }

        [Authorize(Roles = CatalogRoles)]
        [HttpPut("{id}")]
        public virtual async Task<IActionResult> Update(TKey id, NameRequest request, CancellationToken ct)
        {
            var name = request.Name.Trim();
            if (name.Length > _nameLimit)
            {
                return BadRequest($"Name must be at most {_nameLimit} characters.");
            }

            var item = await _db.Set<TEntity>().FindAsync([id], ct);
            if (item is null)
            {
                return NotFound();
            }

            _db.Entry(item).Property<string>("Name").CurrentValue = name;
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        [Authorize(Roles = CatalogRoles)]
        [HttpDelete("{id}")]
        public virtual async Task<IActionResult> Delete(TKey id, CancellationToken ct)
        {
            var item = await _db.Set<TEntity>().FindAsync([id], ct);
            if (item is null)
            {
                return NotFound();
            }

            _db.Remove(item);
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }
    }

    public sealed record NamedItem<TKey>(TKey Id, string Name);
    public sealed record NameRequest([Required, MaxLength(128)] string Name);
}
