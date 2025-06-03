using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Globalization;
using WB3C.MigrationToolApp;
using WB3C.MigrationToolApp.Utils;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services
    .AddHttpClient("WB3C.MigrationToolOracleWebServer.ServerAPI", client =>
    {
        client.Timeout = TimeSpan.FromSeconds(30);
        client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("APIBaseUrl")!);
    });

builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("WB3C.MigrationToolOracleWebServer.ServerAPI"));

builder.Services.AddLocalization();
var defaultUserCulture = new CultureInfo("en-US");

var supportedCultures = new List<CultureInfo> { defaultUserCulture };
var localizationOptions = new LocalizationOptionsWB { SupportedCultures = supportedCultures };
builder.Services.AddSingleton(localizationOptions);

CultureInfo.DefaultThreadCurrentCulture = defaultUserCulture;
CultureInfo.DefaultThreadCurrentUICulture = defaultUserCulture;

builder.Services.AddLocalStorageService();
builder.Services.AddDuplicatioRequestService();
builder.Services.AddUserWizardStateService();
builder.Services.AddHttpRequestServiceManagement();
builder.Services.AddToastNotification();
builder.Services.AddOptions();
builder.Services.AddBaseApiService();
builder.Services.AddPaymentService();   

var host = builder.Build();
await host.RunAsync();
