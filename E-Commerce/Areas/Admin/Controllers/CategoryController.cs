using E_Commerce.Models;
using E_Commerce.Repository.IRepository;
using E_Commerce.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace E_Commerce.Areas.Admin.Controllers
{
    // [Area("Admin")] مهم جداً لكي يعرف التطبيق أن هذا الكنترولر يتبع للـ Admin Area
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)] // 🔥 السطر الحاسم: لن يدخل هنا إلا من يملك دور Admin فقط!

    public class CategoryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        // حقن الـ Unit of Work عبر الـ Constructor
        public CategoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // 1. صفحة عرض جميع الأقسام (Index)
        public IActionResult Index()
        {
            // جلب كل الأقسام وتحويلها إلى قائمة لشحنها للـ View
            List<Category> categoryList = _unitOfWork.Category.GetAll().ToList();
            return View(categoryList);
        }
        // 2. صفحة عرض فورم الإنشاء (GET)
        public IActionResult Create()
        {
            return View();
        }

        // 3. استقبال بيانات الفورم وحفظها (POST)
        [HttpPost]
        [ValidateAntiForgeryToken] // لحماية الموقع من هجمات CSRF
        public IActionResult Create(Category obj)
        {
            // التحقق من أن البيانات المدخلة تطابق الشروط التي وضعناها في الـ Model (مثل [Required])
            if (ModelState.IsValid)
            {
                _unitOfWork.Category.Add(obj); // إضافة القسم للمستودع
                _unitOfWork.Save();            // حفظ التغييرات فعلياً في قاعدة البيانات

                return RedirectToAction("Index"); // إعادة توجيه المستخدم لصفحة جدول الأقسام بعد النجاح
            }

            // إذا كانت البيانات غير صالحة، نعيد عرض الصفحة للمستخدم مع إظهار الأخطاء
            return View(obj);
        }

        // 4. صفحة عرض فورم التعديل ببياناته الحالية (GET)
        public IActionResult Edit(int? id)
        {
            // التحقق من أن الـ ID ليس فارغاً أو صفراً
            if (id == null || id == 0)
            {
                return NotFound();
            }

            // جلب بيانات القسم من قاعدة البيانات بناءً على الـ ID باستخدام المستودع
            Category? categoryFromDb = _unitOfWork.Category.Get(u => u.Id == id);

            if (categoryFromDb == null)
            {
                return NotFound();
            }

            return View(categoryFromDb);
        }

        // 5. استقبال البيانات المعدلة وحفظها (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category obj)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.Category.Update(obj); // استدعاء ميثود التعديل الخاصة بالقسم
                _unitOfWork.Save();               // حفظ التغييرات في قاعدة البيانات

                return RedirectToAction("Index"); // العودة لجدول الأقسام
            }

            return View(obj);
        }

        // 6. صفحة تأكيد الحذف (GET)
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            // جلب بيانات القسم للتأكد من وجوده قبل الحذف
            Category? categoryFromDb = _unitOfWork.Category.Get(u => u.Id == id);

            if (categoryFromDb == null)
            {
                return NotFound();
            }

            return View(categoryFromDb);
        }

        // 7. تنفيذ الحذف الفعلي بعد التأكيد (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePOST(int? id)
        {
            Category? obj = _unitOfWork.Category.Get(u => u.Id == id);
            if (obj == null)
            {
                return NotFound();
            }

            _unitOfWork.Category.Remove(obj); // حذف القسم من المستودع
            _unitOfWork.Save();               // تطبيق الحذف في قاعدة البيانات

            return RedirectToAction("Index"); // العودة لجدول الأقسام
        }



    }
}