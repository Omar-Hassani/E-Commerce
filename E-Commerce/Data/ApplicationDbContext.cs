using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using E_Commerce.Models; // تأكد من استدعاء مجلد الـ Models هنا

namespace E_Commerce.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // إضافة الجداول الخاصة بنا إلى قاعدة البيانات
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ShoppingCart> ShoppingCarts { get; set; } // إضافة جدول السلة الجديد هنا
        public DbSet<OrderHeader> OrderHeaders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        // (اختياري) لإضافة بيانات أولية Seed Data عند إنشاء قاعدة البيانات
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // إضافة أقسام تجريبية
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "إلكترونيات", DisplayOrder = 1 },
                new Category { Id = 2, Name = "ملابس", DisplayOrder = 2 }
            );
        }
    }
}