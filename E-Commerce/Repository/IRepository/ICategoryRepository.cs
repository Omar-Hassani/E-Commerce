using E_Commerce.Models;
using E_Commerce.Repository.IRepository;

namespace E_Commerce.Repository.IRepository
{
    // ترث العمليات العامة وتضيف عليها ميثود التعديل الخاصة بالقسم
    public interface ICategoryRepository : IRepository<Category>
    {
        void Update(Category obj);
    }
}