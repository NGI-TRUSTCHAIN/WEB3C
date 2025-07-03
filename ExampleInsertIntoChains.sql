INSERT INTO dbo.Chains (
    Id,
    Name,
    Description,
    UrlExplorer,
    ContractAddress,
    AdminAddress,
    RPCUrl,
    Logo,
    KeyVaultSecretRPCApiKey,
    KeyVaultSecretAdminAddressPrivateKey,
    KeyVaultSecretIPFSApiKey,
    KeyVaultSecretIPFSApiSecret,
    CreatedAt,
    UpdatedAt,
    IsDeleted,
    DeletedAt,
    [User],
    ExplorerName,
    OpenSeaBaseUrl,
    UrlChainHomePage
)
VALUES (
    '4F6733F9-2E5B-4E17-A828-1234567890AB',              -- Id: unique GUID for this network
    'SampleChain',                                       -- Name: human-readable chain name
    'SampleChain is a fictional L2 network used for demonstration purposes only.', -- Description
    'https://samplescan.io/tx/',                         -- UrlExplorer: base TX explorer URL
    '0x1234567890abcdef1234567890abcdef12345678',        -- ContractAddress: deployed main contract
    '0xabcdefabcdefabcdefabcdefabcdefabcdefabcd',        -- AdminAddress: administrator wallet
    'https://sample.infura.io/v3/your-api-key',          -- RPCUrl: public RPC endpoint
    '/brand/bc/SampleChain.svg',                         -- Logo: relative path to SVG logo
    'kv--secret-rpc-api-key',                             -- KeyVaultSecretRPCApiKey: secret name for RPC key
    'kv-secret-admin-private-key',                       -- KeyVaultSecretAdminAddressPrivateKey: secret name for admin PK
    'kv-secret-ipfs-api-key',                            -- KeyVaultSecretIPFSApiKey: secret name for IPFS key
    'kv-secret-ipfs-api-secret',                         -- KeyVaultSecretIPFSApiSecret: secret name for IPFS secret
    '2025-07-03 12:00:00',                               -- CreatedAt: record creation timestamp (UTC)
    NULL,                                                -- UpdatedAt: last update timestamp (NULL for new record)
    0,                                                   -- IsDeleted: soft-delete flag (0 = active)
    NULL,                                                -- DeletedAt: timestamp when deleted (NULL if active)
    'SYSTEM',                                            -- User: creator username or system tag
    'SampleScan',                                        -- ExplorerName: explorer display name
    'https://testnets.opensea.io/assets/sample/',        -- OpenSeaBaseUrl: OpenSea URL prefix for assets
    'https://samplechain.org/'                           -- UrlChainHomePage: official chain homepage
);
