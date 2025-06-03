using Nethereum.ABI.FunctionEncoding.Attributes;
using Nethereum.Contracts;

namespace WB3C.BridgeChain.Nethereum;

[Function("mintNFT", "bool")]
public class MintNFTFunction : FunctionMessage
{
    [Parameter("address", "recipient", 1)]
    public string Recipient { get; set; }

    [Parameter("string", "tokenURI", 2)]
    public string TokenURI { get; set; }
}
