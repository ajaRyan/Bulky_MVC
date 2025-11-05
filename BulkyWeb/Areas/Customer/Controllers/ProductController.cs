using BulkyBook.DataAccess.Data;
using BulkyBook.DataAccess.Repository.IRepository;
using BulkyBook.Models;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;

namespace BulkyWeb.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _Unit;
        public ProductController(IUnitOfWork Unit)
        {
            _Unit = Unit;
        }
        public IActionResult Index()
        {
            List<Product> objList = _Unit.Product.GetAll().ToList();
            return View(objList);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product obj)
        {
            if(ModelState.IsValid)
            {
                _Unit.Product.add(obj);
                _Unit.Save();
                TempData["Success"] = "Adding Successfully";

                return RedirectToAction("Index");
            }
            else
            {
                TempData["Error"] = "Adding Successfully";

            }

            return View();
        }
        public IActionResult Edit(int? id)
        {
            if(id == null || id == 0)
            {
                return NotFound();
            }
            var find = _Unit.Product.Get(u => u.ID == id);
            return View(find);
        }
        [HttpPost]
        public IActionResult Edit(Product obj)
        {
            if(ModelState.IsValid)
            {
                _Unit.Product.Update(obj);
                _Unit.Save();
                TempData["Success"] = "Updated Successfully";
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
            var find = _Unit.Product.Get(u => u.ID == id);
            return View(find);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteObject(int? id)
        {
            Product obj = _Unit.Product.Get(u => u.ID == id);
            if(obj != null)
            {
                _Unit.Product.remove(obj);
                _Unit.Save();
                TempData["Success"] = "Deleted Successfully";
                return RedirectToAction("Index");
            }
            return View();

        }
    }
}