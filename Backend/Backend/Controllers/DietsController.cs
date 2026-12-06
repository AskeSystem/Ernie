using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/diets")]
    public sealed class DietsController : NamedCatalogController<Diet, int>
    {
        public DietsController(ApplicationDbContext db) : base(db, 64)
        {
        }

        // GET: /api/diets
        [HttpGet]
        public override Task<List<NamedItem<int>>> List(CancellationToken ct)
        {
            return base.List(ct);
        }

        // GET: /api/diets/{id}
        [HttpGet("{id}")]
        public override Task<ActionResult<NamedItem<int>>> Get(int id, CancellationToken ct)
        {
            return base.Get(id, ct);
        }

        // POST: /api/diets
        [Authorize(Roles = CatalogRoles)]
        [HttpPost]
        public override Task<ActionResult<NamedItem<int>>> Create(NameRequest request, CancellationToken ct)
        {
            return base.Create(request, ct);
        }

        // PUT: /api/diets/{id}
        [Authorize(Roles = CatalogRoles)]
        [HttpPut("{id}")]
        public override Task<IActionResult> Update(int id, NameRequest request, CancellationToken ct)
        {
            return base.Update(id, request, ct);
        }

        // DELETE: /api/diets/{id}
        [Authorize(Roles = CatalogRoles)]
        [HttpDelete("{id}")]
        public override Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            return base.Delete(id, ct);
        }

        protected override Diet CreateItem(string name)
        {
            return new Diet { Name = name };
        }
    }
}
