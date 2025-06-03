using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using WB3C.MigrationToolApp.LanguageLocalizations;
using WB3C.MigrationToolApp.Models;
using WB3C.MigrationToolApp.Models.Enums;
using WB3C.MigrationToolApp.Models.Interfaces;
using WB3C.MigrationToolApp.Services.Api;
using WB3C.MigrationToolApp.Utils;

namespace WB3C.MigrationToolApp.Services
{
    public class DuplicationRequestStateService
    {
        private readonly IStorageService _localStorage;
        private readonly ToastService _toastService;
        private readonly IStringLocalizer<Resource> _localizer;
        private readonly WB3CApi _wb3cApi;

        public string? DuplicationRequestId { get; private set; } = null;

        public event Action? OnStateChanged;

        public DuplicationRequestStateService(IStorageService localStorage, ToastService toastService, IStringLocalizer<Resource> localizer, WB3CApi wb3cApi)
        {
            _localStorage = localStorage;
            _toastService = toastService;
            _localizer = localizer;
            _wb3cApi = wb3cApi;
        }

        public async Task SetState(Guid? requestId)
        {
            try
            {
                if (requestId.HasValue)
                {
                    string? encryptedRequestId = await _wb3cApi.GetEncryptedString(requestId.Value.ToString());

                    if (!string.IsNullOrEmpty(encryptedRequestId))
                    {
                        DuplicationRequestId = encryptedRequestId;

                        await _localStorage.Save(new ValueToStore
                        {
                            Key = EnumUtils.GetEnumMemberValue(typeof(StorageKeysEnum), StorageKeysEnum.DUPLICATIONREQUESTID),
                            Value = JsonConvert.SerializeObject(encryptedRequestId)
                        });

                        NotifyStateHasChanged();
                    }
                    else
                        _toastService.ShowToast(_localizer["StorageSetError"], ToastLevelEnum.ERROR);
                }
                else
                    _toastService.ShowToast(_localizer["StorageSetError"], ToastLevelEnum.ERROR);
            }
            catch (Exception ex)
            {
                _toastService.ShowToast(ex.Message ?? _localizer["StorageSetError"], ToastLevelEnum.ERROR);
            }
        }

        public async Task ReadState()
        {
            try
            {
                var data = await _localStorage.Read(EnumUtils.GetEnumMemberValue(typeof(StorageKeysEnum), StorageKeysEnum.DUPLICATIONREQUESTID)!);

                if (!string.IsNullOrEmpty(data))
                    DuplicationRequestId = JsonConvert.DeserializeObject<string?>(data);

                NotifyStateHasChanged();
            }
            catch (Exception ex)
            {
                _toastService.ShowToast(ex.Message ?? _localizer["StorageLoadError"], ToastLevelEnum.ERROR);
            }
        }

        public async Task<string?> LoadState()
        {
            try
            {
                await ReadState();

                if (String.IsNullOrEmpty(DuplicationRequestId)) return null;

                var encryptedData = await _wb3cApi.GetDecryptedString(DuplicationRequestId!);
                if (String.IsNullOrEmpty(encryptedData))
                    return null;

                return encryptedData;
            }
            catch (Exception ex)
            {
                _toastService.ShowToast(ex.Message ?? _localizer["StorageLoadError"], ToastLevelEnum.ERROR);
                return null;
            }
        }

        public async Task ClearState()
        {
            try
            {
                DuplicationRequestId = null;
                await _localStorage.DeleteKey(EnumUtils.GetEnumMemberValue(typeof(StorageKeysEnum), StorageKeysEnum.DUPLICATIONREQUESTID));

                NotifyStateHasChanged();
            }
            catch (Exception ex)
            {
                _toastService.ShowToast(ex.Message ?? _localizer["StorageDeleteError"], ToastLevelEnum.ERROR);
            }
        }

        private void NotifyStateHasChanged() => OnStateChanged?.Invoke();
    }
}
