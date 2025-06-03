using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WB3C.Common.DTOS;
using WB3C.DataAccess.Context;
using WB3C.DataAccess.DTOs;
using WB3C.DataAccess.Enums;
using WB3C.DataAccess.Models;

namespace WB3C.MigrationToolOracleWebServer.Services
{
    public class DuplicationRequestsService: IDuplicationRequestsService
    {
        #region CTORF

        private readonly WB3CDbContext _context;
        private readonly ILogger<DuplicationRequestsService> _logger;

        public DuplicationRequestsService(WB3CDbContext context, ILogger<DuplicationRequestsService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #endregion

        #region CREATE

        public async Task<DuplicationRequestDTO> CreateDuplicationRequest(DuplicationRequestDTO duplicationRequestDTO)
        {
            try
            {
                var duplicationRequest = new DuplicationRequest
                {
                    Id = duplicationRequestDTO.Id,
                    PaymentId = duplicationRequestDTO.PaymentId,
                    PaymentState = duplicationRequestDTO.PaymentState,
                    DestinationChainId = duplicationRequestDTO.DestinationChainId,
                    UserNameCompany = duplicationRequestDTO.UserNameCompany,
                    UserEmail = duplicationRequestDTO.UserEmail,
                    DestinationNFTName = duplicationRequestDTO.DestinationNFTName,
                    DestinationNFTId = duplicationRequestDTO.DestinationNFTId,
                    DestinationNFTTransaction = duplicationRequestDTO.DestinationNFTTransaction,
                    DestinationNFTUrl = duplicationRequestDTO.DestinationNFTUrl,
                    DestinationNFTUrl2 = duplicationRequestDTO.DestinationNFTUrl2,
                    DestinationNFTState = (DestinationNFTState?)duplicationRequestDTO.DestinationNFTState,
                    DestinationNFTError = duplicationRequestDTO.DestinationNFTError,
                    SourceNFTName = duplicationRequestDTO.SourceNFTName,
                    SourceNFTAssetId = duplicationRequestDTO.SourceNFTAssetId,
                    SourceNFTUnitName = duplicationRequestDTO.SourceNFTUnitName,
                    SourceNFTSender = duplicationRequestDTO.SourceNFTSender,
                    SourceNFTReceiver = duplicationRequestDTO.SourceNFTReceiver,
                    SourceNFTTransaction = duplicationRequestDTO.SourceNFTTransaction,
                    SourceNFTTransactionUrl = duplicationRequestDTO.SourceNFTTransactionUrl,
                    UrlMetadata = duplicationRequestDTO.UrlMetadata,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false,
                    User = "MigrationTool"
                };

                _context.DuplicationRequests.Add(duplicationRequest);
                await _context.SaveChangesAsync();
                return duplicationRequestDTO;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "SQL connection error in CreateDuplicationRequest");
                throw new Exception("SQLError");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateDuplicationRequest");
                throw new Exception("GenericError");
            }
        }

        #endregion

        #region READ

