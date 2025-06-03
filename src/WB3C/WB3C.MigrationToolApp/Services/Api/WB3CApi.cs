using Microsoft.Extensions.Localization;
using WB3C.Common.DTOS;
using WB3C.MigrationToolApp.LanguageLocalizations;

namespace WB3C.MigrationToolApp.Services.Api
{
    public class WB3CApi
    {
        private readonly IStringLocalizer<Resource> _localizer;
        private readonly HttpRequestService _httpRequestService;
        private readonly ToastService _toastService;

        public WB3CApi(HttpRequestService httpService, ToastService toastService, IStringLocalizer<Resource> localizer)
        {
            _httpRequestService = httpService;
            _toastService = toastService;
            _localizer = localizer;
        }

        public async Task<SourceBlockchainTransactionDetailsDTO?> GetCredentialDetail(RequestSourceBlockchainVerificationDTO body)
        {
            try
            {
                var response = await _httpRequestService.PostRequest<SourceBlockchainTransactionDetailsDTO?, RequestSourceBlockchainVerificationDTO>("OracleActions/credentialdetails", body, HttpMethod.Post);
                if (response != null && response.IsSuccess)
                    return response.Data;
                else
                    return null;
            }
            catch (Exception ex)
            {
                _toastService.ShowToast(ex.Message ?? _localizer["BaseErrorMessage"], Models.Enums.ToastLevelEnum.ERROR);
                return null;
            }
        }

        public async Task<List<ChainClientDTO>?> GetDestinationBlockchains()
        {
            try
            {
                var response = await _httpRequestService.GetRequest<List<ChainClientDTO>?>("OracleActions/getdestinationchain");
                if (response != null && response.IsSuccess)
                    return response.Data;
                else
                    return null;
            }
            catch (Exception ex)
            {
                _toastService.ShowToast(ex.Message ?? _localizer["BaseErrorMessage"], Models.Enums.ToastLevelEnum.ERROR);
                return null;
            }
        }

        public async Task<ExportBlockchainResultDTO?> ExportToBlockchain(Guid duplicationRequestId)
        {
            try
            {
                var response = await _httpRequestService.PostRequest<ExportBlockchainResultDTO?, ExportBlockchainRequestDTO>("OracleActions/exporttoblockchain", new ExportBlockchainRequestDTO()
                {
                    DuplicationRequestId = duplicationRequestId
                }, HttpMethod.Post);
                if (response != null && response.IsSuccess)
                    return response.Data;
                else
                    return null;
            }
            catch (Exception ex)
            {
                _toastService.ShowToast(ex.Message ?? _localizer["BaseErrorMessage"], Models.Enums.ToastLevelEnum.ERROR);
                return null;
            }
        }

        public async Task<DuplicationRequestDTO?> GetUserDuplicationRequest(Guid duplicationRequestId)
        {
            try
            {
                var response = await _httpRequestService.GetRequest<DuplicationRequestDTO?>($"OracleActions/getuserduplicationrequest?duplicationRequestId={duplicationRequestId}");
                if (response != null && response.IsSuccess)
                    return response.Data;
                else
                    return null;
            }
            catch (Exception ex)
            {
                _toastService.ShowToast(ex.Message ?? _localizer["BaseErrorMessage"], Models.Enums.ToastLevelEnum.ERROR);
                return null;
            }
        }

        public async Task<string?> GetEncryptedString(string value)
        {
            try
            {
                var response = await _httpRequestService.PostRequest<string?, string>($"Encryption/encrypt", value, HttpMethod.Post);
                if (response != null && response.IsSuccess)
                    return response.Data;
                else
                    return null;
            }
            catch (Exception ex)
            {
                _toastService.ShowToast(ex.Message ?? _localizer["BaseErrorMessage"], Models.Enums.ToastLevelEnum.ERROR);
                return null;
            }
        }

        public async Task<string?> GetDecryptedString(string value)
        {
            try
            {
                var response = await _httpRequestService.PostRequest<string?, string>($"Encryption/decrypt", value, HttpMethod.Post);
                if (response != null && response.IsSuccess)
                    return response.Data;
                else
                    return null;
            }
            catch (Exception ex)
            {
                _toastService.ShowToast(ex.Message ?? _localizer["BaseErrorMessage"], Models.Enums.ToastLevelEnum.ERROR);
                return null;
            }
        }
    }
}
