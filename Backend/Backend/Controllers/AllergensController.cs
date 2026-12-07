using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/allergens")]
    public sealed class AllergensController : NamedCatalogController<Allergen, int>
    {
        public AllergensController(ApplicationDbContext db) : base(db, 64)
        {
        }

        protected override Allergen CreateItem(string name)
        {
            return new Allergen { Name = name };
        }
    }
}
