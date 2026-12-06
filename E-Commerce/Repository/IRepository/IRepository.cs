using System.Linq.Expressions;

namespace E_Commerce.Repository.IRepository
{
    public interface IRepository<T> where T : class
    {
        // جلب كل العناصر مع إمكانية عمل تصفية (Filter) أو تضمين لجداول أخرى (Include Properties مثل جلب المنتج مع قسمه)
        IEnumerable<T> GetAll(Expression<Func<T, bool>>? filter = null, string? includeProperties = null);

        // جلب عنصر واحد بناءً على شرط معين
        T? Get(Expression<Func<T, bool>> filter, string? includeProperties = null);

        // فحص سريع لوجود عنصر يحقق الشرط دون جلب بياناته
        bool Any(Expression<Func<T, bool>> filter);

        // إضافة عنصر جديد
        void Add(T entity);

        // حذف عنصر
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entities);
    }
}