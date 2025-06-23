using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WB3C.Common.DTOS;
using WB3C.DataAccess.Context;
using WB3C.DataAccess.DTOs;
using WB3C.DataAccess.Models;

namespace WB3C.MigrationToolOracleWebServer.Services
{
    public class ChainsService : IChainsService
    {
        #region CTORF

        private readonly WB3CDbContext _context;
        private readonly ILogger<ChainsService> _logger;
        public ChainsService(WB3CDbContext context, ILogger<ChainsService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #endregion

        #region CREATE

        public async Task<ChainDTO> CreateChain(ChainDTO chainDTO)
        {
            try
            {
                var chain = new Chain
                {
                    Id = Guid.NewGuid(),
                    Name = chainDTO.Name,
                    Description = chainDTO.Description,
                    UrlExplorer = chainDTO.UrlExplorer,
                    ContractAddress = chainDTO.ContractAddress,
                    AdminAddress = chainDTO.AdminAddress,
                    RPCUrl = chainDTO.RPCUrl,
                    Logo = chainDTO.Logo,
                    KeyVaultSecretRPCApiKey = chainDTO.KeyVaultSecretRPCApiKey,
                    KeyVaultSecretAdminAddressPrivateKey = chainDTO.KeyVaultSecretAdminAddressPrivateKey,
                    KeyVaultSecretIPFSApiKey = chainDTO.KeyVaultSecretIPFSApiKey,
                    KeyVaultSecretIPFSApiSecret = chainDTO.KeyVaultSecretIPFSApiSecret,
                    ExplorerName = chainDTO.ExplorerName,
                    OpenSeaBaseUrl = chainDTO.OpenSeaBaseUrl
                };

                _context.Chains.Add(chain);
                await _context.SaveChangesAsync();
                return chainDTO;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "SQL connection error in CreateChain");
                throw new Exception("SQLError");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateChain");
                throw new Exception("GenericError");
            }
        }

        #endregion

        #region READ

        public async Task<IEnumerable<ChainDTO>> GetChains()
        {
            try
            {
                var chains = await _context.Chains.Where(chain => !chain.IsDeleted)
                    .Select(chain => new ChainDTO
                    {
                        Id = chain.Id,
                        Name = chain.Name,
                        Description = chain.Description,
                        UrlExplorer = chain.UrlExplorer,
                        ContractAddress = chain.ContractAddress,
                        AdminAddress = chain.AdminAddress,
                        RPCUrl = chain.RPCUrl,
                        Logo = chain.Logo,
                        KeyVaultSecretRPCApiKey = chain.KeyVaultSecretRPCApiKey,
                        KeyVaultSecretAdminAddressPrivateKey = chain.KeyVaultSecretAdminAddressPrivateKey,
                        KeyVaultSecretIPFSApiKey = chain.KeyVaultSecretIPFSApiKey,
                        KeyVaultSecretIPFSApiSecret = chain.KeyVaultSecretIPFSApiSecret,
                        ExplorerName = chain.ExplorerName,
                        OpenSeaBaseUrl = chain.OpenSeaBaseUrl
                    })
                    .ToListAsync();

                return chains;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "SQL connection error in GetChains");
                throw new Exception("SQLError");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetChains");
                throw new Exception("GenericError");
            }
        }

