using System.ComponentModel.DataAnnotations.Schema;

namespace WB3C.DataAccess.Models;

[Table("Chains")]
public class Chain : BaseModel
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? UrlExplorer { get; set; }
    public string? ExplorerName { get; set; }
    public string? ContractAddress { get; set; }
    public string? AdminAddress { get; set; }
    public string? RPCUrl { get; set; }
    public string? Logo { get; set; }
    public string? OpenSeaBaseUrl { get; set; }
    public string? KeyVaultSecretRPCApiKey { get; set; }
    public string? KeyVaultSecretAdminAddressPrivateKey { get; set; }
    public string? KeyVaultSecretIPFSApiKey { get; set; }
    public string? KeyVaultSecretIPFSApiSecret { get; set; }
    public string? UrlChainHomePage { get; set; }
}
