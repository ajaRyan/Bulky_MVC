using BulkyBook.DataAccess.Repository.IRepository;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BulkyWeb.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
    public class CartController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        /// <summary>
        /// Membuat properti Binding untuk ShoppingCartVM
        /// Agar Value di view bisa di bind ke properti ini tanpa harus membuat instance baru dan mencari ID yang sesuai
        /// </summary>
        [BindProperty]
        public ShoppingCartVM ShoppingCartVM { get; set; }
        public CartController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            ShoppingCartVM = new()
            {
                CartList = _unitOfWork.ShoppingCart.GetAll(u => u.ApplicationUserID == userId, IncludeProperti: "Product"),
                //OrderHeader diinisialisasi agar tidak null reference exception
                OrderHeader = new()
            };

            foreach (var cart in ShoppingCartVM.CartList)
            {
                //Price Adalah properti Non-Mapped yang ada di model ShopingCart
                //Untuk menyimpan harga berdasarkan quantity
                cart.Price = getPriceBasedOnQuantity(cart);
                ShoppingCartVM.OrderHeader.OrderTotal += (cart.Price * cart.Count);
            }
            //Yang dikembalikan ke view adalah ShoppingCartVM yang sudah berisi list cart Dan total order dan object OrderHeader
            return View(ShoppingCartVM);
        }
        /// <summary>
        /// Membuat fungsi untuk mendapatkan harga berdasarkan jumlah item dalam keranjang
        /// </summary>
        /// <param name="cart"></param>
        /// <returns></returns>
        private double getPriceBasedOnQuantity(ShopingCart cart)
        {
            if (cart.Count <= 50)
            {
                return cart.Product.price;
            }
            else
            {
                if (cart.Count <= 100)
                {
                    return cart.Product.Price50;
                }
                else
                {
                    return cart.Product.Price100;
                }
            }
        }

        /// <summary>
        /// Menampilkan halaman summary sebelum checkout
        /// </summary>
        /// <returns></returns>
        public IActionResult Summary()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var cartItems = _unitOfWork.ShoppingCart.GetAll(u => u.ApplicationUserID == userId, IncludeProperti: "Product").ToList();
            if (cartItems.Count == 0)
            {
                TempData["error"] = "Your shopping cart is empty.";
                return RedirectToAction(nameof(Index));
            }

            ShoppingCartVM = new()
            {
                CartList = cartItems,
                OrderHeader = new()
            };
            foreach (var cart in ShoppingCartVM.CartList)
            {
                cart.Price = getPriceBasedOnQuantity(cart);
                ShoppingCartVM.OrderHeader.OrderTotal += (cart.Price * cart.Count);
            }
            var applicationUser = _unitOfWork.ApplicationUser.Get(u => u.Id == userId);
            if (applicationUser == null)
            {
                return NotFound();
            }

            ShoppingCartVM.OrderHeader.ApplicationUser = applicationUser;
            ShoppingCartVM.OrderHeader.Name = applicationUser.FullName;
            ShoppingCartVM.OrderHeader.PhoneNumber = applicationUser.PhoneNumber ?? string.Empty;
            ShoppingCartVM.OrderHeader.Alamat = applicationUser.Alamat ?? string.Empty;
            ShoppingCartVM.OrderHeader.Kota = applicationUser.Kota ?? string.Empty;
            ShoppingCartVM.OrderHeader.Provinsi = applicationUser.Provinsi ?? string.Empty;
            ShoppingCartVM.OrderHeader.KodePos = applicationUser.Kodepos ?? string.Empty;

            return View(ShoppingCartVM);
        }
        [HttpPost]
        [ActionName("Summary")]
        public IActionResult SummaryPost()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var cartList = _unitOfWork.ShoppingCart.GetAll(u => u.ApplicationUserID == userId, IncludeProperti: "Product").ToList();
            if (cartList.Count == 0)
            {
                TempData["error"] = "Your shopping cart is empty.";
                return RedirectToAction(nameof(Index));
            }

            ShoppingCartVM.CartList = cartList;
            ShoppingCartVM.OrderHeader.OrderTime = DateTime.Now;
            ShoppingCartVM.OrderHeader.ApplicationUserID = userId;

            var applicationUser = _unitOfWork.ApplicationUser.Get(u => u.Id == userId);
            if (applicationUser == null)
            {
                return NotFound();
            }

            ShoppingCartVM.OrderHeader.OrderTotal = 0;
            foreach (var cart in ShoppingCartVM.CartList)
            {
                cart.Price = getPriceBasedOnQuantity(cart);
                ShoppingCartVM.OrderHeader.OrderTotal += (cart.Price * cart.Count);
            }

            if (applicationUser.CompanyID.GetValueOrDefault() == 0)
            {
                ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusPending;
                ShoppingCartVM.OrderHeader.OrderStatus = SD.StatusPending;
            }
            else
            {
                ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusDelayedPayment;
                ShoppingCartVM.OrderHeader.OrderStatus = SD.StatusApproved;
            }

            _unitOfWork.OrderHeader.Add(ShoppingCartVM.OrderHeader);
            _unitOfWork.Save();

            foreach (var cart in ShoppingCartVM.CartList)
            {
                OrderDetail orderDetail = new()
                {
                    ProductID = cart.ProductId,
                    OrderHeaderID = ShoppingCartVM.OrderHeader.ID,
                    Price = cart.Price,
                    Count = cart.Count
                };
                _unitOfWork.OrderDetail.Add(orderDetail);
            }

            _unitOfWork.ShoppingCart.RemoveRange(ShoppingCartVM.CartList);
            _unitOfWork.Save();
            HttpContext.Session.SetInt32(SD.SessionCart, 0);

            return RedirectToAction(nameof(OrderConfirmation), new { id = ShoppingCartVM.OrderHeader.ID });
        }

        public IActionResult OrderConfirmation(int id)
        {
            return View(id);
        }

        public IActionResult Increment(int CartID)
        {
            var cartItemDb = _unitOfWork.ShoppingCart.Get(u => u.ID == CartID);
            if (cartItemDb == null)
            {
                return RedirectToAction(nameof(Index));
            }
            cartItemDb.Count += 1;
            _unitOfWork.ShoppingCart.Update(cartItemDb);
            _unitOfWork.Save();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Decreased(int CartID)
        {
            var cartItemDb = _unitOfWork.ShoppingCart.Get(u => u.ID == CartID, isTracked: true);
            if (cartItemDb == null)
            {
                return RedirectToAction(nameof(Index));
            }
            if (cartItemDb.Count <= 1)
            {
                _unitOfWork.ShoppingCart.Remove(cartItemDb);
                HttpContext.Session.SetInt32(SD.SessionCart,
                    Math.Max(0, _unitOfWork.ShoppingCart.GetAll(u => u.ApplicationUserID == cartItemDb.ApplicationUserID).Count() - 1));
            }
            else
            {
                cartItemDb.Count -= 1;
                _unitOfWork.ShoppingCart.Update(cartItemDb);
            }
            _unitOfWork.Save();

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Remove(int CartID)
        {
            var cartItemDb = _unitOfWork.ShoppingCart.Get(u => u.ID == CartID, isTracked: true);
            if (cartItemDb == null)
            {
                return RedirectToAction(nameof(Index));
            }
            HttpContext.Session.SetInt32(SD.SessionCart,
                Math.Max(0, _unitOfWork.ShoppingCart.GetAll(u => u.ApplicationUserID == cartItemDb.ApplicationUserID).Count() - 1));
            _unitOfWork.ShoppingCart.Remove(cartItemDb);
            _unitOfWork.Save();
            return RedirectToAction(nameof(Index));
        }

    }
}
