using BulkyWebRazor_Temp.Data;
using BulkyWebRazor_Temp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BulkyWebRazor_Temp.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _Db;
        public List<Category> CategoriesList { get; set; }
        public IndexModel(ApplicationDbContext Db)
        {
            _Db = Db;
        }
        public void OnGet()
        {
            CategoriesList = _Db.Categories.ToList();
        }
    }
}
