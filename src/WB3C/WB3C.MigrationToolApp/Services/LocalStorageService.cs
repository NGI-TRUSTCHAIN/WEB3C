using Microsoft.JSInterop;
using WB3C.MigrationToolApp.Models;
using WB3C.MigrationToolApp.Models.Interfaces;

namespace WB3C.MigrationToolApp.Services
{
    public class LocalStorageService : IStorageService
    {
        private IJSObjectReference? module = null;
        private readonly IJSRuntime jsRuntime;

        public LocalStorageService(IJSRuntime jsRuntime)
        {
            this.jsRuntime = jsRuntime;
        }

        public async Task Init()
        {
            if (module is null)
                module = await jsRuntime.InvokeAsync<IJSObjectReference>("import", "./scripts/localStorage.js");
        }

        public async Task Save(ValueToStore keyValue)
        {
            if (module is null)
                await Init();

            if (module is not null)
                await module.InvokeVoidAsync("BlazorSetLocalStorage", keyValue.Key, keyValue.Value);
        }

        public async Task<string> Read(string keyName)
        {
            if (module is null)
                await Init();

            if (module is not null)
                return await module.InvokeAsync<string>("BlazorGetLocalStorage", keyName);
            else
                return string.Empty;
        }

        public async Task<string> DeleteKey(string keyName)
        {
            if (module is null)
                await Init();

            if (module is not null)
                return await module.InvokeAsync<string>("BlazorDeleteLocalStorageKey", keyName);
            else
                return string.Empty;
        }

        public async Task Clear()
        {
            if (module is null)
                await Init();

            if (module is not null)
                await module.InvokeVoidAsync("BlazorClearLocalStorage");
        }
    }
}
