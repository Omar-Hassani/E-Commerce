using System.Security.Claims;
using E_Commerce.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.ViewComponents
{
    // يعرض عدد القطع في سلة المستخدم داخل شريط التنقل
    public class CartCountViewComponent : ViewComponent
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartCountViewComponent(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IViewComponentResult Invoke()
        {
            var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            var count = string.IsNullOrEmpty(userId)
                ? 0
                : _unitOfWork.ShoppingCart.GetAll(c => c.ApplicationUserId == userId).Sum(c => c.Count);

            return View(count);
        }
    }
}
