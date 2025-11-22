
using BulkyBook.Models;
using BulkyBook.DataAccess.Data;
using BulkyBook.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BulkyBook.Utility;

namespace BulkyWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class CategoryController : Controller
    {
        //Implementasikan Crud Dengan Interface  generic untuk mempermudah
        //Method yang digunakan berasal dari Interface dan implementasi nya di CategoryReposiotry Class
        private readonly IUnitOfWork _Unit;
        public CategoryController(IUnitOfWork Unit)
        {
            _Unit = Unit;
        }
        public IActionResult Index()
        {
            List<Category> objCategoryList = _Unit.Category.GetAll().ToList();
            return View(objCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }
        //Membuat Logika Crud(Add) dengan membuat Interface HttpPost dengan Name yang sama dengan Action Create agar .net tahu method mana yang di panggil
        [HttpPost]
        public IActionResult Create(Category obj) 
        {
            if (obj.Name == obj.DisplayOrder.ToString())
            {
                //ModelState Method AddModelError Mirip MessageBox di Winform, Key Parameter di dapat dari Property Model(name == obj.Name)
                ModelState.AddModelError("name", "The Display Order cannot exactly match the Name.");
            }
            if (ModelState.IsValid)
            {
                _Unit.Category.add(obj);
                _Unit.Save();
                TempData["Success"] = "Adding Successfully";
                return RedirectToAction("Index");
            }
            return View();
           
        }
        //Nilai yang di lempar dari page Index(pakai asp-route) di diterima lewat paramter Id
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            //filter Linq kek biasa
            Category? categoryFromDbFirst = _Unit.Category.Get(u => u.ID == id);
            //melempar value yang telah difilter ke view
            return View(categoryFromDbFirst);
        }
        [HttpPost]
        public IActionResult Edit(Category obj)
        {
           
            if (ModelState.IsValid)
            {
                _Unit.Category.Update(obj);
                _Unit.Save();
                TempData["Success"] = "Edit Successfully";
                return RedirectToAction("Index");
            }
            return View();

        }
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            //filter Linq kek biasa
            Category? categoryFromDbFirst = _Unit.Category.Get(u => u.ID == id);
            //melempar value yang telah difilter ke view
            return View(categoryFromDbFirst);
        }

        //KeyWoard ActionName digunakan untuk menandakan bahwa action tersebut memiliki nama Delete walau nama nya berbeda
        [HttpPost,ActionName("Delete")]
        public IActionResult DeletePost(int? id)
        {
            Category? obj = _Unit.Category.Get(u => u.ID == id);
            if(obj == null)
            {
                return NotFound();
            }
            _Unit.Category.remove(obj);
            _Unit.Save();
            TempData["Success"] = "Delete Successfully";
            return RedirectToAction("Index");
        }
    }
}
