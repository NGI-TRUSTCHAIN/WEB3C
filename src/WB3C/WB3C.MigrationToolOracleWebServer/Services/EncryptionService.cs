using System.Security.Cryptography;
using System.Text;

namespace WB3C.MigrationToolOracleWebServer.Services
{
    public class EncryptionService : IEncryptionService
    {
        private readonly int _nonceSize = AesGcm.NonceByteSizes.MaxSize;
        private readonly int _tagSize = AesGcm.TagByteSizes.MaxSize;

        private readonly int _saltSize, _keySize, _keyDerivationIterations;

        private readonly string _password;
        private readonly ILogger<EncryptionService> _logger;

        public EncryptionService(IConfiguration configuration, IHostEnvironment environment, ILogger<EncryptionService> logger)
        {
            _logger = logger;
            if (!int.TryParse(configuration["Encryption:SaltSize"], out _saltSize))
            {
                throw new Exception("Invalid SaltSize configuration value");
            }

            if (!int.TryParse(configuration["Encryption:KeySize"], out _keySize))
            {
                throw new Exception("Invalid KeySize configuration value");
            }

            if (!int.TryParse(configuration["Encryption:KeyDerivationIterations"], out _keyDerivationIterations))
            {
                throw new Exception("Invalid KeyDerivationIterations configuration value");
            }

            if (environment.IsDevelopment())
            {
                _password = configuration["Encryption:Password"] ?? throw new Exception("Invalid Password configuration value");
            }
            else
            {
                var secretHelper = new SecretsManagerHelper();
                string secretName = configuration.GetSection("AWSSecret").GetValue<string>("ApplicationSecretName")!;
                var secretValue = secretHelper.GetSecretValueAsync(secretName).Result;
                _password = secretValue.EncryptionPassword ?? throw new Exception("Invalid Password configuration value from KeyVault");
            }
        }

        public string EncryptString(string plainText)
        {
            try
            {
                if (string.IsNullOrEmpty(plainText))
                {
                    throw new ArgumentException("Input must not be null or empty", nameof(plainText));
                }

                byte[] nonce = RandomNumberGenerator.GetBytes(_nonceSize);
                byte[] salt = RandomNumberGenerator.GetBytes(_saltSize);
                byte[] key = DeriveKey(_password, salt);
                byte[] inputBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] cipherData = new byte[inputBytes.Length];
                byte[] tag = new byte[_tagSize];

                using AesGcm aesGcm = new(key, _tagSize);

                aesGcm.Encrypt(nonce, inputBytes, cipherData, tag);

                return Convert.ToBase64String(nonce.Concat(tag).Concat(salt).Concat(cipherData).ToArray());
            }
            catch (Exception e)
            {
                _logger.LogError(e,"Encryption failed");
                throw new Exception(e.Message);
            }
        }

        public string DecryptString(string cipherText)
        {
            try
            {
                if (string.IsNullOrEmpty(cipherText))
                {
                    throw new ArgumentException("Input must not be null or empty", nameof(cipherText));
                }

                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                byte[] nonce = [.. cipherBytes.AsSpan(0, _nonceSize)];
                byte[] tag = [.. cipherBytes.AsSpan(_nonceSize, _tagSize)];
                byte[] salt = [.. cipherBytes.AsSpan(_nonceSize + _tagSize, _saltSize)];
                byte[] cipherData = [.. cipherBytes.AsSpan(_nonceSize + _tagSize + _saltSize)];

                byte[] key = DeriveKey(_password, salt);
                byte[] output = new byte[cipherData.Length];

                using AesGcm aesGcm = new(key, _tagSize);

                aesGcm.Decrypt(nonce, cipherData, tag, output);

                return Encoding.UTF8.GetString(output);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "decrypt failed");
                throw new Exception(e.Message);
            }
        }

        private byte[] DeriveKey(string password, byte[] salt)
        {
            try
            {
                using Rfc2898DeriveBytes rfc2898DeriveBytes = new(password, salt, _keyDerivationIterations, HashAlgorithmName.SHA256);

                return rfc2898DeriveBytes.GetBytes(_keySize);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "DeriveKey error");
                throw new Exception();
            }
        }
    }
}
