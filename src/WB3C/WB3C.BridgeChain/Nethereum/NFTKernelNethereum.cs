using Nethereum.Contracts.ContractHandlers;
using Nethereum.Hex.HexTypes;
using Nethereum.Util;
using Nethereum.Web3;
using Nethereum.Web3.Accounts;
using Newtonsoft.Json.Linq;
using System.Numerics;
using WB3C.Common.DTOS;
using WB3C.DataAccess.Enums;


namespace WB3C.BridgeChain.Nethereum;

public class NFTKernelNethereum : INFTKernel
{
    //private readonly string _privateKey;
    //private readonly string _rpcUrl;
    //private readonly string _contractAddress;
    private readonly Account _account;
    private readonly ContractHandler _contractHandler;
    private readonly Web3 _web3; 


    public int GasLimit { get; set; } = 300000;
    public int GasPrice { get; set; } = 25;

    public string GetContractAddress => _contractHandler.ContractAddress;
    public string GetAccountAddress => _account.Address;

    public NFTKernelNethereum(string privateKey, string rpcUrl, string contractAddress)
    {
        if (string.IsNullOrEmpty(privateKey))
        {
            throw new ArgumentException($"'{nameof(privateKey)}' cannot be null or empty.", nameof(privateKey));
        }

        if (string.IsNullOrEmpty(rpcUrl))
        {
            throw new ArgumentException($"'{nameof(rpcUrl)}' cannot be null or empty.", nameof(rpcUrl));
        }

        if (string.IsNullOrEmpty(contractAddress))
        {
            throw new ArgumentException($"'{nameof(contractAddress)}' cannot be null or empty.", nameof(contractAddress));
        }
        //_privateKey = privateKey;
        //_rpcUrl = rpcUrl;
        //_contractAddress = contractAddress;

        try
        {
            _account = new Account(privateKey);
            _web3 = new Web3(_account, rpcUrl);

            _contractHandler = _web3.Eth.GetContractHandler(contractAddress);
        }
        catch (Exception ex)
        {
            throw new Exception("Error initializing NFTManagerNethereum", ex);
        }
    }
    public async Task<string> MintNFT(string recipientAddress, string NFTData = "")
    {
        string transaction = string.Empty;
        try
        {
            var mintFunction = new MintNFTFunction()
            {
                Recipient = recipientAddress,
                TokenURI = NFTData,
                FromAddress = _account.Address,
                Gas = new HexBigInteger(GasLimit),
                GasPrice = new HexBigInteger(Web3.Convert.ToWei(GasPrice, UnitConversion.EthUnit.Gwei)),
            };

            transaction = await _contractHandler.SendRequestAsync(mintFunction);

            if (string.IsNullOrEmpty(transaction))
                throw new Exception("Error on minting NFT");

        }
        catch (Exception ex)
        {
            throw new Exception("Error on minting NFT", ex);
        }
        return transaction;
    }

    public async Task<TransactionResultDTO?> GetEthereumTransactionStatusAsync(string transactionId, string openSeaBaseUrl)
    {
        var receipt = await _web3.Eth.Transactions.GetTransactionReceipt.SendRequestAsync(transactionId);
        if (receipt == null)
        {
            var transaction = await _web3.Eth.Transactions.GetTransactionByHash.SendRequestAsync(transactionId);
            if (transaction == null) return null;
            return new TransactionResultDTO
            {
                state = DestinationNFTState.Pending
            };
        }

        var status = receipt.Status.Value == 1 ? DestinationNFTState.Success : DestinationNFTState.Failed;

        string contractAddress = string.Empty;
        var tokenId = BigInteger.Zero;
        foreach (var log in receipt.Logs)
        {
            var logData = log as JObject;
            if (logData?["topics"] == null || logData["topics"]!.Count() < 4) continue;

            contractAddress = logData["address"]!.ToString();
            var tokenIdHex = logData["topics"]![3]!.ToString();
            tokenId = BigInteger.Parse(tokenIdHex.Substring(2), System.Globalization.NumberStyles.HexNumber);
            break; 
        }
        
        return new TransactionResultDTO
        {
            state = status,
            TestnetUrl = $"{openSeaBaseUrl}{contractAddress}/{tokenId}"
        };
    }

    public async Task<TransactionResultDTO?> GetPolygonTransactionStatusAsync(string transactionId, string openSeaBaseUrl)
    {
        var receipt = await _web3.Eth.Transactions.GetTransactionReceipt.SendRequestAsync(transactionId);
        if (receipt == null)
        {
            var transaction = await _web3.Eth.Transactions.GetTransactionByHash.SendRequestAsync(transactionId);
            if (transaction == null) return null;

            return new TransactionResultDTO
            {
                state = DestinationNFTState.Pending
            };
        }

        var status = receipt.Status.Value == 1 ? DestinationNFTState.Success : DestinationNFTState.Failed;

        string contractAddress = string.Empty;
        var tokenId = BigInteger.Zero;

        foreach (var log in receipt.Logs)
        {
            var logData = log as JObject;
            if (logData?["topics"] == null || logData["topics"]!.Count() < 4) continue;

            // Verifica che sia un evento Transfer (opzionale ma consigliato)
            string eventSignature = logData["topics"]![0]!.ToString().ToLower();
            if (eventSignature != "0xddf252ad1be2c89b69c2b068fc378daa952ba7f163c4a11628f55a4df523b3ef") continue;

            contractAddress = logData["address"]!.ToString();

            var tokenIdHex = logData["topics"]![3]!.ToString();
            tokenId = BigInteger.Parse(tokenIdHex.Substring(2), System.Globalization.NumberStyles.HexNumber);
            break;
        }

        string? testnetUrl = null;

        if (!string.IsNullOrEmpty(contractAddress) && tokenId > 0)
        {
            testnetUrl = $"{openSeaBaseUrl}{contractAddress}/{tokenId}";
        }

        return new TransactionResultDTO
        {
            state = status,
            TestnetUrl = testnetUrl
        };
    }
}
