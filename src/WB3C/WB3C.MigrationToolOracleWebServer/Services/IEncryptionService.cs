namespace WB3C.MigrationToolOracleWebServer.Services
{
    public interface IEncryptionService
    {
        string EncryptString(string plainText);
        string DecryptString(string cipherText);
    }
}
