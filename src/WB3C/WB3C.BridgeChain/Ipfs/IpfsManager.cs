using Pinata.Client;
using System.Net.Mime;
using System.Text;

namespace WB3C.BridgeChain.Ipfs;

public class IpfsManager
{
    private readonly PinataClient _client;

    public IpfsManager(string apiKey, string secret)
    {
        var config = new Config
        {
            ApiKey = apiKey,
            ApiSecret = secret
        };
        _client = new PinataClient(config);
    }
    public async Task<string> StoreImage(byte[] stream, string idGroup) 
    { 
        MemoryStream memoryStream = new MemoryStream(stream);
        return await StoreImage(memoryStream, idGroup);
    }

    public async Task<string> StoreImage(Stream stream, string idGroup)
    {
        string idImage = "";
        try
        {
            var responseImage = await _client.Pinning.PinFileToIpfsAsync(content =>
            {
                var file = new StreamContent(stream);
                content.AddPinataFile(file, $"{idGroup}.png");
            });
            if (responseImage.IsSuccess)
            {
                idImage = responseImage.IpfsHash; 
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        return idImage;
    }
    public async Task<string> StoreMetadata(string metadata, string idGroup)
    {
        var options = new PinataOptions(); // optional
        var hash = "";
        try
        {
            options.CustomPinPolicy.AddOrUpdateRegion("NYC1", desiredReplicationCount: 1);

            var response = await _client.Pinning.PinFileToIpfsAsync(content =>
                {
                    var file = new StringContent(metadata, Encoding.UTF8, MediaTypeNames.Application.Json);

                    content.AddPinataFile(file, $"{idGroup}.json");
                },
                pinataOptions: options
            );

            if (response.IsSuccess)
            {
                hash = response.IpfsHash;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        return hash;
    }
}
