using Hangfire;
using Hangfire.SqlServer;
using Microsoft.EntityFrameworkCore;
using PaymentLibrary.Data;
using PaymentLibrary.Extension;
using Serilog;
using Utils;
using WB3C.BridgeChain;
using WB3C.BridgeChain.AlgorandChain;
using WB3C.Common.DTOS;
using WB3C.Common.Models;
using WB3C.DataAccess;
using WB3C.DataAccess.Context;
using WB3C.MigrationToolOracleWebServer.Helper;
using WB3C.MigrationToolOracleWebServer.Middlewares;
using WB3C.MigrationToolOracleWebServer.Services;
using CorrelationIdMiddleware = WB3C.MigrationToolOracleWebServer.Middlewares.CorrelationIdMiddleware;

var builder = WebApplication.CreateBuilder(args);

string dbConnectionString;
var secretHelper = new SecretsManagerHelper();

builder.Services.Configure<WB3CSettings>(builder.Configuration.GetSection(nameof(WB3CSettings)));

if (builder.Environment.IsDevelopment())
{
    dbConnectionString = builder.Configuration.GetConnectionString("WB3CDBConnectionString")!;
}
else
{
    string secretName = builder.Configuration.GetSection("AWSSecret").GetValue<string>("DbSecretName")!;
    var secretValue = await secretHelper.GetSecretValueAsync(secretName);

    dbConnectionString = builder.Configuration.GetConnectionString("WB3CDBConnectionString")!;

    dbConnectionString = dbConnectionString
        .Replace("$User$", secretValue.Username)
        .Replace("$Password$", secretValue.Password);
}

builder.Services.AddDbContextFactory<PaymentDbContext>(options =>
{
    options.UseSqlServer(dbConnectionString,
        optionsBuilder =>
        {
            optionsBuilder.MigrationsHistoryTable("Migrations");
        });
});

builder.Services.AddDbContextFactory<PaymentLogDbContext>(options =>
{
    options.UseSqlServer(dbConnectionString,
        optionsBuilder =>
        {
            optionsBuilder.MigrationsHistoryTable("Migrations");
        });
});

builder.Services.AddOptions<EmailConfiguration>().Configure<IConfiguration>((settings, conf) =>
{
    conf.GetSection("MailConfig").Bind(settings);
});
builder.Services.Configure<EmailConfiguration>(builder.Configuration.GetSection("EmailConfiguration"));
builder.Services.AddHttpClient<IEmailSenderStandardService, EmailSenderStandardService>();

var clientUrl = builder.Configuration["ClientUrl"];
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(clientUrl)
});


builder.Services.AddPaymentLibrary();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IWB3CService, WB3CService>();
builder.Services.AddScoped<IChainsService, ChainsService>();
builder.Services.AddScoped<IDuplicationRequestsService, DuplicationRequestsService>();
builder.Services.AddScoped<IChainKernel, WB3CAlgorandService>();
builder.Services.AddScoped<ICorrelationIdProvider, CorrelationIdProvider>();
builder.Services.AddScoped<IEmailSenderStandardService, EmailSenderStandardService>();
builder.Services.AddScoped<ISendEmailService, SendEmailService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddSingleton<IEncryptionService, EncryptionService>();
builder.Services.Configure<WB3CSettings>(builder.Configuration.GetSection("WB3CSettings"));


Stripe.StripeConfiguration.ApiKey = builder.Configuration["Stripe:apiKey"];

builder.Services.AddHangfire(config =>
    config.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSqlServerStorage(dbConnectionString, new SqlServerStorageOptions
        {
            CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
            SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
            QueuePollInterval = TimeSpan.FromSeconds(60),
            UseRecommendedIsolationLevel = true,
            DisableGlobalLocks = true
        }));
builder.Services.AddHangfireServer();

Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.File(
        path: "Logs/log-.txt",
        rollingInterval: RollingInterval.Day, 
        retainedFileCountLimit: 7,
        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"
    )
    .CreateLogger();
builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddDataAccessServices(dbConnectionString);

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.ConfigureHttpClientDefaults(http =>
{
    // Turn on resilience by default
    http.AddStandardResilienceHandler();

    // Turn on service discovery by default
    http.AddServiceDiscovery();
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>();
        policy.WithOrigins(allowedOrigins!)
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

builder.Services.Configure<HangfireCronOption>(
    builder.Configuration.GetSection("HangfireJobs"));

var app = builder.Build();

app.UseCors("CorsPolicy");

app.UseMiddleware<CorrelationIdMiddleware>();

var excludedPaths = new[] { "/hangfire" };

app.UseWhen(context => !excludedPaths.Any(path => context.Request.Path.StartsWithSegments(path)), appBuilder =>
{
    appBuilder.UseMiddleware<ErrorHandlerMiddleware>();
});
app.MapHangfireDashboard();

using (var scope = app.Services.CreateScope())
{
    var dbContextPayment = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
    dbContextPayment.Database.Migrate();
    var dbContextLogPayment = scope.ServiceProvider.GetRequiredService<PaymentLogDbContext>();
    dbContextLogPayment.Database.Migrate();
    var dbContextWB3CDB = scope.ServiceProvider.GetRequiredService<WB3CDbContext>();
    dbContextWB3CDB.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

#region JobSection

RecurringJob.AddOrUpdate<IJobService>(
    "SendEmail", 
    x => x.SendEmail(),
    builder.Configuration["HangfireCron:SendEmail"]
    );
RecurringJob.AddOrUpdate<IJobService>(
    "UpdateTransactionStatus",
    x => x.UpdateTransactionStatus(),
    builder.Configuration["HangfireCron:UpdateTransactionStatus"]
    );

#endregion

app.Run();

