using System.Security.Claims;
using E_Commerce.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace E_Commerce.Utility
{
    /// <summary>
    /// يضيف الاسم الكامل للمستخدم كـ Claim دائم داخل كوكي تسجيل الدخول.
    /// هذا أفضل من إضافته يدوياً في صفحة الدخول لأن الـ Claim يبقى موجوداً
    /// حتى عند إعادة توليد الكوكي (Security Stamp) أو بعد التسجيل الجديد.
    /// </summary>
    public class AppClaimsPrincipalFactory : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>
    {
        public AppClaimsPrincipalFactory(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IOptions<IdentityOptions> options)
            : base(userManager, roleManager, options)
        {
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            if (!string.IsNullOrWhiteSpace(user.Name))
            {
                identity.AddClaim(new Claim(SD.ClaimFullName, user.Name));
            }
            return identity;
        }
    }
}
