using BulkyBook.DataAccess.Repository.IRepository;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BulkyWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        [BindProperty]
        public OrderVM OrderVM { get; set; }
        public OrderController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Details(int id)
        {
            var orderHeader = _unitOfWork.OrderHeader.Get(u => u.ID == id, IncludeProperti: "ApplicationUser");
            if (orderHeader == null)
            {
                // Option 1: Redirect to a not found page
                return NotFound();

                // Option 2: Show a custom error view/message
                // return View("OrderNotFound");
            }

            OrderVM = new()
            {
                OrderHeader = orderHeader,
                OrderDetail = _unitOfWork.OrderDetail.GetAll(u => u.OrderHeaderID == id, IncludeProperti: "Product")
            };
            return View(OrderVM);
        }

        public IActionResult Invoice(int id)
        {
            var orderHeader = _unitOfWork.OrderHeader.Get(u => u.ID == id, IncludeProperti: "ApplicationUser");
            if (orderHeader == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isStaff = User.IsInRole(SD.Role_Admin) || User.IsInRole(SD.Role_Employee);
            if (!isStaff && orderHeader.ApplicationUserID != currentUserId)
            {
                return Forbid();
            }

            var viewModel = new OrderVM
            {
                OrderHeader = orderHeader,
                OrderDetail = _unitOfWork.OrderDetail.GetAll(u => u.OrderHeaderID == id, IncludeProperti: "Product")
            };
            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public IActionResult UpdateOrder()
        {
            var OrderHeaderFromDb = _unitOfWork.OrderHeader.Get(u => u.ID == OrderVM.OrderHeader.ID);
            if (OrderHeaderFromDb == null)
            {
                return NotFound();
            }
            OrderHeaderFromDb.Name = OrderVM.OrderHeader.Name;
            OrderHeaderFromDb.PhoneNumber = OrderVM.OrderHeader.PhoneNumber;
            OrderHeaderFromDb.Alamat = OrderVM.OrderHeader.Alamat;
            OrderHeaderFromDb.Kota = OrderVM.OrderHeader.Kota;
            OrderHeaderFromDb.Provinsi = OrderVM.OrderHeader.Provinsi;
            OrderHeaderFromDb.KodePos = OrderVM.OrderHeader.KodePos;
            OrderHeaderFromDb.Carrier = OrderVM.OrderHeader.Carrier;
            OrderHeaderFromDb.TrackingNumber = OrderVM.OrderHeader.TrackingNumber;
            _unitOfWork.OrderHeader.Update(OrderHeaderFromDb);
            TempData["Success"] = "Order details updated successfully";
            _unitOfWork.Save();
            return RedirectToAction(nameof(Details), new { id = OrderHeaderFromDb.ID });
        }
        [HttpPost]
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public IActionResult StartProccess()
        {
            var orderHeader = _unitOfWork.OrderHeader.Get(u => u.ID == OrderVM.OrderHeader.ID);
            if (orderHeader == null)
            {
                return NotFound();
            }
            _unitOfWork.OrderHeader.UpdateStatus(OrderVM.OrderHeader.ID, SD.InProcess);
            _unitOfWork.Save();
            TempData["Success"] = "Order is now In Process";
            return RedirectToAction(nameof(Details), new { id = OrderVM.OrderHeader.ID });
        }
        [HttpPost]
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public IActionResult ShipOrder()
        {
            var orderHeader = _unitOfWork.OrderHeader.Get(u => u.ID == OrderVM.OrderHeader.ID);
            if (orderHeader == null)
            {
                return NotFound();
            }
            orderHeader.TrackingNumber = OrderVM.OrderHeader.TrackingNumber;
            orderHeader.Carrier = OrderVM.OrderHeader.Carrier;
            orderHeader.OrderStatus = SD.Shipped;
            orderHeader.ShippingDate = DateTime.Now;
            if (orderHeader.PaymentStatus == SD.PaymentStatusDelayedPayment)
            {
                orderHeader.paymentDateDue = DateOnly.FromDateTime(DateTime.Now.AddDays(30));
            }
            _unitOfWork.OrderHeader.Update(orderHeader);
            _unitOfWork.Save();
            TempData["Success"] = "Order is now Shipped";
            return RedirectToAction(nameof(Details), new { id = OrderVM.OrderHeader.ID });
        }
        [HttpPost]
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public IActionResult CancelOrder()
        {
            var orderHeader = _unitOfWork.OrderHeader.Get(u => u.ID == OrderVM.OrderHeader.ID);
            if (orderHeader == null)
            {
                return NotFound();
            }
            _unitOfWork.OrderHeader.UpdateStatus(OrderVM.OrderHeader.ID, SD.Cancelled);
            _unitOfWork.Save();
            TempData["Success"] = "Order is now Cancelled";
            return RedirectToAction(nameof(Details), new { id = OrderVM.OrderHeader.ID });
        }

        #region API CALLS
        [HttpGet]
        public IActionResult GetAll(string status)
        {
            IEnumerable<OrderHeader> orderHeaderList;


            if (User.IsInRole(SD.Role_Admin) || User.IsInRole(SD.Role_Employee))
            {
                orderHeaderList = _unitOfWork.OrderHeader.GetAll(IncludeProperti: "ApplicationUser");
            }
            else
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Json(new { data = Array.Empty<OrderHeader>() });
                }

                orderHeaderList = _unitOfWork.OrderHeader.GetAll(u => u.ApplicationUserID == userId, IncludeProperti: "ApplicationUser");
            }
            switch (status)
            {
                case "Inprocess":
                    orderHeaderList = orderHeaderList.Where(u => u.OrderStatus == SD.InProcess).ToList();
                    break;
                case "Pending":
                    orderHeaderList = orderHeaderList.Where(u => u.PaymentStatus == SD.PaymentStatusDelayedPayment).ToList();
                    break;
                case "Complete":
                    orderHeaderList = orderHeaderList.Where(u => u.OrderStatus == SD.Shipped).ToList();
                    break;
                case "Aproved":
                    orderHeaderList = orderHeaderList.Where(u => u.OrderStatus == SD.StatusApproved).ToList();
                    break;
                default:

                    break;
            }
            return Json(new { data = orderHeaderList });
        }
        #endregion
    }
}
