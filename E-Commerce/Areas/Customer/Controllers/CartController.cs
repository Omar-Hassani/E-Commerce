using System.Security.Claims;
using E_Commerce.Models;
using E_Commerce.Repository.IRepository;
using E_Commerce.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
    public class CartController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private List<ShoppingCart> GetUserCart(string userId) =>
            _unitOfWork.ShoppingCart
                .GetAll(u => u.ApplicationUserId == userId, includeProperties: "Product")
                .ToList();

        private static decimal CalculateTotal(IEnumerable<ShoppingCart> cart) =>
            cart.Sum(c => c.Product.Price * c.Count);

        // جلب عنصر سلة بشرط أن يكون ملكاً للمستخدم الحالي فقط (منع التلاعب بسلال الآخرين)
        private ShoppingCart? GetOwnedCartItem(int cartId) =>
            _unitOfWork.ShoppingCart.Get(u => u.Id == cartId && u.ApplicationUserId == CurrentUserId);

        // ───────────── عرض السلة ─────────────
        public IActionResult Index()
        {
            var cartList = GetUserCart(CurrentUserId);
            ViewData["TotalOrderPrice"] = CalculateTotal(cartList);
            return View(cartList);
        }

        // ───────────── تعديل الكميات (POST فقط) ─────────────
        [HttpPost]
        public IActionResult Plus(int cartId)
        {
            var cart = GetOwnedCartItem(cartId);
            if (cart == null) return NotFound();

            if (cart.Count < 1000)
            {
                cart.Count += 1;
                _unitOfWork.ShoppingCart.Update(cart);
                _unitOfWork.Save();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Minus(int cartId)
        {
            var cart = GetOwnedCartItem(cartId);
            if (cart == null) return NotFound();

            if (cart.Count <= 1)
            {
                _unitOfWork.ShoppingCart.Remove(cart);
                TempData["success"] = "تمت إزالة المنتج من السلة";
            }
            else
            {
                cart.Count -= 1;
                _unitOfWork.ShoppingCart.Update(cart);
            }
            _unitOfWork.Save();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Remove(int cartId)
        {
            var cart = GetOwnedCartItem(cartId);
            if (cart == null) return NotFound();

            _unitOfWork.ShoppingCart.Remove(cart);
            _unitOfWork.Save();
            TempData["success"] = "تمت إزالة المنتج من السلة";
            return RedirectToAction(nameof(Index));
        }

        // ───────────── ملخص الطلب ─────────────
        public async Task<IActionResult> Summary()
        {
            var cartList = GetUserCart(CurrentUserId);
            if (!cartList.Any())
            {
                TempData["error"] = "عربة التسوق فارغة، أضف منتجات أولاً";
                return RedirectToAction(nameof(Index));
            }

            // تعبئة بيانات الشحن مسبقاً من الملف الشخصي للمستخدم لتوفير الوقت
            var user = await _userManager.GetUserAsync(User);

            var vm = new ShoppingCartVM
            {
                ShoppingCartList = cartList,
                OrderHeader = new OrderHeader
                {
                    Name = user?.Name ?? string.Empty,
                    PhoneNumber = user?.PhoneNumber ?? string.Empty,
                    StreetAddress = user?.StreetAddress ?? string.Empty,
                    City = user?.City ?? string.Empty,
                    PostalCode = user?.PostalCode ?? string.Empty,
                    OrderTotal = CalculateTotal(cartList)
                }
            };

            return View(vm);
        }

        [HttpPost]
        [ActionName("Summary")]
        public IActionResult SummaryPOST(ShoppingCartVM shoppingCartVM)
        {
            var userId = CurrentUserId;
            var cartList = GetUserCart(userId);

            // منع إنشاء طلب فارغ (مثلاً عند إعادة إرسال الفورم بعد إتمام الطلب)
            if (!cartList.Any())
            {
                TempData["error"] = "عربة التسوق فارغة";
                return RedirectToAction(nameof(Index));
            }

            shoppingCartVM.ShoppingCartList = cartList;

            if (!ModelState.IsValid)
            {
                shoppingCartVM.OrderHeader.OrderTotal = CalculateTotal(cartList);
                return View(shoppingCartVM);
            }

            // نأخذ بيانات الشحن فقط من الفورم، أما المبالغ والحالات فتُحسب على السيرفر
            var orderHeader = shoppingCartVM.OrderHeader;
            orderHeader.Id = 0;
            orderHeader.ApplicationUserId = userId;
            orderHeader.OrderDate = DateTime.Now;
            orderHeader.OrderStatus = SD.StatusPending;
            orderHeader.PaymentStatus = SD.PaymentStatusPending;
            orderHeader.OrderTotal = CalculateTotal(cartList);

            _unitOfWork.OrderHeader.Add(orderHeader);

            foreach (var cart in cartList)
            {
                _unitOfWork.OrderDetail.Add(new OrderDetail
                {
                    OrderHeader = orderHeader, // EF يربط المفتاح تلقائياً عند الحفظ
                    ProductId = cart.ProductId,
                    Price = cart.Product.Price,
                    Count = cart.Count
                });
            }

            _unitOfWork.ShoppingCart.RemoveRange(cartList);

            // حفظ واحد = عملية ذرية: إما أن يُحفظ كل شيء أو لا شيء
            _unitOfWork.Save();

            return RedirectToAction(nameof(OrderConfirmation), new { id = orderHeader.Id });
        }

        // صفحة تأكيد الطلب (لا يراها إلا صاحب الطلب)
        public IActionResult OrderConfirmation(int id)
        {
            var order = _unitOfWork.OrderHeader.Get(o => o.Id == id && o.ApplicationUserId == CurrentUserId);
            if (order == null) return NotFound();

            return View(order);
        }
    }
}
