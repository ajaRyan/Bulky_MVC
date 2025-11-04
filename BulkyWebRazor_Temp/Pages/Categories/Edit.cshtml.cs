using BulkyWebRazor_Temp.Data;
using BulkyWebRazor_Temp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BulkyWebRazor_Temp.Pages.Categories
{
    [BindProperties]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext? _Db;
        public Category Categories { get; set; }

        public EditModel(ApplicationDbContext Db)
        {
            _Db = Db;
        }
        public void OnGet(int? id)
        {
            if (id != null && id != 0)
            {
                Categories = _Db.Categories.FirstOrDefault(u => u.ID == id);
            }
        }

        public IActionResult OnPost()
        {
           if(ModelState.IsValid)
            {
                _Db.Categories.Update(Categories);
                _Db.SaveChanges();
                TempData["Success"] = "Data Edit Susscessfuly";
                return RedirectToPage("Index");
           }
            return Page();
        }
    }
}
