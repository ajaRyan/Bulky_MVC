using BulkyWebRazor_Temp.Data;
using BulkyWebRazor_Temp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BulkyWebRazor_Temp.Pages
{
    [BindProperties]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _Db;
        public Category Category { get; set; }
        public DeleteModel(ApplicationDbContext Db)
        {
            _Db = Db;
        }
        public void OnGet(int? id)
        {
            if (id != null || id != 0)
            {
                Category = _Db.Categories.Find(id);
            }
        }
        public IActionResult OnPost()
        {
            Category? obj = _Db.Categories.Find(Category.ID);
            if (obj == null)
            {
                return NotFound();
            }
            _Db.Categories.Remove(obj);
            _Db.SaveChanges();
            TempData["Success"] = "Delete Successfully";
            return RedirectToPage("Index");
        }
    }
}
