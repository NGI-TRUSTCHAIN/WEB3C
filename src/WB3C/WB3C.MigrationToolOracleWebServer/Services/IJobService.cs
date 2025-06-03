namespace WB3C.MigrationToolOracleWebServer.Services
{
    public interface IJobService
    {
        Task SendEmail();
        Task UpdateTransactionStatus();
    }
}
