using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/diets")]
    public sealed class DietsController : NamedCatalogController<Diet, int>
    {
        public DietsController(ApplicationDbContext db) : base(db, 64)
        {
        }

        protected override Diet CreateItem(string name)
        {
            return new Diet { Name = name };
        }
    }
}
