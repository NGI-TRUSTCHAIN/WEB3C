using Newtonsoft.Json;

namespace WB3C.Common.DTOS
{
    public class AwsSecretResponse
    {

        [JsonProperty("username", NullValueHandling = NullValueHandling.Ignore)]
        public string? Username { get; set; }

        [JsonProperty("password", NullValueHandling = NullValueHandling.Ignore)]
        public string? Password { get; set; }

        [JsonProperty("encryptionpassword", NullValueHandling = NullValueHandling.Ignore)]
        public string? EncryptionPassword { get; set; }
    }
}
