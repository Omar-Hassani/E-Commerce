using E_Commerce.Models;
using E_Commerce.Repository.IRepository;

namespace E_Commerce.Repository.IRepository
{
    public interface IProductRepository : IRepository<Product>
    {
        void Update(Product obj);
    }
}