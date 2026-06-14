using E_Commerce.Models;

namespace E_Commerce.Repository.IRepository
{
    public interface IOrderHeaderRepository : IRepository<OrderHeader>
    {
        void Update(OrderHeader obj);

        // ميثود إضافية واحترافية لتحديث حالة الطلب وحالة الدفع مباشرة في المستقبل
        void UpdateStatus(int id, string orderStatus, string? paymentStatus = null);
    }
}