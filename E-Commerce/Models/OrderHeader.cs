using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.Models
{
    public class OrderHeader
    {
        public int Id { get; set; }

        // ربط الطلب بالمستخدم (جعلناه يقبل Null مؤقتاً للتطوير بدون Identity)
        public string? ApplicationUserId { get; set; }
        [ForeignKey("ApplicationUserId")]
        [ValidateNever]
        public ApplicationUser? ApplicationUser { get; set; }

        // تفاصيل التوقيت والمال
        [Required]
        public DateTime OrderDate { get; set; }
        public DateTime ShippingDate { get; set; }
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal OrderTotal { get; set; }

        // حالات الطلب (مثال: Pending, Approved, Shipped, Cancelled)
        public string? OrderStatus { get; set; }
        public string? PaymentStatus { get; set; }

        // بيانات الشحن والتوصيل التي سيكتبها الزبون بيده في صفحة الـ Summary
        [Required(ErrorMessage = "يرجى إدخال اسم المستلم")]
        public string Name { get; set; }
        [Required(ErrorMessage = "يرجى إدخال رقم الهاتف")]
        public string PhoneNumber { get; set; }
        [Required(ErrorMessage = "يرجى إدخال عنوان الشارع")]
        public string StreetAddress { get; set; }
        [Required(ErrorMessage = "يرجى إدخال المدينة")]
        public string City { get; set; }
        [Required(ErrorMessage = "يرجى إدخال الرمز البريدي")]
        public string PostalCode { get; set; }
    }
}