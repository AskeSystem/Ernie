using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/allergens")]
    public sealed class AllergensController : NamedCatalogController<Allergen, int>
    {
        public AllergensController(ApplicationDbContext db) : base(db, 64)
        {
        }

        // GET: /api/allergens
        [HttpGet]
        public override Task<List<NamedItem<int>>> List(CancellationToken ct)
        {
            return base.List(ct);
        }

        // GET: /api/allergens/{id}
        [HttpGet("{id}")]
        public override Task<ActionResult<NamedItem<int>>> Get(int id, CancellationToken ct)
        {
            return base.Get(id, ct);
        }

        // POST: /api/allergens
        [Authorize(Roles = CatalogRoles)]
        [HttpPost]
        public override Task<ActionResult<NamedItem<int>>> Create(NameRequest request, CancellationToken ct)
        {
            return base.Create(request, ct);
        }

        // PUT: /api/allergens/{id}
        [Authorize(Roles = CatalogRoles)]
        [HttpPut("{id}")]
        public override Task<IActionResult> Update(int id, NameRequest request, CancellationToken ct)
        {
            return base.Update(id, request, ct);
        }

        // DELETE: /api/allergens/{id}
        [Authorize(Roles = CatalogRoles)]
        [HttpDelete("{id}")]
        public override Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            return base.Delete(id, ct);
        }

        protected override Allergen CreateItem(string name)
        {
            return new Allergen { Name = name };
        }
    }
}
