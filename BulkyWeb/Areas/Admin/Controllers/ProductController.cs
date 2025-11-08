using BulkyBook.DataAccess.Data;
using BulkyBook.DataAccess.Repository.IRepository;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.FileProviders;
using NuGet.Protocol.Core.Types;
using System.Collections.Generic;

namespace BulkyWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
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

        public IActionResult Upsert(int? id)
        {
            ProductVM Product = new()
            {
                Product = new Product(),
                ListItem = _Unit.Category.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.ID.ToString()
                }).ToList()
            };
            if (id == null || id == 0)
            {
                
                return View(Product);
            }
            else
            {
                Product.Product = _Unit.Product.Get(u => u.ID == id);
                return View(Product);
            }
        }
        [HttpPost]
        public IActionResult Upsert(Product obj, IFileInfo file)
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