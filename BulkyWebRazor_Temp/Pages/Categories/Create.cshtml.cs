using BulkyWebRazor_Temp.Data;
using BulkyWebRazor_Temp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BulkyWebRazor_Temp.Pages.Categories
{ 
    [BindProperties]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _Db;
       
        public Category Categories { get; set; }
        public CreateModel(ApplicationDbContext Db)
        {
            _Db = Db;
        }
        public void OnGet()
        {

        }

        public IActionResult OnPost()
        {
            _Db.Categories.Add(Categories);
            _Db.SaveChanges();
            TempData["Success"] = "Data Create Susscessfuly";
            return RedirectToPage("Index");
        }
    }
}
