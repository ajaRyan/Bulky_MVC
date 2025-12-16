 using BulkyBook.DataAccess.Data;
using BulkyBook.DataAccess.Repository.IRepository;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Authorization;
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
    [Authorize(Roles = SD.Role_Admin)]
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _Unit;
        //Interfacce yang dapat membantu mencari path wwwroot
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
        /// <summary>
        /// Crud Create dan Update digabungkan menjadi satu function
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Upsert(int? id)
        {
            //Membuat object baru dari ProductVM
            ProductVM productVM = new()
            {
                Product = new Product(),

                //Mengisi ListItem dengan data dari database Category
                ListItem = _Unit.Category.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.ID.ToString()
                }).ToList()
            };

            //Jika id null atau 0 maka kembalikan view kosong untuk create
            if (id == null || id == 0)
            {
                
                return View(productVM);
            }

            //Jika id ada maka cari data di database untuk di update dan kembalikan view dengan data yang sudah ada
            else
            {
                productVM.Product = _Unit.Product.Get(u => u.ID == id,IncludeProperti: "ProductImages");
                return View(productVM);
            }
        }
        [HttpPost]
        public IActionResult Upsert(ProductVM productVM, List<IFormFile> files)
        {
            if (ModelState.IsValid)
            {
                if (productVM.Product.ID == 0)
                {
                    _Unit.Product.Add(productVM.Product);
                }
                else
                {
                    _Unit.Product.Update(productVM.Product);
                }

                _Unit.Save();

                string wwwrootPath = _WebHostEnvironment.WebRootPath;

                if (files != null && files.Count > 0)
                {
                    foreach (IFormFile file in files)
                    {
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                        // Build folder without leading separator so Path.Combine keeps wwwrootPath
                        string productFolder = Path.Combine("Image", $"ProductPhoto-{productVM.Product.ID}");
                        string finalPath = Path.Combine(wwwrootPath, productFolder);

                        if (!Directory.Exists(finalPath))
                        {
                            Directory.CreateDirectory(finalPath);
                        }

                        string filePath = Path.Combine(finalPath, fileName);
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                        }

                        // Use forward slashes for URLs and include leading slash for URL paths
                        string imageUrl = "/" + Path.Combine(productFolder, fileName).Replace("\\", "/");

                        var productImage = new ProductImage
                        {
                            ImageUrl = imageUrl,
                            ProductID = productVM.Product.ID
                        };

                        if (productVM.Product.ProductImages == null)
                        {
                            productVM.Product.ProductImages = new List<ProductImage>();
                        }

                        productVM.Product.ProductImages.Add(productImage);

                      
                    }

                    _Unit.Product.Update(productVM.Product);
                    _Unit.Save();
                }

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
        //        _Unit.Product.Remove(obj);
        //        _Unit.Save();
        //        TempData["Success"] = "Deleted Successfully";
        //        return RedirectToAction("Index");
        //    }
        //    return View();

        //}

        public IActionResult DeleteImage(int ImageID)
        {
            var ProductImageFromDb = _Unit.ProductImage.Get(u => u.ID == ImageID);
            if (ProductImageFromDb == null)
            {
                return Json(new { success = false, message = "No Image Found" });
            }
            else
            {
                if(!string.IsNullOrEmpty(ProductImageFromDb.ImageUrl))
                {
                    var oldpath = Path.Combine(_WebHostEnvironment.WebRootPath, ProductImageFromDb.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldpath))
                    {
                        System.IO.File.Delete(oldpath);
                    }
                }
                _Unit.ProductImage.Remove(ProductImageFromDb);
                _Unit.Save();
                TempData["Success"] = "Image Deleted Successfully";
            }
            return RedirectToAction(nameof(Upsert), new { id = ProductImageFromDb.ProductID });

        }

        //Region atau Area Api Calls dilakukan
        #region API CALLS

        //Mendapatkan Data dari product kemudian convert ke format Json
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Product> objList = _Unit.Product.GetAll(IncludeProperti: "Category").ToList();
            //Mengembalikan dalam format json dan diletakan di Variable Data
            return Json(new {data = objList}) ;
        }

        //Menghapus dara dari table API
        //Http Delete bearti Action hanya bisa dipanggil dengan method typ httpDelete
        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            var productDelete = _Unit.Product.Get(u => u.ID == id);
            if(productDelete == null)
            {
                return Json(new { success = false, message = "No ID Found" });
            }

           
            // Build folder without leading separator so Path.Combine keeps wwwrootPath
            string productFolder = Path.Combine("Image", $"ProductPhoto-{id}");
            string finalPath = Path.Combine(_WebHostEnvironment.WebRootPath, productFolder);

            if (Directory.Exists(finalPath))
            {
                string[] filepath = Directory.GetFiles(finalPath);
                foreach (var file in filepath)
                {
                    System.IO.File.Delete(file);
                }

                Directory.Delete(finalPath);
            }
            _Unit.Product.Remove(productDelete);
            _Unit.Save();

            return Json(new { success = true, message = "Delete Is SuccessFull" });

        }

        #endregion
    }
}