        public async Task<ChainDTO> GetChain(Guid id)
        {
            try
            {
                var chain = await _context.Chains.Where(chain => !chain.IsDeleted)
                    .Where(c => c.Id == id)
                    .Select(c => new ChainDTO
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Description = c.Description,
                        UrlExplorer = c.UrlExplorer,
                        ContractAddress = c.ContractAddress,
                        AdminAddress = c.AdminAddress,
                        RPCUrl = c.RPCUrl,
                        Logo = c.Logo,
                        KeyVaultSecretRPCApiKey = c.KeyVaultSecretRPCApiKey,
                        KeyVaultSecretAdminAddressPrivateKey = c.KeyVaultSecretAdminAddressPrivateKey,
                        KeyVaultSecretIPFSApiKey = c.KeyVaultSecretIPFSApiKey,
                        KeyVaultSecretIPFSApiSecret = c.KeyVaultSecretIPFSApiSecret,
                        ExplorerName = c.ExplorerName,
                        OpenSeaBaseUrl = c.OpenSeaBaseUrl
                    })
                    .FirstOrDefaultAsync();

                if (chain == null)
                {
                    throw new NullReferenceException($"Chain not found for {id.ToString()}");
                }
                return chain;
            }
            catch (NullReferenceException ex)
            {
                _logger.LogError(ex, ex.Message);
                throw new Exception("ChainNotFound");
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "SQL connection error in GetDestinationChain");
                throw new Exception("SQLError");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetDestinationChain");
                throw new Exception("GenericError");
            }
        }

        public async Task<IEnumerable<ChainClientDTO>> GetDestinationChain()
        {
            try
            {
                var chains = await _context.Chains.Where(chain => !chain.IsDeleted)
                    .Select(chain => new ChainClientDTO
                    {
                        Id = chain.Id,
                        Name = chain.Name,
                        Description = chain.Description,
                        Logo = chain.Logo,
                        UrlHomePage = chain.UrlChainHomePage,
                    })
                    .ToListAsync();

                return chains;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "SQL connection error in GetDestinationChain");
                throw new Exception("SQLError");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetDestinationChain");
                throw new Exception("GenericError");
            }
        }

        #endregion

        #region UPDATE

        public async Task UpdateChain(Guid id, ChainDTO chainDTO)
        {
            try
            {

                if (id != chainDTO.Id)
                {
                    throw new ArgumentException("Id mismatch");
                }

                var chain = await _context.Chains.Where(chain => !chain.IsDeleted).FirstOrDefaultAsync(x => x.Id == id);
                if (chain == null)
                {
                    throw new NullReferenceException($"Chain not found for {id.ToString()}");
                }

                chain.Name = chainDTO.Name;
                chain.Description = chainDTO.Description;
                chain.UrlExplorer = chainDTO.UrlExplorer;
                chain.ContractAddress = chainDTO.ContractAddress;
                chain.AdminAddress = chainDTO.AdminAddress;
                chain.RPCUrl = chainDTO.RPCUrl;
                chain.Logo = chainDTO.Logo;
                chain.KeyVaultSecretRPCApiKey = chainDTO.KeyVaultSecretRPCApiKey;
                chain.KeyVaultSecretAdminAddressPrivateKey = chainDTO.KeyVaultSecretAdminAddressPrivateKey;
                chain.KeyVaultSecretIPFSApiKey = chainDTO.KeyVaultSecretIPFSApiKey;
                chain.KeyVaultSecretIPFSApiSecret = chainDTO.KeyVaultSecretIPFSApiSecret;
                chain.ExplorerName = chainDTO.ExplorerName;
                chain.OpenSeaBaseUrl = chainDTO.OpenSeaBaseUrl;

                _context.Entry(chain).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
            catch (NullReferenceException ex)
            {
                _logger.LogError(ex, ex.Message);
                throw new Exception("ChainNotFound");
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "SQL connection error in UpdateChain");
                throw new Exception("SQLError");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in UpdateChain");
                throw new Exception("GenericError");
            }

        }

        #endregion

        #region DELETE
        public async Task DeleteChain(Guid id)
        {
            try
            {
                var chain = await _context.Chains.Where(chain => !chain.IsDeleted).FirstOrDefaultAsync(x => x.Id == id);
                if (chain == null)
                {
                    throw new NullReferenceException($"Chain not found for {id.ToString()}");
                }

                _context.Chains.Remove(chain);
                await _context.SaveChangesAsync();
            }
            catch (NullReferenceException ex)
            {
                _logger.LogError(ex, ex.Message);
                throw new Exception("ChainNotFound");
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "SQL connection error in DeleteChain");
                throw new Exception("SQLError");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DeleteChain");
                throw new Exception("GenericError");
            }
        }

        #endregion

    }
}
