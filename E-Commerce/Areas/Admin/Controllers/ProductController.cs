using E_Commerce.Models.ViewModels;
using E_Commerce.Models;
using E_Commerce.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using E_Commerce.Utility;
using Microsoft.AspNetCore.Authorization;

namespace E_Commerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)] // 🔥 السطر الحاسم: لن يدخل هنا إلا من يملك دور Admin فقط!
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            List<Product> productList = _unitOfWork.Product.GetAll(includeProperties: "Category").ToList();
            return View(productList);
        }

        // 2. صفحة الـ Upsert (GET) - تعرض فورم فارغ للإدخال أو مليء للتعديل
        public IActionResult Upsert(int? id)
        {
            // تجهيز الـ ViewModel وتعبئة قائمة الأقسام من قاعدة البيانات
            ProductVM productVM = new()
            {
                CategoryList = _unitOfWork.Category.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                }),
                Product = new Product()
            };

            // حالة الإضافة (Insert): الـ ID غير موجود أو صفر
            if (id == null || id == 0)
            {
                return View(productVM);
            }
            else // حالة التعديل (Update): نقوم بجلب بيانات المنتج الحالي
            {
                productVM.Product = _unitOfWork.Product.Get(u => u.Id == id);
                if (productVM.Product == null)
                {
                    return NotFound();
                }
                return View(productVM);
            }
        }

        // 3. استقبال البيانات وحفظ الصورة (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(ProductVM productVM, IFormFile? file) // IFormFile يستقبل الملف المرفوع
        {
            if (ModelState.IsValid)
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath; // مسار مجلد wwwroot الفعلي على السيرفر

                if (file != null)
                {
                    // توليد اسم عشوائي وفريد للملف لمنع تكرار الأسماء وتداخلها
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    // تحديد المسار النهائي لحفظ الصورة داخل الـ wwwroot
                    string productPath = Path.Combine(wwwRootPath, @"images\products");

                    // في حالة التعديل: لو المنتج له صورة قديمة نقوم بحذفها أولاً لنوفر مساحة السيرفر
                    if (!string.IsNullOrEmpty(productVM.Product.ImageUrl))
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, productVM.Product.ImageUrl.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    // حفظ الملف الفعلي داخل المجلد على السيرفر
                    using (var fileStream = new FileStream(Path.Combine(productPath, fileName), FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }

                    // حفظ رابط الصورة في حقل الـ ImageUrl داخل قاعدة البيانات
                    productVM.Product.ImageUrl = @"\images\products\" + fileName;
                }

                // اتخاذ القرار: هل نقوم بالإضافة أم التعديل؟
                if (productVM.Product.Id == 0)
                {
                    _unitOfWork.Product.Add(productVM.Product);
                }
                else
                {
                    _unitOfWork.Product.Update(productVM.Product);
                }

                _unitOfWork.Save();
                return RedirectToAction("Index");
            }

            // لو فشل الـ Validation نعيد تعبئة القائمة المنسدلة حتى لا تظهر الصفحة خطأ للمستخدم
            productVM.CategoryList = _unitOfWork.Category.GetAll().Select(u => new SelectListItem
            {
                Text = u.Name,
                Value = u.Id.ToString()
            });
            return View(productVM);
        }

        // 4. صفحة تأكيد حذف المنتج (GET)
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            // جلب بيانات المنتج مع اسم القسم الخاص به لعرضه للمستخدم قبل الحذف
            Product? productFromDb = _unitOfWork.Product.Get(u => u.Id == id, includeProperties: "Category");

            if (productFromDb == null)
            {
                return NotFound();
            }

            return View(productFromDb);
        }

        // 5. تنفيذ الحذف الفعلي وتنظيف السيرفر من الصورة (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePOST(int? id)
        {
            Product? obj = _unitOfWork.Product.Get(u => u.Id == id);
            if (obj == null)
            {
                return NotFound();
            }

            // *** الشغل الاحترافي: حذف الصورة من الـ wwwroot أولاً ***
            if (!string.IsNullOrEmpty(obj.ImageUrl))
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                var oldImagePath = Path.Combine(wwwRootPath, obj.ImageUrl.TrimStart('\\'));

                // إذا كانت الصورة موجودة فعلياً على القرص، قم بمسحها
                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
            }

            // حذف السطر من قاعدة البيانات
            _unitOfWork.Product.Remove(obj);
            _unitOfWork.Save();

            return RedirectToAction("Index"); // العودة لجدول المنتجات
        }
    }
}