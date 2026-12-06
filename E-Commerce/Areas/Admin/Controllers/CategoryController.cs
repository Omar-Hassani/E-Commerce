using E_Commerce.Models;
using E_Commerce.Repository.IRepository;
using E_Commerce.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class CategoryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var categoryList = _unitOfWork.Category
                .GetAll(includeProperties: "Products")
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Name)
                .ToList();

            return View(categoryList);
        }

        public IActionResult Create()
        {
            return View(new Category());
        }

        [HttpPost]
        public IActionResult Create(Category obj)
        {
            ValidateUniqueName(obj);

            if (!ModelState.IsValid)
            {
                return View(obj);
            }

            _unitOfWork.Category.Add(obj);
            _unitOfWork.Save();

            TempData["success"] = "تم إنشاء القسم بنجاح";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int? id)
        {
            if (id is null or 0) return NotFound();

            var categoryFromDb = _unitOfWork.Category.Get(u => u.Id == id);
            if (categoryFromDb == null) return NotFound();

            return View(categoryFromDb);
        }

        [HttpPost]
        public IActionResult Edit(Category obj)
        {
            if (!_unitOfWork.Category.Any(c => c.Id == obj.Id)) return NotFound();

            ValidateUniqueName(obj);

            if (!ModelState.IsValid)
            {
                return View(obj);
            }

            _unitOfWork.Category.Update(obj);
            _unitOfWork.Save();

            TempData["success"] = "تم تحديث القسم بنجاح";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int? id)
        {
            if (id is null or 0) return NotFound();

            var categoryFromDb = _unitOfWork.Category.Get(u => u.Id == id, includeProperties: "Products");
            if (categoryFromDb == null) return NotFound();

            return View(categoryFromDb);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePOST(int? id)
        {
            var obj = _unitOfWork.Category.Get(u => u.Id == id);
            if (obj == null) return NotFound();

            // حذف القسم يحذف منتجاته تلقائياً (Cascade) — لذلك نمنعه إذا كان يحتوي على منتجات
            if (_unitOfWork.Product.Any(p => p.CategoryId == obj.Id))
            {
                TempData["error"] = "لا يمكن حذف قسم يحتوي على منتجات. انقل المنتجات أو احذفها أولاً.";
                return RedirectToAction(nameof(Index));
            }

            _unitOfWork.Category.Remove(obj);
            _unitOfWork.Save();

            TempData["success"] = "تم حذف القسم بنجاح";
            return RedirectToAction(nameof(Index));
        }

        private void ValidateUniqueName(Category obj)
        {
            if (string.IsNullOrWhiteSpace(obj.Name)) return;

            var name = obj.Name.Trim();
            obj.Name = name;
            if (_unitOfWork.Category.Any(c => c.Name == name && c.Id != obj.Id))
            {
                ModelState.AddModelError(nameof(Category.Name), "يوجد قسم بهذا الاسم مسبقاً");
            }
        }
    }
}
