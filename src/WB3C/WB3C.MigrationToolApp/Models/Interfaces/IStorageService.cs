namespace WB3C.MigrationToolApp.Models.Interfaces
{
    public interface IStorageService
    {
        public Task Init();
        public Task Save(ValueToStore keyValue);
        public Task<string> Read(string keyName);
        public Task<string> DeleteKey(string keyName);
        public Task Clear();
    }
}
