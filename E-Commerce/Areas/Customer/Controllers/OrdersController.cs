using System.Security.Claims;
using E_Commerce.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Areas.Customer.Controllers
{
    // صفحة "طلباتي": يرى فيها الزبون طلباته فقط
    [Area("Customer")]
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrdersController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public IActionResult Index()
        {
            var orders = _unitOfWork.OrderHeader
                .GetAll(o => o.ApplicationUserId == CurrentUserId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }

        public IActionResult Details(int id)
        {
            var order = _unitOfWork.OrderHeader.Get(o => o.Id == id && o.ApplicationUserId == CurrentUserId);
            if (order == null) return NotFound();

            var vm = new OrderVM
            {
                OrderHeader = order,
                OrderDetailList = _unitOfWork.OrderDetail.GetAll(d => d.OrderHeaderId == id, includeProperties: "Product")
            };

            return View(vm);
        }
    }
}
