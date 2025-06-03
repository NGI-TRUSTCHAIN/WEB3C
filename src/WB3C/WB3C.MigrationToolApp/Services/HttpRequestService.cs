using Newtonsoft.Json;
using System.Text;
using System.Net;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using WB3C.MigrationToolApp.LanguageLocalizations;
using WB3C.MigrationToolApp.Models.Enums;
using WB3C.Common.ApiCalls;

namespace WB3C.MigrationToolApp.Services
{
    public class HttpRequestService
    {
        private readonly HttpClient client;
        private readonly ToastService ToastService;
        private readonly NavigationManager NavigationManager;
        private readonly IStringLocalizer<Resource> Localizer;

        public HttpRequestService(
            HttpClient _httpClient,
            ToastService _toastService,
            NavigationManager _navigationManager,
            IStringLocalizer<Resource> _localizer
            )
        {
            client = _httpClient;
            ToastService = _toastService;
            NavigationManager = _navigationManager;
            Localizer = _localizer;
        }

        public async Task<ApiResponse<T>?> PostRequest<T, K>(string urlToRequest, K body, HttpMethod methodPostType, CancellationToken cancellationToken = default)
        {
            var jsonBody = JsonConvert.SerializeObject(body);
            var requestPost = new HttpRequestMessage()
            {
                Method = methodPostType,
                RequestUri = new Uri(client.BaseAddress + urlToRequest),
                Content = new StringContent(jsonBody, Encoding.UTF8, "application/json"),
            };

            var response = await SendRequest<T>(client, requestPost, cancellationToken);
            return response;
        }

        public async Task<ApiResponse<T>?> GetRequest<T>(string urlToRequest, CancellationToken cancellationToken = default)
        {
            var requestGet = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(client.BaseAddress + urlToRequest),
            };
            var response = await SendRequest<T>(client, requestGet, cancellationToken);
            return response;
        }

        public async Task<ApiResponse<T>?> DeleteRequest<T>(string urlToRequest, object? body, CancellationToken cancellationToken = default)
        {
            var jsonBody = body != null ? JsonConvert.SerializeObject(body) : null;
            var requestDelete = new HttpRequestMessage
            {
                Method = HttpMethod.Delete,
                RequestUri = new Uri(client.BaseAddress + urlToRequest)
            };
            if (jsonBody != null)
            {
                requestDelete.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            }
            var response = await SendRequest<T>(client, requestDelete, cancellationToken);
            return response;
        }

        public async Task<ApiResponse<T>?> SendRequest<T>(HttpClient client, HttpRequestMessage request, CancellationToken cancellationToken = default)
        {
            HttpResponseMessage responseMessage = new HttpResponseMessage();
            try
            {
                responseMessage = await client.SendAsync(request, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                return null;
            }

            switch (responseMessage.StatusCode)
            {
                case HttpStatusCode.OK:
                    var successResponse = await DeserializeResponse<T>(responseMessage);
                    return successResponse;
                case HttpStatusCode.BadRequest:
                    var badRequestResponse = await DeserializeResponse<T>(responseMessage);
                    string errorMessage = badRequestResponse as string;
                    if (!String.IsNullOrEmpty(errorMessage))
                        ToastService.ShowToast(Localizer[errorMessage], ToastLevelEnum.ERROR);
                    return null;
                case HttpStatusCode.Unauthorized:
                    NavigationManager.NavigateTo("/unauthorized");
                    return null;
                case HttpStatusCode.Forbidden:
                    NavigationManager.NavigateTo("/forbidden");
                    return null;
                case HttpStatusCode.NotFound:
                    NavigationManager.NavigateTo("/notFound");
                    return null;
                case HttpStatusCode.InternalServerError:
                    if (responseMessage.Content is not null)
                    {
                        ApiResponse<T> serverError = await DeserializeResponse<T>(responseMessage);
                        if (serverError != null)
                            NavigationManager.NavigateTo($"/internalError/{serverError.ErrorMessage}");
                    }
                    return null;
                default:
                    ToastService.ShowToast(Localizer["BaseErrorMessage"], ToastLevelEnum.ERROR);
                    return null;
            }
        }

        public async Task<ApiResponse<T>?> DeserializeResponse<T>(HttpResponseMessage responseMessage)
        {
            if (responseMessage.Content is not null)
            {
                var jsonAsString = await responseMessage.Content.ReadAsStringAsync();
                ApiResponse<T>? response = JsonConvert.DeserializeObject<ApiResponse<T>>(jsonAsString);
                return response;
            }
            return null;
        }
    }
}
