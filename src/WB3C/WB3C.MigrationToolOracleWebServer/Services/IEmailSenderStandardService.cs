using System.Net.Mail;
using Scriban;
using WB3C.DataAccess.Enums;

namespace WB3C.MigrationToolOracleWebServer.Services
{
    public interface IEmailSenderStandardService
    {
        Task<Template> GetTemplateAsync(string templateName);
        Task<byte[]> GeneratePdfFromHtml(string htmlContent);
        Task SendEmailTemplateAsync(string email, string subject, string language, EmailTemplateEnum bodyName, object model, string? listCCMail = null, Attachment[]? attachments = null);
    }
}
