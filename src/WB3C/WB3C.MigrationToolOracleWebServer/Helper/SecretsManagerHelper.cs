using Amazon;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using Newtonsoft.Json;
using WB3C.Common.DTOS;

public class SecretsManagerHelper
{
    private readonly IAmazonSecretsManager _secretsManager;

    public SecretsManagerHelper()
    {
        _secretsManager = new AmazonSecretsManagerClient(RegionEndpoint.EUNorth1); // Cambia regione se necessario
    }

    public async Task<AwsSecretResponse> GetSecretValueAsync(string secretName)
    {
        try
        {
            var request = new GetSecretValueRequest
            {
                SecretId = secretName
            };

            var response = await _secretsManager.GetSecretValueAsync(request);

            return JsonConvert.DeserializeObject<AwsSecretResponse>(response.SecretString)!;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Errore nel recupero del secret: {ex.Message}");
            throw;
        }
    }
}