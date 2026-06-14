using E_Commerce.Models;
using E_Commerce.Repository.IRepository;
using E_Commerce.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace E_Commerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)] // 🔥 السطر الحاسم: لن يدخل هنا إلا من يملك دور Admin فقط!

    public class OrderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // الصفحة الرئيسية لاستعراض كافة الطلبات
        public IActionResult Index()
        {
            // جلب جميع الطلبات من قاعدة البيانات لمراجعتها
            IEnumerable<OrderHeader> orderHeaderList = _unitOfWork.OrderHeader.GetAll();
            return View(orderHeaderList);
        }

        // ربط الخاصية لاستقبال وإرسال بيانات تفاصيل الطلب بالكامل للواجهة
        [BindProperty]
        public OrderVM OrderVM { get; set; }

        // أكشن استعراض تفاصيل طلب محدد (GET)
        public IActionResult Details(int orderId)
        { 
            OrderVM = new OrderVM()
            {
                // 1. جلب رأس الفاتورة المطابق للرقم المرسل
                OrderHeader = _unitOfWork.OrderHeader.Get(u => u.Id == orderId),

                // 2. جلب قائمة المنتجات المباعة داخل هذا الطلب مع تضمين بيانات المنتج (الاسم، الصورة)
                OrderDetailList = _unitOfWork.OrderDetail.GetAll(
                    u => u.OrderHeaderId == orderId,
                    includeProperties: "Product"
                )
            };

            return View(OrderVM);
        }

        // 1. أكشن تحديث تفاصيل الشحن يدوياً من الـ Admin
        [HttpPost]
        public IActionResult UpdateOrderDetails()
        {
            var orderHeaderFromDb = _unitOfWork.OrderHeader.Get(u => u.Id == OrderVM.OrderHeader.Id);
            orderHeaderFromDb.Name = OrderVM.OrderHeader.Name;
            orderHeaderFromDb.PhoneNumber = OrderVM.OrderHeader.PhoneNumber;
            orderHeaderFromDb.StreetAddress = OrderVM.OrderHeader.StreetAddress;
            orderHeaderFromDb.City = OrderVM.OrderHeader.City;
            orderHeaderFromDb.PostalCode = OrderVM.OrderHeader.PostalCode;

            _unitOfWork.OrderHeader.Update(orderHeaderFromDb);
            _unitOfWork.Save();
            return RedirectToAction(nameof(Details), new { orderId = orderHeaderFromDb.Id });
        }

        // 2. أكشن قبول وتأكيد الطلب لتجهيزه
        [HttpPost]
        public IActionResult ProcessOrder()
        {
            _unitOfWork.OrderHeader.UpdateStatus(OrderVM.OrderHeader.Id, "Approved");
            _unitOfWork.Save();

            TempData["success"] = "تم قبول وتأكيد الطلب بنجاح";
            return RedirectToAction(nameof(Details), new { orderId = OrderVM.OrderHeader.Id });
        }

        // 3. أكشن شحن الطلب نهائياً للعميل
        [HttpPost]
        public IActionResult ShipOrder()
        {
            var orderHeader = _unitOfWork.OrderHeader.Get(u => u.Id == OrderVM.OrderHeader.Id);
            orderHeader.OrderStatus = "Shipped";
            orderHeader.ShippingDate = DateTime.Now;

            _unitOfWork.OrderHeader.Update(orderHeader);
            _unitOfWork.Save();

            TempData["success"] = "تم تحديث حالة الطلب إلى: مشحون 🚀";
            return RedirectToAction(nameof(Details), new { orderId = OrderVM.OrderHeader.Id });
        }

        // 4. أكشن إلغاء الطلب
        [HttpPost]
        public IActionResult CancelOrder()
        {
            _unitOfWork.OrderHeader.UpdateStatus(OrderVM.OrderHeader.Id, "Cancelled");
            _unitOfWork.Save();

            TempData["error"] = "تم إلغاء الطلب بنجاح";
            return RedirectToAction(nameof(Details), new { orderId = OrderVM.OrderHeader.Id });
        }
    }
}