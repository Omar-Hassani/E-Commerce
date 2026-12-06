using System.Globalization;
using E_Commerce;
using E_Commerce.Data;
using E_Commerce.Models;
using E_Commerce.Repository;
using E_Commerce.Repository.IRepository;
using E_Commerce.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ───────────── قاعدة البيانات ─────────────
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// ───────────── الهوية والصلاحيات ─────────────
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.User.RequireUniqueEmail = true;

    // قفل الحساب مؤقتاً بعد 5 محاولات خاطئة لحمايته من التخمين
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddClaimsPrincipalFactory<AppClaimsPrincipalFactory>() // إضافة الاسم الكامل للـ Claims بشكل دائم
    .AddDefaultTokenProviders()
    .AddDefaultUI(); // تفعيل باقي صفحات الـ Identity (نسيت كلمة المرور، رفض الوصول...)

// AddIdentity وحدها توجّه إلى /Account/Login غير الموجودة، لذلك نحدد المسارات الصحيحة صراحة
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
});

// ───────────── MVC ─────────────
builder.Services.AddControllersWithViews(options =>
{
    // حماية جميع طلبات POST من هجمات CSRF تلقائياً
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});
builder.Services.AddRazorPages();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddTransient<IEmailSender, EmailSender>();

var app = builder.Build();

// ───────────── خط معالجة الطلبات ─────────────
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    // المسار يجب أن يتضمن الـ Area لأن التوجيه الافتراضي يبدأ بـ {area}
    app.UseExceptionHandler("/Customer/Home/Error");
    app.UseHsts();
}

// صفحات أخطاء لطيفة (404 وغيرها) بدلاً من صفحة المتصفح الفارغة
app.UseStatusCodePagesWithReExecute("/Customer/Home/StatusCodePage", "?code={0}");

app.UseHttpsRedirection();
app.UseStaticFiles();

// ثقافة ثابتة لتوحيد تنسيق العملة والتواريخ والأرقام العشرية في كل الصفحات
var culture = new CultureInfo("en-US");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culture),
    SupportedCultures = new[] { culture },
    SupportedUICultures = new[] { culture }
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{area=Customer}/{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// ───────────── بذر الأدوار وحساب المدير ─────────────
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        await DbInitializer.SeedAsync(scope.ServiceProvider, app.Configuration, logger);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "حدث خطأ أثناء بذر قاعدة البيانات");
    }
}

app.Run();