        public async Task<IEnumerable<DuplicationRequestDTO>> GetDuplicationRequests()
        {
            try
            {
                var duplicationRequests = await _context.DuplicationRequests
                    .Select(dr => new DuplicationRequestDTO
                    {
                        Id = dr.Id,
                        PaymentId = dr.PaymentId,
                        PaymentState = dr.PaymentState,
                        DestinationChainId = dr.DestinationChainId,
                        UserNameCompany = dr.UserNameCompany,
                        UserEmail = dr.UserEmail,
                        DestinationNFTName = dr.DestinationNFTName,
                        DestinationNFTId = dr.DestinationNFTId,
                        DestinationNFTTransaction = dr.DestinationNFTTransaction,
                        DestinationNFTUrl = dr.DestinationNFTUrl,
                        DestinationNFTUrl2 = dr.DestinationNFTUrl2,
                        DestinationNFTState = (int?)dr.DestinationNFTState,
                        DestinationNFTError = dr.DestinationNFTError,
                        SourceNFTName = dr.SourceNFTName,
                        SourceNFTAssetId = dr.SourceNFTAssetId,
                        SourceNFTUnitName = dr.SourceNFTUnitName,
                        SourceNFTSender = dr.SourceNFTSender,
                        SourceNFTReceiver = dr.SourceNFTReceiver,
                        SourceNFTTransaction = dr.SourceNFTTransaction,
                        SourceNFTTransactionUrl = dr.SourceNFTTransactionUrl,
                        UrlMetadata = dr.UrlMetadata
                    })
                    .ToListAsync();
                return duplicationRequests;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "SQL connection error in GetDuplicationRequests");
                throw new Exception("SQLError");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetDuplicationRequests");
                throw new Exception("GenericError");
            }
        }
        public async Task<DuplicationRequestDTO> GetDuplicationRequest(Guid id)
        {
            try
            {
                var duplicationRequest = await _context.DuplicationRequests
                    .Include(x => x.DestinationChain)
                    .Where(dr => dr.Id == id)
                    .Select(dr => new DuplicationRequestDTO
                    {
                        Id = dr.Id,
                        PaymentId = dr.PaymentId,
                        PaymentState = dr.PaymentState,
                        DestinationChainId = dr.DestinationChainId,
                        UserNameCompany = dr.UserNameCompany,
                        UserEmail = dr.UserEmail,
                        DestinationNFTName = dr.DestinationNFTName,
                        DestinationNFTId = dr.DestinationNFTId,
                        DestinationNFTTransaction = dr.DestinationNFTTransaction,
                        DestinationNFTUrl = dr.DestinationNFTUrl,
                        DestinationNFTUrl2 = dr.DestinationNFTUrl2,
                        DestinationNFTState = (int?)dr.DestinationNFTState,
                        DestinationNFTError = dr.DestinationNFTError,
                        SourceNFTName = dr.SourceNFTName,
                        SourceNFTAssetId = dr.SourceNFTAssetId,
                        SourceNFTUnitName = dr.SourceNFTUnitName,
                        SourceNFTSender = dr.SourceNFTSender,
                        SourceNFTReceiver = dr.SourceNFTReceiver,
                        SourceNFTTransaction = dr.SourceNFTTransaction,
                        SourceNFTTransactionUrl = dr.SourceNFTTransactionUrl,
                        UrlMetadata = dr.UrlMetadata,
                        Chain = new ChainDTO()
                        {
                            Id = dr.DestinationChain!.Id,
                            Description = dr.DestinationChain.Description
                        }
                    })
                    .FirstOrDefaultAsync();

                if (duplicationRequest == null)
                {
                    throw new NullReferenceException($"Duplication request not found for {id.ToString()}");
                }

                _logger.LogInformation("GetDuplicationRequest: {duplicationRequest}", duplicationRequest);
                return duplicationRequest;
            }
            catch (NullReferenceException ex)
            {
                _logger.LogError(ex, ex.Message);
                throw new Exception("DuplicationRequestNotFound", ex);

            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "SQL connection error in GetDuplicationRequest");
                throw new Exception("SQLError");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetDuplicationRequest");
                throw new Exception("GenericError");
            }
        }

        #endregion

        #region UPDATE

        public async Task<DuplicationRequestDTO> UpdateDuplicationRequest(DuplicationRequestDTO duplicationRequestDTO)
        {
            try
            {
                var duplicationRequest = await _context.DuplicationRequests.FindAsync(duplicationRequestDTO.Id);
                if (duplicationRequest == null)
                {
                    throw new NullReferenceException($"Duplication Request not found for id: {duplicationRequestDTO.Id}");
                }

                duplicationRequest.PaymentId = duplicationRequestDTO.PaymentId;
                duplicationRequest.PaymentState = duplicationRequestDTO.PaymentState;
                duplicationRequest.DestinationChainId = duplicationRequestDTO.DestinationChainId;
                duplicationRequest.UserNameCompany = duplicationRequestDTO.UserNameCompany;
                duplicationRequest.UserEmail = duplicationRequestDTO.UserEmail;
                duplicationRequest.DestinationNFTName = duplicationRequestDTO.DestinationNFTName;
                duplicationRequest.DestinationNFTId = duplicationRequestDTO.DestinationNFTId;
                duplicationRequest.DestinationNFTTransaction = duplicationRequestDTO.DestinationNFTTransaction;
                duplicationRequest.DestinationNFTUrl = duplicationRequestDTO.DestinationNFTUrl;
                duplicationRequest.DestinationNFTUrl2 = duplicationRequestDTO.DestinationNFTUrl2;
                duplicationRequest.DestinationNFTState = (DestinationNFTState?)duplicationRequestDTO.DestinationNFTState;
                duplicationRequest.DestinationNFTError = duplicationRequestDTO.DestinationNFTError;
                duplicationRequest.SourceNFTName = duplicationRequestDTO.SourceNFTName;
                duplicationRequest.SourceNFTAssetId = duplicationRequestDTO.SourceNFTAssetId;
                duplicationRequest.SourceNFTUnitName = duplicationRequestDTO.SourceNFTUnitName;
                duplicationRequest.SourceNFTSender = duplicationRequestDTO.SourceNFTSender;
                duplicationRequest.SourceNFTReceiver = duplicationRequestDTO.SourceNFTReceiver;
                duplicationRequest.SourceNFTTransaction = duplicationRequestDTO.SourceNFTTransaction;
                duplicationRequest.SourceNFTTransactionUrl = duplicationRequestDTO.SourceNFTTransactionUrl;
                duplicationRequest.UrlMetadata = duplicationRequestDTO.UrlMetadata;
                duplicationRequest.UpdatedAt = DateTime.UtcNow;
                duplicationRequest.User = "MigrationTool";

                _context.Entry(duplicationRequest).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return duplicationRequestDTO;
            }
            catch (NullReferenceException ex)
            {
                _logger.LogError(ex, ex.Message);
                throw new Exception("DuplicationRequestNotFound");

            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "SQL connection error in UpdateDuplicationRequest");
                throw new Exception("SQLError");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in UpdateDuplicationRequest");
                throw new Exception("GenericError");
            }
        }

        public async Task<DuplicationRequestDTO> PatchDuplicationRequest(DuplicationRequestDTO duplicationRequestDTO)
        {
            try
            {
                var duplicationRequest = await _context.DuplicationRequests.FindAsync(duplicationRequestDTO.Id);
                if (duplicationRequest == null)
                {
                    throw new NullReferenceException($"Duplication Request not found for id: {duplicationRequestDTO.Id}");
                }

                void UpdateIfNotNull<T>(Action<T> updateAction, T newValue)
                {
                    if (newValue != null)
                    {
                        updateAction(newValue);
                    }
                }

                UpdateIfNotNull(value => duplicationRequest.PaymentId = value, duplicationRequestDTO.PaymentId);
                UpdateIfNotNull(value => duplicationRequest.PaymentState = value, duplicationRequestDTO.PaymentState);
                UpdateIfNotNull(value => duplicationRequest.DestinationChainId = value, duplicationRequestDTO.DestinationChainId);
                UpdateIfNotNull(value => duplicationRequest.UserNameCompany = value, duplicationRequestDTO.UserNameCompany);
                UpdateIfNotNull(value => duplicationRequest.UserEmail = value, duplicationRequestDTO.UserEmail);
                UpdateIfNotNull(value => duplicationRequest.DestinationNFTName = value, duplicationRequestDTO.DestinationNFTName);
                UpdateIfNotNull(value => duplicationRequest.DestinationNFTId = value, duplicationRequestDTO.DestinationNFTId);
                UpdateIfNotNull(value => duplicationRequest.DestinationNFTTransaction = value, duplicationRequestDTO.DestinationNFTTransaction);
                UpdateIfNotNull(value => duplicationRequest.DestinationNFTUrl = value, duplicationRequestDTO.DestinationNFTUrl);
                UpdateIfNotNull(value => duplicationRequest.DestinationNFTUrl2 = value, duplicationRequestDTO.DestinationNFTUrl2);
                UpdateIfNotNull(value => duplicationRequest.DestinationNFTState = value, duplicationRequestDTO.DestinationNFTState.HasValue ? (DestinationNFTState?)duplicationRequestDTO.DestinationNFTState : null);
                UpdateIfNotNull(value => duplicationRequest.DestinationNFTError = value, duplicationRequestDTO.DestinationNFTError);
                UpdateIfNotNull(value => duplicationRequest.SourceNFTName = value, duplicationRequestDTO.SourceNFTName);
                UpdateIfNotNull(value => duplicationRequest.SourceNFTAssetId = value, duplicationRequestDTO.SourceNFTAssetId);
                UpdateIfNotNull(value => duplicationRequest.SourceNFTUnitName = value, duplicationRequestDTO.SourceNFTUnitName);
                UpdateIfNotNull(value => duplicationRequest.SourceNFTSender = value, duplicationRequestDTO.SourceNFTSender);
                UpdateIfNotNull(value => duplicationRequest.SourceNFTReceiver = value, duplicationRequestDTO.SourceNFTReceiver);
                UpdateIfNotNull(value => duplicationRequest.SourceNFTTransaction = value, duplicationRequestDTO.SourceNFTTransaction);
                UpdateIfNotNull(value => duplicationRequest.SourceNFTTransactionUrl = value, duplicationRequestDTO.SourceNFTTransactionUrl);
                UpdateIfNotNull(value => duplicationRequest.UrlMetadata = value, duplicationRequestDTO.UrlMetadata);

                duplicationRequest.UpdatedAt = DateTime.UtcNow;
                duplicationRequest.User = "MigrationTool";

                _context.Entry(duplicationRequest).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return duplicationRequestDTO;
            }
            catch (NullReferenceException ex)
            {
                _logger.LogError(ex, ex.Message);
                throw new Exception("DuplicationRequestNotFound");

            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "SQL connection error in PatchDuplicationRequest");
                throw new Exception("SQLError");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in PatchDuplicationRequest");
                throw new Exception("GenericError");
            }
        }

        #endregion

        #region DELETE

        public async Task<string> DeleteDuplicationRequest(Guid id)
        {
            try
            {
                var duplicationRequest = await _context.DuplicationRequests.FindAsync(id);
                if (duplicationRequest == null)
                {
                    throw new NullReferenceException($"Duplication Request not found for id: {id}");
                }

                duplicationRequest.IsDeleted = true;
                duplicationRequest.DeletedAt = DateTime.UtcNow;

                _context.DuplicationRequests.Update(duplicationRequest);
                await _context.SaveChangesAsync();

                return $"Duplication Request deleted successfully for id: {id}";
            }
            catch (NullReferenceException ex)
            {
                _logger.LogError(ex, ex.Message);
                throw new Exception("DuplicationRequestNotFound");

            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "SQL connection error in DeleteDuplicationRequest");
                throw new Exception("SQLError");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DeleteDuplicationRequest");
                throw new Exception("GenericError");
            }
        } 
        #endregion
    }
}
