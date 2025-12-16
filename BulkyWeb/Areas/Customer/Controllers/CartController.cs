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
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var UserID = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier).Value;
            ShoppingCartVM = new()
            {
                CartList = _unitOfWork.ShoppingCart.GetAll(u => u.ApplicationUserID == UserID, IncludeProperti: "Product"),
                //OrderHeader diinisialisasi agar tidak null reference exception
                OrderHeader = new()
            };

            IEnumerable<ProductImage> productImage = _unitOfWork.ProductImage.GetAll();

            foreach (var cart in ShoppingCartVM.CartList)
            {
                cart.Product.ProductImages = productImage.Where(u => u.ProductID == cart.ProductId).ToList();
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
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var UserID = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier).Value;

            //Inisialisasi ShoppingCartVM
            //Mengambil data cart user beserta data productnya
            ShoppingCartVM = new()
            {
                CartList = _unitOfWork.ShoppingCart.GetAll(u => u.ApplicationUserID == UserID, IncludeProperti: "Product"),
                //OrderHeader diinisialisasi agar tidak null reference exception
                //Fungsi ini hanya untuk menampilkan total order di view Dan Di isi nanti di halaman summary
                OrderHeader = new()
            };
            foreach (var cart in ShoppingCartVM.CartList)
            {
                //Price Adalah properti Non-Mapped yang ada di model ShopingCart
                cart.Price = getPriceBasedOnQuantity(cart);
                ShoppingCartVM.OrderHeader.OrderTotal += (cart.Price * cart.Count);
            }
            ShoppingCartVM.OrderHeader.ApplicationUser = _unitOfWork.ApplicationUser.Get(u => u.Id == UserID);

            /// Mengisi data OrderHeader dengan data dari ApplicationUser
            ShoppingCartVM.OrderHeader.Name = ShoppingCartVM.OrderHeader.ApplicationUser.FullName;
            ShoppingCartVM.OrderHeader.PhoneNumber = ShoppingCartVM.OrderHeader.ApplicationUser.PhoneNumber;
            ShoppingCartVM.OrderHeader.Alamat = ShoppingCartVM.OrderHeader.ApplicationUser.Alamat;
            ShoppingCartVM.OrderHeader.Kota = ShoppingCartVM.OrderHeader.ApplicationUser.Kota;
            ShoppingCartVM.OrderHeader.Provinsi = ShoppingCartVM.OrderHeader.ApplicationUser.Provinsi;
            ShoppingCartVM.OrderHeader.KodePos = ShoppingCartVM.OrderHeader.ApplicationUser.Kodepos;


            return View(ShoppingCartVM);
        }
        [HttpPost]
        [ActionName("Summary")]
        public IActionResult SummaryPost()
        {
            //Mengambil UserID dari Claims
            //Claims adalah sekumpulan informasi tentang user yang sudah login
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var UserID = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier).Value;

            //Mengambil data cart user beserta data productnya
            //Untuk dimasukkan ke dalam OrderDetail nanti
            ShoppingCartVM.CartList = _unitOfWork.ShoppingCart.GetAll(u => u.ApplicationUserID == UserID, IncludeProperti: "Product");

            //Mengisi data OrderHeader dengan data yang diinput di halaman summary
            ShoppingCartVM.OrderHeader.OrderTime = System.DateTime.Now;
            ShoppingCartVM.OrderHeader.ApplicationUserID = UserID;

            //ShoppingCartVM.OrderHeader.ApplicationUser = _unitOfWork.ApplicationUser.Get(u => u.Id == UserID);
            ApplicationIdentityUser applicationUser = _unitOfWork.ApplicationUser.Get(u => u.Id == UserID);


            //Menghitung total order
            foreach (var cart in ShoppingCartVM.CartList)
            {
                cart.Price = getPriceBasedOnQuantity(cart);
                ShoppingCartVM.OrderHeader.OrderTotal += (cart.Price * cart.Count);
            }
            //Menyimpan data ke tabel OrderHeader
            if (applicationUser.CompanyID.GetValueOrDefault() == 0)
            {
                //Jika bukan company user
                ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusPending;
                ShoppingCartVM.OrderHeader.OrderStatus = SD.StatusPending;
            }
            else
            {
                //Jika company user
                ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusDelayedPayment;
                ShoppingCartVM.OrderHeader.OrderStatus = SD.StatusApproved;
            }

            _unitOfWork.OrderHeader.Add(ShoppingCartVM.OrderHeader);
            _unitOfWork.Save();
            //Menyimpan data ke tabel OrderDetail
            foreach (var cart in ShoppingCartVM.CartList)
            {
                //Inisialisasi OrderDetail
                OrderDetail orderDetail = new()
                {
                    ProductID = cart.ProductId,
                    OrderHeaderID = ShoppingCartVM.OrderHeader.ID,
                    Price = cart.Price,
                    Count = cart.Count
                };
                _unitOfWork.OrderDetail.Add(orderDetail);
                _unitOfWork.Save();
            }
            if (applicationUser.CompanyID.GetValueOrDefault() == 0)
            {

            }

            return RedirectToAction(nameof(OrderConfirmation), new { id = ShoppingCartVM.OrderHeader.ID });
        }

        public IActionResult OrderConfirmation(int id)
        {
            return View(id);
        }

        /// <summary>
        /// Membuat 3 Method untuk menghandle tombol + - dan remove di View Cart/Index
        /// </summary>

        public IActionResult Increment(int CartID)
        {
            var cartItemDb = _unitOfWork.ShoppingCart.Get(u => u.ID == CartID);
            cartItemDb.Count += 1;
            _unitOfWork.ShoppingCart.Update(cartItemDb);
            _unitOfWork.Save();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Decreased(int CartID)
        {
            //Set isTracked true agar entity yang diambil bisa langsung dihapus tanpa harus memanggil fungsi update
            var cartItemDb = _unitOfWork.ShoppingCart.Get(u => u.ID == CartID, isTracked: true);
            if (cartItemDb.Count <= 1)
            {
                //Remove The Item
                _unitOfWork.ShoppingCart.Remove(cartItemDb);
                HttpContext.Session.SetInt32(SD.SessionCart,
            _unitOfWork.ShoppingCart.GetAll(u => u.ApplicationUserID == cartItemDb.ApplicationUserID).Count() - 1);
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
            //Set isTracked true agar entity yang diambil bisa langsung dihapus tanpa harus memanggil fungsi update
            var cartItemDb = _unitOfWork.ShoppingCart.Get(u => u.ID == CartID, isTracked: true);
            HttpContext.Session.SetInt32(SD.SessionCart,
                _unitOfWork.ShoppingCart.GetAll(u => u.ApplicationUserID == cartItemDb.ApplicationUserID).Count() - 1);
            _unitOfWork.ShoppingCart.Remove(cartItemDb);
            _unitOfWork.Save();
            return RedirectToAction(nameof(Index));
        }

    }
}
