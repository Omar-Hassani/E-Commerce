using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

namespace E_Commerce // ◄ تأكد أن الـ namespace يطابق اسم مشروعك بالضبط
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // في مرحلة التطوير، نترك الميثود فارغة لتمرير العملية دون الحاجة لسيرفر إيميل حقيقي
            return Task.CompletedTask;
        }
    }
}