using BulkyBook.DataAccess.Repository.IRepository;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
        public IActionResult Index(string? search, int? categoryId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                int count = _unitOfWork.ShoppingCart.GetAll(u => u.ApplicationUserID == userId).Count();
                HttpContext.Session.SetInt32(SD.SessionCart, count);
            }

            IEnumerable<Product> productList = _unitOfWork.Product.GetAll(IncludeProperti: "Category");
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                productList = productList.Where(p => p.CategoryID == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                productList = productList.Where(p =>
                    p.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    p.Author.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    p.ISBN.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            var viewModel = new HomeCatalogVM
            {
                Products = productList.ToList(),
                Categories = _unitOfWork.Category.GetAll()
                    .OrderBy(c => c.DisplayOrder)
                    .Select(c => new SelectListItem
                    {
                        Text = c.Name,
                        Value = c.ID.ToString(),
                        Selected = categoryId == c.ID
                    }),
                SearchQuery = search,
                SelectedCategoryId = categoryId
            };

            return View(viewModel);
        }
        public IActionResult Detail(int id)
        {
            var product = _unitOfWork.Product.Get(u => u.ID == id, IncludeProperti: "Category");
            if (product == null)
            {
                return NotFound();
            }

            ShopingCart shopping = new()
            {
                Product = product,
                Count = 1,
                ProductId = id
            };

            return View(shopping);
        }
        [HttpPost]
        [Authorize]
        public IActionResult Detail(ShopingCart shopingCart)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            shopingCart.ApplicationUserID = userId;

            ShopingCart? cartFromDb = _unitOfWork.ShoppingCart.Get(u => u.ApplicationUserID == userId && u.ProductId == shopingCart.ProductId);
            if (cartFromDb != null)
            {
                cartFromDb.Count += shopingCart.Count;
                _unitOfWork.ShoppingCart.Update(cartFromDb);
                _unitOfWork.Save();
                TempData["success"] = "Cart updated successfully";
            }
            else
            {
                shopingCart.ID = 0;
                _unitOfWork.ShoppingCart.Add(shopingCart);
                _unitOfWork.Save();
                HttpContext.Session.SetInt32(SD.SessionCart, _unitOfWork.ShoppingCart.GetAll(u => u.ApplicationUserID == userId).Count());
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
