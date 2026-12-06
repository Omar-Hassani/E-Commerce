using E_Commerce.Models;
using E_Commerce.Models.ViewModels;
using E_Commerce.Repository.IRepository;
using E_Commerce.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace E_Commerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<ProductController> _logger;

        public ProductController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment, ILogger<ProductController> logger)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var productList = _unitOfWork.Product
                .GetAll(includeProperties: "Category")
                .OrderByDescending(p => p.Id)
                .ToList();

            return View(productList);
        }

        public IActionResult Upsert(int? id)
        {
            var productVM = new ProductVM
            {
                CategoryList = GetCategoryList(),
                Product = new Product()
            };

            if (id is null or 0)
            {
                return View(productVM);
            }

            var product = _unitOfWork.Product.Get(u => u.Id == id);
            if (product == null) return NotFound();

            productVM.Product = product;
            return View(productVM);
        }

        [HttpPost]
        [RequestSizeLimit(10 * 1024 * 1024)]
        public IActionResult Upsert(ProductVM productVM, IFormFile? file)
        {
            Product? existing = null;
            if (productVM.Product.Id != 0)
            {
                existing = _unitOfWork.Product.Get(u => u.Id == productVM.Product.Id);
                if (existing == null) return NotFound();
            }

            if (!_unitOfWork.Category.Any(c => c.Id == productVM.Product.CategoryId))
            {
                ModelState.AddModelError("Product.CategoryId", "يرجى اختيار قسم صحيح");
            }

            if (file != null)
            {
                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!SD.AllowedImageExtensions.Contains(ext))
                {
                    ModelState.AddModelError("file", "صيغة الصورة غير مدعومة. الصيغ المسموحة: " + string.Join("، ", SD.AllowedImageExtensions));
                }
                else if (file.Length == 0 || file.Length > SD.MaxImageSizeBytes)
                {
                    ModelState.AddModelError("file", "حجم الصورة يجب أن يكون أقل من 5 ميغابايت");
                }
            }

            if (!ModelState.IsValid)
            {
                productVM.CategoryList = GetCategoryList();
                productVM.Product.ImageUrl = existing?.ImageUrl;
                return View(productVM);
            }

            // مسار الصورة يُؤخذ دائماً من قاعدة البيانات وليس من الفورم (منع التلاعب بالحقل المخفي)
            productVM.Product.ImageUrl = null;

            if (file != null)
            {
                var newImageUrl = SaveImage(file);
                if (existing != null)
                {
                    DeleteImage(existing.ImageUrl);
                }
                productVM.Product.ImageUrl = newImageUrl;
            }

            if (existing == null)
            {
                _unitOfWork.Product.Add(productVM.Product);
                TempData["success"] = "تمت إضافة المنتج بنجاح";
            }
            else
            {
                _unitOfWork.Product.Update(productVM.Product);
                TempData["success"] = "تم تحديث المنتج بنجاح";
            }

            _unitOfWork.Save();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int? id)
        {
            if (id is null or 0) return NotFound();

            var productFromDb = _unitOfWork.Product.Get(u => u.Id == id, includeProperties: "Category");
            if (productFromDb == null) return NotFound();

            ViewBag.HasOrders = _unitOfWork.OrderDetail.Any(d => d.ProductId == productFromDb.Id);
            return View(productFromDb);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePOST(int? id)
        {
            var obj = _unitOfWork.Product.Get(u => u.Id == id);
            if (obj == null) return NotFound();

            // حذف منتج مرتبط بطلبات سابقة سيحذف تفاصيل تلك الطلبات (Cascade) ويفسد سجل المبيعات
            if (_unitOfWork.OrderDetail.Any(d => d.ProductId == obj.Id))
            {
                TempData["error"] = "لا يمكن حذف منتج موجود في طلبات سابقة حفاظاً على سجل المبيعات.";
                return RedirectToAction(nameof(Index));
            }

            DeleteImage(obj.ImageUrl);
            _unitOfWork.Product.Remove(obj);
            _unitOfWork.Save();

            TempData["success"] = "تم حذف المنتج بنجاح";
            return RedirectToAction(nameof(Index));
        }

        // ───────────── أدوات مساعدة ─────────────

        private IEnumerable<SelectListItem> GetCategoryList() =>
            _unitOfWork.Category.GetAll()
                .OrderBy(c => c.DisplayOrder)
                .Select(u => new SelectListItem { Text = u.Name, Value = u.Id.ToString() })
                .ToList();

        private string SaveImage(IFormFile file)
        {
            var folder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName).ToLowerInvariant();
            using (var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
            {
                file.CopyTo(stream);
            }

            // شرطة أمامية لتعمل الروابط على كل الأنظمة (ويندوز ولينكس)
            return "/" + SD.ProductImagesFolder + "/" + fileName;
        }

        private void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl)) return;

            try
            {
                // دعم المسارات القديمة المخزنة بشرطة خلفية "\images\products\..."
                var relative = imageUrl.Replace('\\', '/').TrimStart('/');
                var productsRoot = Path.GetFullPath(Path.Combine(_webHostEnvironment.WebRootPath, "images", "products"));
                var fullPath = Path.GetFullPath(Path.Combine(_webHostEnvironment.WebRootPath, relative));

                // لا نحذف أي ملف خارج مجلد صور المنتجات
                if (fullPath.StartsWith(productsRoot, StringComparison.OrdinalIgnoreCase) && System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "تعذر حذف الصورة {ImageUrl}", imageUrl);
            }
        }
    }
}
