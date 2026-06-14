using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم القسم مطلوب")]
        [Display(Name = "اسم القسم")]
        [StringLength(50)]
        public string Name { get; set; }

        [Display(Name = "الترتيب للعرض")]
        public int DisplayOrder { get; set; }

        // علاقة (One-to-Many): القسم الواحد يحتوي على عدة منتجات
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}