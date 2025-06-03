using Microsoft.Extensions.Localization;
using WB3C.Common.DTOS;
using WB3C.MigrationToolApp.LanguageLocalizations;

namespace WB3C.MigrationToolApp.Services.Api
{
    public class PaymentApi
    {
        private readonly IStringLocalizer<Resource> _localizer;
        private readonly HttpRequestService _httpRequestService;
        private readonly ToastService _toastService;

        public PaymentApi(HttpRequestService httpService, ToastService toastService, IStringLocalizer<Resource> localizer)
        {
            _httpRequestService = httpService;
            _toastService = toastService;
            _localizer = localizer;
        }

        public async Task<string?> GetCheckoutUrl(RequestPaymentDTO body)
        {
            try
            {
                var response = await _httpRequestService.PostRequest<string?, RequestPaymentDTO>("OracleActions/getcheckouturl", body, HttpMethod.Post);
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

        public async Task<HandlePaymentResponseDTO?> HandlePayment(HandlePaymentDTO body)
        {
            try
            {
                var response = await _httpRequestService.PostRequest<HandlePaymentResponseDTO?, HandlePaymentDTO>("OracleActions/handlepayment", body, HttpMethod.Post);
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
