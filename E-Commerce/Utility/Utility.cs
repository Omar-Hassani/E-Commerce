namespace E_Commerce.Utility
{
    public static class SD
    {
        // الأدوار
        public const string Role_Admin = "Admin";
        public const string Role_Customer = "Customer";

        // حالات الطلب
        public const string StatusPending = "Pending";
        public const string StatusApproved = "Approved";
        public const string StatusShipped = "Shipped";
        public const string StatusCancelled = "Cancelled";

        // حالات الدفع
        public const string PaymentStatusPending = "Pending";

        // اسم الـ Claim الذي يحمل الاسم الكامل للمستخدم (يُعرض في شريط التنقل)
        public const string ClaimFullName = "CustomName";

        // إعدادات رفع الصور
        public const long MaxImageSizeBytes = 5 * 1024 * 1024; // 5MB
        public static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif", ".jfif" };
        public const string ProductImagesFolder = "images/products";

        // ترجمة حالة الطلب للعربية لعرضها في الواجهة
        public static string StatusLabel(string? status) => status switch
        {
            StatusPending => "قيد المراجعة",
            StatusApproved => "مؤكد",
            StatusShipped => "تم الشحن",
            StatusCancelled => "ملغى",
            _ => status ?? "-"
        };

        // كلاس CSS المناسب لكل حالة
        public static string StatusClass(string? status) => status switch
        {
            StatusPending => "status-pending",
            StatusApproved => "status-approved",
            StatusShipped => "status-shipped",
            StatusCancelled => "status-cancelled",
            _ => "status-pending"
        };
    }
}
