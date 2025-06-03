using Microsoft.EntityFrameworkCore;
using WB3C.DataAccess.Context;
using WB3C.DataAccess.Models;

namespace WB3C.MigrationToolOracleWebServer.Services
{
    public class SendEmailService: ISendEmailService
    {
        private readonly WB3CDbContext _context;

        public SendEmailService(WB3CDbContext context)
        {
            _context = context;
        }

        // Create
        public async Task<SendEmail> CreateSendEmailAsync(SendEmail sendEmail)
        {
            sendEmail.Id = Guid.NewGuid();
            sendEmail.DataInserimento = DateTime.UtcNow;
            sendEmail.Send = false;
            _context.SendEmails.Add(sendEmail);
            await _context.SaveChangesAsync();
            return sendEmail;
        }

        // Read
        public async Task<SendEmail?> GetSendEmailByIdAsync(Guid id)
        {
            return await _context.SendEmails.FindAsync(id);
        }

        // Update
        public async Task<SendEmail?> UpdateSendEmailAsync(SendEmail sendEmail)
        {
            var existingSendEmail = await _context.SendEmails.FindAsync(sendEmail.Id);
            if (existingSendEmail == null)
            {
                return null;
            }

            existingSendEmail.UserId = sendEmail.UserId;
            existingSendEmail.TemplateEmail = sendEmail.TemplateEmail;
            existingSendEmail.Send = sendEmail.Send;
            existingSendEmail.SentTime = sendEmail.SentTime;
            existingSendEmail.DataInserimento = sendEmail.DataInserimento;

            await _context.SaveChangesAsync();
            return existingSendEmail;
        }

        // Delete
        public async Task<bool> DeleteSendEmailAsync(Guid id)
        {
            var sendEmail = await _context.SendEmails.FindAsync(id);
            if (sendEmail == null)
            {
                return false;
            }

            _context.SendEmails.Remove(sendEmail);
            await _context.SaveChangesAsync();
            return true;
        }

        // List all
        public async Task<List<SendEmail>> GetAllSendEmailsAsync()
        {
            return await _context.SendEmails.ToListAsync();
        }
    }
}
