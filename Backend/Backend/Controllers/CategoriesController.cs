using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/categories")]
    public sealed class CategoriesController : NamedCatalogController<Category, short>
    {
        public CategoriesController(ApplicationDbContext db) : base(db, 64)
        {
        }

        protected override Category CreateItem(string name)
        {
            return new Category { Name = name };
        }
    }
}
