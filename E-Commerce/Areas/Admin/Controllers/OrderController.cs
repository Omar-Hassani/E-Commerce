using E_Commerce.Models;
using E_Commerce.Repository.IRepository;
using E_Commerce.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class OrderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // قائمة الطلبات مع إمكانية التصفية حسب الحالة
        public IActionResult Index(string? status)
        {
            var allOrders = _unitOfWork.OrderHeader.GetAll().ToList();

            ViewBag.Counts = new Dictionary<string, int>
            {
                ["all"] = allOrders.Count,
                [SD.StatusPending] = allOrders.Count(o => o.OrderStatus == SD.StatusPending),
                [SD.StatusApproved] = allOrders.Count(o => o.OrderStatus == SD.StatusApproved),
                [SD.StatusShipped] = allOrders.Count(o => o.OrderStatus == SD.StatusShipped),
                [SD.StatusCancelled] = allOrders.Count(o => o.OrderStatus == SD.StatusCancelled),
            };
            ViewBag.Revenue = allOrders.Where(o => o.OrderStatus != SD.StatusCancelled).Sum(o => o.OrderTotal);
            ViewBag.Status = status ?? "all";

            var orders = string.IsNullOrEmpty(status) || status == "all"
                ? allOrders
                : allOrders.Where(o => o.OrderStatus == status).ToList();

            return View(orders.OrderByDescending(o => o.OrderDate).ToList());
        }

        public IActionResult Details(int orderId)
        {
            var orderHeader = _unitOfWork.OrderHeader.Get(u => u.Id == orderId, includeProperties: "ApplicationUser");
            if (orderHeader == null) return NotFound();

            var vm = new OrderVM
            {
                OrderHeader = orderHeader,
                OrderDetailList = _unitOfWork.OrderDetail.GetAll(u => u.OrderHeaderId == orderId, includeProperties: "Product")
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult UpdateOrderDetails(OrderVM orderVM)
        {
            var orderHeaderFromDb = _unitOfWork.OrderHeader.Get(u => u.Id == orderVM.OrderHeader.Id);
            if (orderHeaderFromDb == null) return NotFound();

            if (!ModelState.IsValid)
            {
                TempData["error"] = "يرجى تعبئة جميع بيانات الشحن بشكل صحيح";
                return RedirectToAction(nameof(Details), new { orderId = orderHeaderFromDb.Id });
            }

            orderHeaderFromDb.Name = orderVM.OrderHeader.Name;
            orderHeaderFromDb.PhoneNumber = orderVM.OrderHeader.PhoneNumber;
            orderHeaderFromDb.StreetAddress = orderVM.OrderHeader.StreetAddress;
            orderHeaderFromDb.City = orderVM.OrderHeader.City;
            orderHeaderFromDb.PostalCode = orderVM.OrderHeader.PostalCode;

            _unitOfWork.OrderHeader.Update(orderHeaderFromDb);
            _unitOfWork.Save();

            TempData["success"] = "تم تحديث بيانات الشحن";
            return RedirectToAction(nameof(Details), new { orderId = orderHeaderFromDb.Id });
        }

        [HttpPost]
        public IActionResult ProcessOrder(int id) =>
            ChangeStatus(id, from: new[] { SD.StatusPending }, to: SD.StatusApproved, "تم قبول الطلب وتأكيده");

        [HttpPost]
        public IActionResult ShipOrder(int id) =>
            ChangeStatus(id, from: new[] { SD.StatusApproved }, to: SD.StatusShipped, "تم شحن الطلب");

        [HttpPost]
        public IActionResult CancelOrder(int id) =>
            ChangeStatus(id, from: new[] { SD.StatusPending, SD.StatusApproved }, to: SD.StatusCancelled, "تم إلغاء الطلب");

        // تغيير الحالة مع التحقق من صحة الانتقال (لا يمكن شحن طلب ملغى مثلاً)
        private IActionResult ChangeStatus(int id, string[] from, string to, string message)
        {
            var order = _unitOfWork.OrderHeader.Get(u => u.Id == id);
            if (order == null) return NotFound();

            if (!from.Contains(order.OrderStatus))
            {
                TempData["error"] = $"لا يمكن تغيير حالة الطلب من «{SD.StatusLabel(order.OrderStatus)}» إلى «{SD.StatusLabel(to)}»";
                return RedirectToAction(nameof(Details), new { orderId = id });
            }

            order.OrderStatus = to;
            if (to == SD.StatusShipped)
            {
                order.ShippingDate = DateTime.Now;
            }

            _unitOfWork.Save();

            TempData["success"] = message;
            return RedirectToAction(nameof(Details), new { orderId = id });
        }
    }
}
