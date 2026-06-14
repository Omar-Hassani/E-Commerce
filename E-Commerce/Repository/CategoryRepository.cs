using E_Commerce.Data;
using E_Commerce.Models;
using E_Commerce.Repository.IRepository;
using E_Commerce.Repository;

namespace E_Commerce.Repository
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        private readonly ApplicationDbContext _db;

        public CategoryRepository(ApplicationDbContext db) : base(db) // تمرير الـ DbContext للأب الـ Generic
        {
            _db = db;
        }

        public void Update(Category obj)
        {
            _db.Categories.Update(obj);
        }
    }
}