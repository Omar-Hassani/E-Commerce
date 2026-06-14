using E_Commerce.Data;
using E_Commerce.Repository.IRepository;
using E_Commerce.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using E_Commerce.Models;
using E_Commerce;
using Microsoft.AspNetCore.Identity.UI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// 🔥 التعديل الجذري هنا: تم التحويل إلى AddIdentity ودعم التطابق الكامل مع ApplicationUser وإضافة الأدوار Roles
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false; // تعطيل تأكيد الحساب بالبريد لتسهيل التجربة الحالية
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders(); // إضافة مجمّع التوكينات الافتراضي لدعم عمليات استعادة كلمة المرور وغيرها

builder.Services.AddControllersWithViews();

builder.Services.AddRazorPages(); // ◄ إضافة هذا السطر لحل المشكلة فوراً

// تسجيل نمط الـ Unit of Work داخل حاوية حقن الاعتماديات بدورة حياة Scoped
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
// تسجيل خدمة إرسال الإيميل (الوهمية) لحل مشكلة تفعيل الحسابات أثناء التطوير
builder.Services.AddTransient<IEmailSender, EmailSender>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// الترتيب الأمني الحرج: التحقق من الهوية (Authentication) أولاً، ثم الصلاحيات (Authorization)
app.UseAuthentication();
app.UseAuthorization();

// إعدادات التوجيه الخاصة بالـ Areas لدعم تقسيم إدارة المتجر عن صفحات الزوار
app.MapControllerRoute(
    name: "default",
    pattern: "{area=Customer}/{controller=Home}/{action=Index}/{id?}");

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// ---- كود بذر الأدوار والمستخدم الافتراضي (Role Seeding) ----
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    // 1. فحص وإنشاء الأدوار إذا لم تكن موجودة مسبقاً
    if (!roleManager.RoleExistsAsync(E_Commerce.Utility.SD.Role_Admin).GetAwaiter().GetResult())
    {
        roleManager.CreateAsync(new IdentityRole(E_Commerce.Utility.SD.Role_Admin)).GetAwaiter().GetResult();
        roleManager.CreateAsync(new IdentityRole(E_Commerce.Utility.SD.Role_Customer)).GetAwaiter().GetResult();

        // 2. إنشاء مستخدم مدير (Admin) افتراضي لأول مرة لتسجيل الدخول به
        var adminUser = new ApplicationUser
        {
            UserName = "admin@ecommerce.com",
            Email = "admin@ecommerce.com",
            Name = "عمر حساني",
            PhoneNumber = "1234567890",
            StreetAddress = "الشارع الرئيسي",
            City = "المدينة",
            EmailConfirmed = true
        };

        // إنشاء الحساب بكلمة مرور قوية
        var result = userManager.CreateAsync(adminUser, "Admin123*").GetAwaiter().GetResult();

        if (result.Succeeded)
        {
            // ربط هذا الحساب المخصص بدور الـ Admin
            userManager.AddToRoleAsync(adminUser, E_Commerce.Utility.SD.Role_Admin).GetAwaiter().GetResult();
        }
    }
}

// -------------------------------------------------------------

app.Run();