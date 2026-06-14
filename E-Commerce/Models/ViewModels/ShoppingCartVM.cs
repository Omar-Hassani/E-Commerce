using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Collections.Generic;

namespace E_Commerce.Models
{
    public class ShoppingCartVM
    {
        // قائمة المنتجات الموجودة في السلة لعرضها كملخص للفاتورة
        public IEnumerable<ShoppingCart>? ShoppingCartList { get; set; }

        // كائن رأس الفاتورة لاستقبال بيانات الشحن (الاسم، العنوان، إلخ) والإجمالي الكلي
        public OrderHeader OrderHeader { get; set; }

             //🛠️ الخطوة 1: إنشاء الـ ShoppingCartVM.cs
            //الـ ViewModel هو كائن مجمع وظيفته دمج أكثر من موديل لخدمة واجهة مستخدم(View) واحدة.في حالتنا، صفحة الشحن تحتاج لرؤية قائمة المنتجات في السلة، وفي نفس الوقت تحتاج لكائن OrderHeader فارغ لكي يكتب فيه الزبون بيانات الشحن(الاسم، العنوان، الهاتف)
    }
}