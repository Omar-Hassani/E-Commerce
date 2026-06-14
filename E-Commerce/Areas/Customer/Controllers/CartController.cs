using E_Commerce.Models;
using E_Commerce.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System;

namespace E_Commerce.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize] // يضمن أن أي شخص يدخل هنا يجب أن يكون مسجلاً لدخوله
    public class CartController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        // ربط الخاصية لكي نستقبل البيانات القادمة من الفورم تلقائياً في الـ SummaryPOST
        [BindProperty]
        public ShoppingCartVM ShoppingCartVM { get; set; }

        public CartController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // صفحة استعراض محتويات السلة وحساب الإجمالي
        public IActionResult Index()
        {
            // استخراج الهوية الرقمية للمستخدم المسجل حالياً في المتصفح
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier).Value;

            // جلب منتجات السلة الخاصة بالمستخدم الحالي فقط
            IEnumerable<ShoppingCart> cartList = _unitOfWork.ShoppingCart.GetAll(
                u => u.ApplicationUserId == userId,
                includeProperties: "Product"
            );

            // حساب إجمالي الفاتورة الكلي للموقع
            decimal totalOrderPrice = 0;
            foreach (var cart in cartList)
            {
                totalOrderPrice += (cart.Product.Price * cart.Count);
            }

            ViewData["TotalOrderPrice"] = totalOrderPrice;

            return View(cartList);
        }

        // 🔥 الميثود الجديدة: إضافة منتج إلى السلة (تُستدعى من صفحة المنتجات/التفاصيل)
        [HttpPost]
        public IActionResult AddToCart(ShoppingCart shoppingCart)
        {
            // 1. جلب الـ ID الخاص بالمستخدم المسجل حالياً من الـ Claims
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier).Value;

            // 2. إسناد الـ ID للكائن قبل الحفظ
            shoppingCart.ApplicationUserId = userId;

            // 3. التحقق مما إذا كان المنتج موجوداً مسبقاً في سلة هذا المستخدم لزيادة الكمية فقط
            ShoppingCart cartFromDb = _unitOfWork.ShoppingCart.Get(u => u.ApplicationUserId == userId && u.ProductId == shoppingCart.ProductId);

            if (cartFromDb == null)
            {
                // منتج جديد تماماً في السلة
                _unitOfWork.ShoppingCart.Add(shoppingCart);
            }
            else
            {
                // المنتج موجود مسبقاً، نزيد الكمية فقط
                cartFromDb.Count += shoppingCart.Count;
                _unitOfWork.ShoppingCart.Update(cartFromDb);
            }

            _unitOfWork.Save();
            TempData["success"] = "تم إضافة المنتج إلى السلة بنجاح";

            return RedirectToAction("Index", "Home");
        }

        // 1. زر زيادة الكمية (+)
        public IActionResult Plus(int cartId)
        {
            var cart = _unitOfWork.ShoppingCart.Get(u => u.Id == cartId);
            cart.Count += 1;
            _unitOfWork.ShoppingCart.Update(cart);
            _unitOfWork.Save();
            TempData["success"] = "تم زيادة كمية المنتج في السلة";
            return RedirectToAction(nameof(Index));
        }

        // 2. زر تقليل الكمية (-)
        public IActionResult Minus(int cartId)
        {
            var cart = _unitOfWork.ShoppingCart.Get(u => u.Id == cartId);
            if (cart.Count <= 1)
            {
                // إذا كانت الكمية 1 وضغط ناقص، نحذف المنتج تماماً من السلة
                _unitOfWork.ShoppingCart.Remove(cart);
            }
            else
            {
                cart.Count -= 1;
                _unitOfWork.ShoppingCart.Update(cart);
            }
            _unitOfWork.Save();
            TempData["success"] = "تم تحديث السلة بنجاح";
            return RedirectToAction(nameof(Index));
        }

        // 3. زر حذف المنتج نهائياً (Trash)
        public IActionResult Remove(int cartId)
        {
            var cart = _unitOfWork.ShoppingCart.Get(u => u.Id == cartId);
            _unitOfWork.ShoppingCart.Remove(cart);
            _unitOfWork.Save();
            TempData["success"] = "تم إزالة المنتج من السلة";
            return RedirectToAction(nameof(Index));
        }

        // أكشن عرض صفحة ملخص الطلب وبيانات الشحن (GET)
        public IActionResult Summary()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier).Value;

            // تهيئة الـ ViewModel المجمع وربطه بالمستخدم الحالي
            ShoppingCartVM shoppingCartVM = new ShoppingCartVM()
            {
                ShoppingCartList = _unitOfWork.ShoppingCart.GetAll(
                    u => u.ApplicationUserId == userId, // ◄ تم التعديل هنا ليعتمد على الـ Identity
                    includeProperties: "Product"
                ),
                OrderHeader = new OrderHeader()
            };

            // حساب الإجمالي الكلي للطلب وتخزينه في الـ OrderHeader
            foreach (var cart in shoppingCartVM.ShoppingCartList)
            {
                shoppingCartVM.OrderHeader.OrderTotal += (cart.Product.Price * cart.Count);
            }

            return View(shoppingCartVM);
        }

        [HttpPost]
        [ActionName("Summary")]
        public IActionResult SummaryPOST(ShoppingCartVM shoppingCartVM)
        {
            ShoppingCartVM = shoppingCartVM;

            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier).Value;

            // 1. جلب عناصر السلة الخاصة بالمستخدم الحالي
            ShoppingCartVM.ShoppingCartList = _unitOfWork.ShoppingCart.GetAll(
                u => u.ApplicationUserId == userId,
                includeProperties: "Product"
            );

            // 🔥 [التعديل الحاسم والنهائي] إزالة قائمة السلة من الفحص لأنها لا تُرسل من الفورم
            ModelState.Remove("ShoppingCartVM.ShoppingCartList");
            ModelState.Remove("shoppingCartVM.ShoppingCartList");

            // 🔥 [تنظيف حاسم] إزالة الحقول النظامية من الفحص لأنها لا تأتي من الفورم وتسبب تحديث الصفحة
            ModelState.Remove("ShoppingCartVM.OrderHeader.ApplicationUser");
            ModelState.Remove("ShoppingCartVM.OrderHeader.ApplicationUserId");
            ModelState.Remove("shoppingCartVM.OrderHeader.ApplicationUser");
            ModelState.Remove("shoppingCartVM.OrderHeader.ApplicationUserId");

            // فحص الـ Validation بعد التنظيف
            if (!ModelState.IsValid)
            {
                // حساب الإجمالي الكلي لإعادة عرضه في الواجهة
                ShoppingCartVM.OrderHeader.OrderTotal = 0;
                foreach (var cart in ShoppingCartVM.ShoppingCartList)
                {
                    ShoppingCartVM.OrderHeader.OrderTotal += (cart.Product.Price * cart.Count);
                }

                // إرجاع نفس الصفحة وعليها رسائل التحقق
                return View(ShoppingCartVM);
            }

            // 2. تعبئة البيانات الأساسية للفاتورة قبل الحفظ (سيصل الكود هنا بسلام الآن)
            ShoppingCartVM.OrderHeader.OrderDate = DateTime.Now;
            ShoppingCartVM.OrderHeader.ApplicationUserId = userId;
            ShoppingCartVM.OrderHeader.OrderStatus = "Pending";
            ShoppingCartVM.OrderHeader.PaymentStatus = "Pending";

            // حساب الإجمالي الكلي الفعلي لحفظه في رأس الفاتورة
            ShoppingCartVM.OrderHeader.OrderTotal = 0;
            foreach (var cart in ShoppingCartVM.ShoppingCartList)
            {
                ShoppingCartVM.OrderHeader.OrderTotal += (cart.Product.Price * cart.Count);
            }

            // 3. حفظ رأس الفاتورة (OrderHeader) أولاً في قاعدة البيانات
            _unitOfWork.OrderHeader.Add(ShoppingCartVM.OrderHeader);
            _unitOfWork.Save();

            // 4. الانتقال لحفظ تفاصيل المنتجات (OrderDetails)
            foreach (var cart in ShoppingCartVM.ShoppingCartList)
            {
                OrderDetail orderDetail = new OrderDetail()
                {
                    ProductId = cart.ProductId,
                    OrderHeaderId = ShoppingCartVM.OrderHeader.Id,
                    Price = cart.Product.Price,
                    Count = cart.Count
                };
                _unitOfWork.OrderDetail.Add(orderDetail);
            }
            _unitOfWork.Save();

            // 5. تصفير السلة تماماً وحذف محتوياتها
            _unitOfWork.ShoppingCart.RemoveRange(ShoppingCartVM.ShoppingCartList);
            _unitOfWork.Save();

            TempData["success"] = "تم إرسال طلبك بنجاح! شكراً لك.";

            return RedirectToAction(nameof(OrderConfirmation), new { id = ShoppingCartVM.OrderHeader.Id });
        }
        // صفحة نجاح وتأكيد الطلب
        public IActionResult OrderConfirmation(int id)
        {
            ViewBag.OrderId = id;
            return View();
        }
    }
}