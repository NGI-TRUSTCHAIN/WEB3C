using WB3C.MigrationToolApp.Models.Interfaces;
using WB3C.MigrationToolApp.Services;
using WB3C.MigrationToolApp.Services.Api;

namespace WB3C.MigrationToolApp
{
    public static class ServiceCollectionExtension
    {
        #region STORAGE
        public static IServiceCollection AddLocalStorageService(this IServiceCollection services)
            => services.AddSingleton<IStorageService, LocalStorageService>();
        public static IServiceCollection AddUserWizardStateService(this IServiceCollection services)
            => services.AddScoped<UserWizardStateService>();
        public static IServiceCollection AddDuplicatioRequestService(this IServiceCollection services)
            => services.AddScoped<DuplicationRequestStateService>();
        #endregion

        #region SERVICES
        public static IServiceCollection AddHttpRequestServiceManagement(this IServiceCollection services)
            => services.AddScoped<HttpRequestService>();
        public static IServiceCollection AddToastNotification(this IServiceCollection services)
                => services.AddScoped<ToastService>();
        #endregion

        #region API
        public static IServiceCollection AddBaseApiService(this IServiceCollection services)
            => services.AddScoped<WB3CApi>();
        public static IServiceCollection AddPaymentService(this IServiceCollection services)
            => services.AddScoped<PaymentApi>();
        #endregion
    }
}
