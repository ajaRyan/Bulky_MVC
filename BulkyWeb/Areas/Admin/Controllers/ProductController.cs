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
            ProductVM Product = new()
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
                
                return View(Product);
            }

            //Jika id ada maka cari data di database untuk di update dan kembalikan view dengan data yang sudah ada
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
                //Membuat Variable rootpath yang value nya berisikan wwwroot di solution explorer
                string rootPath = _WebHostEnvironment.WebRootPath;
                if (file != null)
                {
                    //Membuat filename baru dengan code random(NewGuid) 
                    //dapatkan type file dengan cari di filename
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    //path untuk dimana/kemana menyimpan photo nya
                    string photoPath = Path.Combine(rootPath, @"Image\ProductPhoto");

                    //Menghapus photo lama
                    //if(!string.IsNullOrEmpty(obj.Product.ImgUrl))
                    //{
                    //    //Mendapatkan path dari photo lama kemudian hilangkan strip(\) di awal agar sesuai saat dihapus
                    //    string oldPath = Path.Combine(rootPath, obj.Product.ImgUrl.TrimStart('\\'));
                    //    //Delete
                    //    if (System.IO.File.Exists(oldPath))
                    //    {
                    //        System.IO.File.Delete(oldPath);
                    //    }
                            

                    //}
                    ////Menambahkan/update foto baru dan diletakan di path upload
                    //using (var upload = new FileStream(Path.Combine(photoPath, fileName), FileMode.Create))
                    //{
                    //    //Copy file nya ke folder di VS sesuai path nya
                    //    file.CopyTo(upload);
                    //}
                    ////menambahkan photo ke database table sql dan ditambahkan path folder VS nya di awal(untuk CRUD)
                    //obj.Product.ImgUrl = @"\Image\ProductPhoto\" + fileName;
                }
                if(obj.Product.ID == 0)
                {
                    _Unit.Product.Add(obj.Product);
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
        //        _Unit.Product.Remove(obj);
        //        _Unit.Save();
        //        TempData["Success"] = "Deleted Successfully";
        //        return RedirectToAction("Index");
        //    }
        //    return View();

        //}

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

            //Mencaripath dan meletakan nya ke Oldpath untuk menghapus photo lama
            //productDelete adalah data phot yang sudah ada
            //path menjadi wwwroot+productdelete
            //var oldpath = Path.Combine(_WebHostEnvironment.WebRootPath, productDelete.ImgUrl.TrimStart('\\'));
            //if(System.IO.File.Exists(oldpath))
            //{
            //    System.IO.File.Delete(oldpath);
            //}
            _Unit.Product.Remove(productDelete);
            _Unit.Save();

            return Json(new { success = true, message = "Delete Is SuccessFull" });

        }

        #endregion
    }
}