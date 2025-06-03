using Microsoft.Extensions.Options;
using PuppeteerSharp;
using PuppeteerSharp.Media;
using Scriban;
using System.Net;
using System.Net.Mail;
using System.Text.Json;
using WB3C.Common.DTOS;
using WB3C.DataAccess.Enums;

namespace WB3C.MigrationToolOracleWebServer.Services;

public class EmailSenderStandardService : IEmailSenderStandardService
{
    #region CTORF

    private readonly IOptions<EmailConfiguration> _emailConfiguration;
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;
    private readonly ILogger<EmailSenderStandardService> _logger;

    public EmailSenderStandardService(
        IOptions<EmailConfiguration> emailConfiguration,
        IConfiguration configuration,
        HttpClient httpClient,
        ILogger<EmailSenderStandardService> logger)
    {
        _emailConfiguration = emailConfiguration;
        _configuration = configuration;
        _httpClient = httpClient;
        _logger = logger;
    }

    #endregion

    public async Task SendEmailTemplateAsync(
        string email,
        string subject,
        string lang,
        EmailTemplateEnum bodyName,
        object model,
        string? listCCMail = null,
        Attachment[]? attachments = null)
    {
        try
        {
            _logger.LogInformation($"generate email body {bodyName} to send to {email}");
            string emailBody = await GenerateEmailBodyAsync(bodyName, model).ConfigureAwait(false);

            _logger.LogInformation($"Create Mail Message");
            using var mailMessage = CreateMailMessage(email, subject, emailBody, listCCMail, attachments);
            
            _logger.LogInformation($"Create Smtp Client");
            using var smtpClient = CreateSmtpClient();

            _logger.LogInformation($"Send Email");
            await smtpClient.SendMailAsync(mailMessage).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Errore durante l'invio dell'email: {Message}", ex.Message);
            throw;
        }
    }

    private async Task<string> GenerateEmailBodyAsync(EmailTemplateEnum bodyName, object model)
    {
        try
        {
            var baseTemplate = await GetTemplateAsync("TemplateBase.html").ConfigureAwait(false);
            var bodyTemplate = await GetTemplateAsync($"{bodyName}.html").ConfigureAwait(false);

            string bodyContent = await bodyTemplate.RenderAsync(model).ConfigureAwait(false);

            string clientUrl = _configuration["ClientUrl"]!;
            string imageUrl = $"{clientUrl}/brand/wb3c_logo.png";

            _logger.LogInformation("Rendering template with logoImage={LogoImage}, currentDate={CurrentDate}", imageUrl,
                DateTime.Today.Year.ToString());

            var baseModel = new
            {
                logoimage = imageUrl,
                content = bodyContent,
                currentdate = DateTime.Today.Year.ToString()
            };

            return await baseTemplate.RenderAsync(baseModel).ConfigureAwait(false);
        }
        catch (Exception e)
        {
            _logger.LogError(e , "GenerateEmailBodyAsync error");
            throw new Exception();
        }
    }

    private MailMessage CreateMailMessage(string email, string subject, string body, string? listCCMail,
        Attachment[]? attachments)
    {
        try
        {
            var mailMessage = new MailMessage
            {
                From = new MailAddress(_emailConfiguration.Value.EmailAdministration),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(email);

            if (!string.IsNullOrEmpty(listCCMail))
            {
                AddCCRecipients(mailMessage, listCCMail);
            }

            if (attachments != null)
            {
                AddAttachments(mailMessage, attachments);
            }

            return mailMessage;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "CreateMailMessage error");
            throw new Exception();
        }
    }

    private void AddCCRecipients(MailMessage mailMessage, string listCCMail)
    {
        foreach (var ccMail in listCCMail.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            mailMessage.CC.Add(ccMail);
        }
    }

    private void AddAttachments(MailMessage mailMessage, Attachment[] attachments)
    {
        foreach (var attachment in attachments)
        {
            mailMessage.Attachments.Add(attachment);
        }
    }

    private SmtpClient CreateSmtpClient()
    {
        return new SmtpClient
        {
            EnableSsl = true,
            Host = _emailConfiguration.Value.Smtp,
            Port = _emailConfiguration.Value.Port,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            Credentials = new NetworkCredential(
                _emailConfiguration.Value.EmailFrom,
                _emailConfiguration.Value.ApiKey)
        };
    }

    public async Task<Template> GetTemplateAsync(string templateName)
    {
        string clientUrl = _configuration["ClientUrl"]!;
        string templateUrl = $"{clientUrl}/TemplateEmail/{templateName}";

        _logger.LogInformation("Recupero del template {TemplateName} da {TemplateUrl}", templateName, templateUrl);

        try
        {
            string templateContent = await _httpClient.GetStringAsync(templateUrl).ConfigureAwait(false);
            _logger.LogDebug("Contenuto del template recuperato: {TemplateContent}", templateContent);

            return Template.Parse(templateContent);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Errore nel recupero del template '{TemplateName}' da {TemplateUrl}: {Message}",
                templateName, templateUrl, ex.Message);
            throw new Exception($"Errore nel recupero del template '{templateName}' da {templateUrl}: {ex.Message}",
                ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Errore generico nel recupero del template '{TemplateName}' da {TemplateUrl}: {Message}", templateName,
                templateUrl, ex.Message);
            throw new Exception(
                $"Errore generico nel recupero del template '{templateName}' da {templateUrl}: {ex.Message}", ex);
        }
    }

    public async Task<byte[]> GeneratePdfFromHtml(string htmlContent)
    {
        try
        {
            await new BrowserFetcher().DownloadAsync().ConfigureAwait(false);
            await using var browser = await Puppeteer.LaunchAsync(new LaunchOptions { Headless = true });
            await using var page = await browser.NewPageAsync();

            await page.SetContentAsync(htmlContent);

            // Calcola dinamicamente l'altezza del contenuto
            var dimensions = await page.EvaluateFunctionAsync<JsonElement>(@"
    () => {
        const body = document.body;
        const html = document.documentElement;
        return {
            width: Math.max(body.scrollWidth, html.scrollWidth),
            height: Math.max(body.scrollHeight, html.scrollHeight)
        };
    }
");

            var heightPx = dimensions.GetProperty("height").GetInt32();

            var pdfOptions = new PdfOptions
            {
                PrintBackground = true,
                Width = "148mm",
                Height = $"{heightPx}px", // Altezza dinamica
                MarginOptions = new MarginOptions
                {
                    Top = "0px",
                    Bottom = "0px",
                    Left = "0px",
                    Right = "0px"
                }
            };

            var pdfBytes = await page.PdfDataAsync(pdfOptions);
            return pdfBytes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Errore durante la generazione del PDF: {Message}", ex.Message);
            throw;
        }
    }
}