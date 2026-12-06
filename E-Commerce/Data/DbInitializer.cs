using E_Commerce.Models;
using E_Commerce.Utility;
using Microsoft.AspNetCore.Identity;

namespace E_Commerce.Data
{
    /// <summary>
    /// بذر الأدوار وحساب المدير الافتراضي عند تشغيل التطبيق.
    /// كل دور يُفحص بشكل مستقل، لذلك لن يضيع دور الـ Customer إذا كان دور الـ Admin موجوداً مسبقاً.
    /// </summary>
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration, ILogger logger)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (var role in new[] { SD.Role_Admin, SD.Role_Customer })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // يمكن تغيير بيانات المدير من appsettings.json (قسم AdminUser) بدون تعديل الكود
            var adminEmail = configuration["AdminUser:Email"] ?? "admin@ecommerce.com";
            var adminPassword = configuration["AdminUser:Password"] ?? "Admin123*";
            var adminName = configuration["AdminUser:Name"] ?? "مدير المتجر";

            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    Name = adminName,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, adminPassword);
                if (!result.Succeeded)
                {
                    logger.LogError("فشل إنشاء حساب المدير: {Errors}",
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                    return;
                }
            }

            if (!await userManager.IsInRoleAsync(admin, SD.Role_Admin))
            {
                await userManager.AddToRoleAsync(admin, SD.Role_Admin);
            }
        }
    }
}
