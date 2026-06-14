using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Models
{
    // هذا الكلاس يرث من كلاس الهوية الافتراضي لكي نتمكن من إضافة حقول مخصصة مستقبلاً
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        // يمكنك إضافة حقول إضافية هنا لاحقاً مثل العنوان أو المدينة
        public string? StreetAddress { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
    }
}