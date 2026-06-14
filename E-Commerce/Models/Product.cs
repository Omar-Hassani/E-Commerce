using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المنتج مطلوب")]
        [Display(Name = "اسم المنتج")]
        public string Name { get; set; }

        [Required(ErrorMessage = "الوصف مطلوب")]
        [Display(Name = "الوصف")]
        public string Description { get; set; }

        [Required(ErrorMessage = "السعر مطلوب")]
        [Range(1, 100000, ErrorMessage = "السعر يجب أن يكون بين 1 و 100,000")]
        [Display(Name = "السعر")]
        [Column(TypeName = "decimal(18,2)")] // لتحديد دقة الرقم في قاعدة البيانات
        public decimal Price { get; set; }

        [Display(Name = "رابط الصورة")]
        public string? ImageUrl { get; set; } // سنخزن مسار الصورة فقط

        // ربط المنتج بالقسم (Foreign Key)
        [Required(ErrorMessage = "يجب اختيار قسم للمنتج")]
        [Display(Name = "القسم")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }
    }
}