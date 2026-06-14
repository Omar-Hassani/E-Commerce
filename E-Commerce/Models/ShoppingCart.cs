using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.Models
{
    public class ShoppingCart
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        [ValidateNever]
        public Product Product { get; set; } // ربط السلة بالمنتج

        [Range(1, 1000, ErrorMessage = "يرجى اختيار كمية بين 1 و 1000")]
        public int Count { get; set; } // كمية المنتج المضافة

        public string ApplicationUserId { get; set; }

        [ForeignKey("ApplicationUserId")]
        [ValidateNever]
        public ApplicationUser ApplicationUser { get; set; } // ربط السلة بالمستخدم المسجل حالياً

        [NotMapped]
        public double Price { get; set; } // خاصية برمجية فقط لحساب السعر الإجمالي لاحقاً دون حفظها بالـ DB
    }
}