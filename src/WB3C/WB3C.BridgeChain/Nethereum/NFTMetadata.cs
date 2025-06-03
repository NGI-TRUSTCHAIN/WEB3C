using System.Text.Json.Serialization;

namespace WB3C.BridgeChain.Nethereum;

public class NFTMetadata
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; }

    [JsonPropertyName("image")]
    public string? Image { get; set; }

    [JsonPropertyName("attributes")]
    public List<Trait> Attributes { get; set; }
}

public class Trait
{
    [JsonPropertyName("trait_type")]
    public string TraitType { get; set; }

    [JsonPropertyName("value")]
    public string Value { get; set; }
}
