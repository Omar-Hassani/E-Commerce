using System.Diagnostics;
using System.Security.Claims;
using E_Commerce.Models;
using E_Commerce.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public HomeController(ILogger<HomeController> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        // الصفحة الرئيسية: كل المنتجات مع أقسامها (الأحدث أولاً)
        public IActionResult Index()
        {
            var productList = _unitOfWork.Product
                .GetAll(includeProperties: "Category")
                .OrderByDescending(p => p.Id)
                .ToList();

            return View(productList);
        }

        // [GET] تفاصيل منتج
        public IActionResult Details(int productId)
        {
            var product = _unitOfWork.Product.Get(u => u.Id == productId, includeProperties: "Category");
            if (product == null)
            {
                return NotFound();
            }

            // منتجات مشابهة من نفس القسم
            ViewBag.Related = _unitOfWork.Product
                .GetAll(p => p.CategoryId == product.CategoryId && p.Id != product.Id)
                .OrderByDescending(p => p.Id)
                .Take(4)
                .ToList();

            return View(product);
        }

        // [POST] إضافة المنتج إلى السلة
        [HttpPost]
        [ActionName("Details")]
        public IActionResult DetailsPOST(int productId, int count)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                var returnUrl = Url.Action(nameof(Details), new { productId });
                return Redirect($"/Identity/Account/Login?returnUrl={Uri.EscapeDataString(returnUrl ?? "/")}");
            }

            if (!_unitOfWork.Product.Any(p => p.Id == productId))
            {
                return NotFound();
            }

            if (count < 1 || count > 1000)
            {
                TempData["error"] = "يرجى اختيار كمية بين 1 و 1000";
                return RedirectToAction(nameof(Details), new { productId });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            // إذا كان المنتج موجوداً في السلة نزيد الكمية بدلاً من إنشاء سطر مكرر
            var cartFromDb = _unitOfWork.ShoppingCart.Get(u => u.ApplicationUserId == userId && u.ProductId == productId);
            if (cartFromDb == null)
            {
                _unitOfWork.ShoppingCart.Add(new ShoppingCart
                {
                    ProductId = productId,
                    Count = count,
                    ApplicationUserId = userId
                });
            }
            else
            {
                cartFromDb.Count = Math.Min(cartFromDb.Count + count, 1000);
                _unitOfWork.ShoppingCart.Update(cartFromDb);
            }

            _unitOfWork.Save();

            TempData["success"] = "تمت إضافة المنتج إلى عربة التسوق";
            return RedirectToAction(nameof(Index));
        }

        [IgnoreAntiforgeryToken] // قد تُستدعى أثناء إعادة تنفيذ طلب POST فاشل
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // صفحة موحدة لأخطاء الحالة مثل 404 و 403
        [IgnoreAntiforgeryToken]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult StatusCodePage(int code)
        {
            ViewBag.Code = code;
            return View();
        }
    }
}
