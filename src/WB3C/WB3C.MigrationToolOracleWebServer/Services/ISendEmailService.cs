using WB3C.DataAccess.Models;

namespace WB3C.MigrationToolOracleWebServer.Services
{
    public interface ISendEmailService
    {
        Task<SendEmail> CreateSendEmailAsync(SendEmail sendEmail);
        Task<SendEmail?> GetSendEmailByIdAsync(Guid id);
        Task<SendEmail?> UpdateSendEmailAsync(SendEmail sendEmail);
        Task<bool> DeleteSendEmailAsync(Guid id);
        Task<List<SendEmail>> GetAllSendEmailsAsync();
    }
}
