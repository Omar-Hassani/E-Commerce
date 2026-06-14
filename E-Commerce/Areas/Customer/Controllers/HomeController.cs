using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using E_Commerce.Models;
using E_Commerce.Repository.IRepository;
using Microsoft.AspNetCore.Mvc.RazorPages;
// إضافة الـ usings الجديدة المطلوبة لمنظومة الحسابات والسلة
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace E_Commerce.Areas.Customer.Controllers
{
    [Area("Customer")] // تأكيد أن هذا الكنترولر يتبع لمنطقة الزبون
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfWork _unitOfWork;

        // حقن الـ Unit of Work في المشيّد (Constructor)
        public HomeController(ILogger<HomeController> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        // الصفحة الرئيسية للموقع
        public IActionResult Index()
        {
            // جلب كل المنتجات من قاعدة البيانات مع تضمين اسم القسم الخاص بكل منتج
            IEnumerable<Product> productList = _unitOfWork.Product.GetAll(includeProperties: "Category");

            // تمرير قائمة المنتجات إلى الـ View لعرضها للزبائن
            return View(productList);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // كود نظيف ومباشر لإنشاء موديل الخطأ وتمريره للـ View
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // [GET] صفحة عرض تفاصيل منتج محدد بناءً على الـ ID
        public IActionResult Details(int productId)
        {
            // جلب المنتج مع القسم الخاص به بناءً على الـ ID الممرر من الصفحة الرئيسية
            Product product = _unitOfWork.Product.Get(u => u.Id == productId, includeProperties: "Category");

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // [POST] استقبال البيانات وحفظ المنتج في عربة التسوق عند الضغط على الزر
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Details(int productId, int count)
        {
            // 🔥 1. المنع الصارم: إذا كان المستخدم غير مسجل دخول، اقطعه فوراً ووجهه لصفحة تسجيل الدخول
            if (!User.Identity.IsAuthenticated)
            {
                // نستخدم المسار الصريح لصفحة الـ Login في الـ Identity مع تمرير الـ ReturnUrl الصحيح
                return Redirect($"/Identity/Account/Login?returnUrl=%2FCustomer%2FHome%2FDetails%3FproductId%3D{productId}");
            }

            // 2. إذا كان مسجل دخول: يكمل الكود طبيعي ويجلب الـ UserId ويحفظ في قاعدة البيانات
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier).Value;

            ShoppingCart cartObj = new ShoppingCart
            {
                ProductId = productId,
                Count = count,
                ApplicationUserId = userId
            };

            // حفظ السلة في قاعدة البيانات
            _unitOfWork.ShoppingCart.Add(cartObj);
            _unitOfWork.Save();

            TempData["success"] = "تم إضافة المنتج إلى عربة التسوق بنجاح!";
            return RedirectToAction(nameof(Index));
        }
    }
}