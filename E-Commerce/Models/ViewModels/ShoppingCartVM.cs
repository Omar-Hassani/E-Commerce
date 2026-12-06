using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace E_Commerce.Models
{
    // ViewModel يجمع منتجات السلة مع رأس الفاتورة (بيانات الشحن والإجمالي) لصفحة ملخص الطلب
    public class ShoppingCartVM
    {
        // لا تُرسل من الفورم، لذلك نستثنيها من التحقق
        [ValidateNever]
        public IEnumerable<ShoppingCart> ShoppingCartList { get; set; } = new List<ShoppingCart>();

        public OrderHeader OrderHeader { get; set; } = new();
    }
}
