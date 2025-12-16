using BulkyBook.DataAccess.Repository.IRepository;
using BulkyBook.Models;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace BulkyWeb.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public readonly IUnitOfWork _unitOfWork;

        public HomeController(ILogger<HomeController> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claim != null)
            {
                int count = _unitOfWork.ShoppingCart.GetAll(u => u.ApplicationUserID == claim.Value).Count();
                HttpContext.Session.SetInt32(SD.SessionCart, count);
            }

            IEnumerable<Product> productList = _unitOfWork.Product.GetAll(IncludeProperti: "Category,ProductImages");
            var culture = System.Globalization.CultureInfo.GetCultureInfo("id-ID");
            return View(productList);
        }
        public IActionResult Detail(int id)
        {
            ShopingCart Shoping = new()
            {
                Product = _unitOfWork.Product.Get(u => u.ID == id, IncludeProperti: "Category,ProductImages"),
                Count = 1,
                ProductId = id
            };

            var culture = System.Globalization.CultureInfo.GetCultureInfo("id-ID");
            return View(Shoping);
        }
        [HttpPost]
        [Authorize]
        public IActionResult Detail(ShopingCart shopingCart)
        {
            //Karna menggunakan identity kita perlu mendapatkan user id lewat claims
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var UserID = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier).Value;
            //Menetapkan UserID ke shopingCart
            shopingCart.ApplicationUserID = UserID;

            ShopingCart cartFromDB = _unitOfWork.ShoppingCart.Get(u => u.ApplicationUserID == UserID && u.ProductId == shopingCart.ProductId);
            if (cartFromDB != null)
            {
                cartFromDB.Count += shopingCart.Count;
                _unitOfWork.ShoppingCart.Update(cartFromDB);
                TempData["success"] = "Cart updated successfully";

            }
            else
            {
                //Untuk Suatu alasan entitas baru harus memiliki ID 0 karna entah kenapa memiliki value ID 4
                shopingCart.ID = 0;
                _unitOfWork.ShoppingCart.Add(shopingCart);
                //Sebelum menyimpan Session harus di update dulu agar tidak null referencenya
                _unitOfWork.Save();
                ///Memperbarui session dengan key SD.SessionCart, jadi disimpan di key data session nya
                HttpContext.Session.SetInt32(SD.SessionCart, _unitOfWork.ShoppingCart.GetAll(u => u.ApplicationUserID == UserID).Count());
                TempData["success"] = "Product added to cart successfully";
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
