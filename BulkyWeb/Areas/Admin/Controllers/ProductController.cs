 using BulkyBook.DataAccess.Data;
using BulkyBook.DataAccess.Repository.IRepository;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;
using NuGet.Protocol.Core.Types;
using System.Collections.Generic;
using System.Linq;

namespace BulkyWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _Unit;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public ProductController(IUnitOfWork Unit, IWebHostEnvironment webHostEnvironment)
        {
            _Unit = Unit;
            _WebHostEnvironment = webHostEnvironment;
        }
        public IActionResult Index()
        {
            List<Product> objList = _Unit.Product.GetAll(IncludeProperti:"Category").ToList();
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
        public IActionResult Upsert(ProductVM obj, IFormFile file)
        {
            if(ModelState.IsValid)
            {
                string rootPath = _WebHostEnvironment.WebRootPath;
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    string photoPath = Path.Combine(rootPath, @"Image\ProductPhoto");

                    if(!string.IsNullOrEmpty(obj.Product.ImgUrl))
                    {
                        string oldPath = Path.Combine(rootPath, obj.Product.ImgUrl.TrimStart('\\'));

                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                            

                    }

                    using (var upload = new FileStream(Path.Combine(photoPath, fileName), FileMode.Create))
                    {
                        file.CopyTo(upload);
                    }

                    obj.Product.ImgUrl = @"\Image\ProductPhoto\" + fileName;
                }
                if(obj.Product.ID == 0)
                {
                    _Unit.Product.add(obj.Product);
                }
                else
                {
                    _Unit.Product.Update(obj.Product);
                }

                    _Unit.Save();
                TempData["Success"] = "Adding Successfully";

                return RedirectToAction("Index");
            }
            else
            {
                foreach (var modelState in ModelState.Values)
                {
                    foreach (var error in modelState.Errors)
                    {
                        TempData["Error"] += error.ErrorMessage + " ";
                    }
                }
            }

            return View();
        }
        
        //public IActionResult Delete(int? id)
        //{
        //    if (id == null || id == 0)
        //    {
        //        return NotFound();
        //    }
        //    var find = _Unit.Product.Get(u => u.ID == id);
        //    return View(find);
        //}
        //[HttpPost, ActionName("Delete")]
        //public IActionResult DeleteObject(int? id)
        //{
        //    Product obj = _Unit.Product.Get(u => u.ID == id);
        //    if(obj != null)
        //    {
        //        _Unit.Product.remove(obj);
        //        _Unit.Save();
        //        TempData["Success"] = "Deleted Successfully";
        //        return RedirectToAction("Index");
        //    }
        //    return View();

        //}
        #region API CALLS

        [HttpGet]
        public IActionResult GetAll()
        {
            List<Product> objList = _Unit.Product.GetAll(IncludeProperti: "Category").ToList();
            return Json(new {data = objList}) ;
        }

        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            var productDelete = _Unit.Product.Get(u => u.ID == id);
            if(productDelete == null)
            {
                return Json(new { success = false, message = "No ID Found" });
            }
            var oldpath = Path.Combine(_WebHostEnvironment.WebRootPath, productDelete.ImgUrl.TrimStart('\\'));
            if(System.IO.File.Exists(oldpath))
            {
                System.IO.File.Delete(oldpath);
            }
            _Unit.Product.remove(productDelete);
            _Unit.Save();

            return Json(new { success = true, message = "Delete Is SuccessFull" });

        }

        #endregion
    }
}