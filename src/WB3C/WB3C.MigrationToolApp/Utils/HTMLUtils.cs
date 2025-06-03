using System.Security.Cryptography;
using System.Text;

namespace WB3C.MigrationToolApp.Utils
{
    public static class HTMLUtils
    {
        private readonly static string _charset = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        public static string GenerateHighEntropyId(int length = 10)
        {
            _ = new byte[length];
            var result = new StringBuilder(length);

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                byte[] randomBytes = new byte[4];

                for (int i = 0; i < length; i++)
                {
                    rng.GetBytes(randomBytes);

                    uint randomNumber = BitConverter.ToUInt32(randomBytes, 0);
                    long index = randomNumber % _charset.Length;

                    result.Append(_charset[(int)index]);
                }
            }

            return result.ToString();
        }
    }
}
