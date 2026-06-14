using E_Commerce.Repository.IRepository;

namespace E_Commerce.Repository.IRepository
{
    public interface IUnitOfWork
    {
        ICategoryRepository Category { get; }
        IProductRepository Product { get; }
        IShoppingCartRepository ShoppingCart { get; } // ◄ السطر الجديد المضاف هنا
        IOrderHeaderRepository OrderHeader { get; }
        IOrderDetailRepository OrderDetail { get; }

        // ميثود الحفظ الموحدة لكل الجداول
        void Save();
    }
}