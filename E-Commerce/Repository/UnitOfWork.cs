using E_Commerce.Data;
using E_Commerce.Repository.IRepository;
using E_Commerce.Repository;

namespace E_Commerce.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;

        // تعريف المستودعات بالاعتماد على واجهاتها
        public ICategoryRepository Category { get; private set; }
        public IProductRepository Product { get; private set; }
        public IShoppingCartRepository ShoppingCart { get; private set; } // ◄ 1. إضافة الخاصية
        public IOrderHeaderRepository OrderHeader { get; private set; } // ◄ 1
        public IOrderDetailRepository OrderDetail { get; private set; } // ◄ 2
        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
            // هنا نقوم بإنشاء كائنات المستودعات وتمرير الـ db context لها
            Category = new CategoryRepository(_db);
            Product = new ProductRepository(_db);
            ShoppingCart = new ShoppingCartRepository(_db); // ◄ 2. تهيئة المستودع الجديد هنا
            OrderHeader = new OrderHeaderRepository(_db); // ◄ 3 تفعيل المستودع هنا
            OrderDetail = new OrderDetailRepository(_db); // ◄ 4 تفعيل المستودع هنا
        }

        // تنفيذ عملية الحفظ الفعلي في قاعدة البيانات
        public void Save()
        {
            _db.SaveChanges();
        }
    }
}