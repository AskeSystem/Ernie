using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/categories")]
    public sealed class CategoriesController : NamedCatalogController<Category, short>
    {
        public CategoriesController(ApplicationDbContext db) : base(db, 64)
        {
        }

        // GET: /api/categories
        [HttpGet]
        public override Task<List<NamedItem<short>>> List(CancellationToken ct)
        {
            return base.List(ct);
        }

        // GET: /api/categories/{id}
        [HttpGet("{id}")]
        public override Task<ActionResult<NamedItem<short>>> Get(short id, CancellationToken ct)
        {
            return base.Get(id, ct);
        }

        // POST: /api/categories
        [Authorize(Roles = CatalogRoles)]
        [HttpPost]
        public override Task<ActionResult<NamedItem<short>>> Create(NameRequest request, CancellationToken ct)
        {
            return base.Create(request, ct);
        }

        // PUT: /api/categories/{id}
        [Authorize(Roles = CatalogRoles)]
        [HttpPut("{id}")]
        public override Task<IActionResult> Update(short id, NameRequest request, CancellationToken ct)
        {
            return base.Update(id, request, ct);
        }

        // DELETE: /api/categories/{id}
        [Authorize(Roles = CatalogRoles)]
        [HttpDelete("{id}")]
        public override Task<IActionResult> Delete(short id, CancellationToken ct)
        {
            return base.Delete(id, ct);
        }

        protected override Category CreateItem(string name)
        {
            return new Category { Name = name };
        }
    }
}
