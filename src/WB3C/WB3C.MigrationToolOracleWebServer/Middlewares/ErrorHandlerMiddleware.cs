using Microsoft.AspNetCore.Mvc.Controllers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WB3C.Common.ApiCalls;

namespace WB3C.MigrationToolOracleWebServer.Middlewares;

public class ErrorHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlerMiddleware> _logger;

    public ErrorHandlerMiddleware(RequestDelegate next, ILogger<ErrorHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var originalBodyStream = context.Response.Body;
        string? controllerAction = null;

        try
        {
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            responseBody.Seek(0, SeekOrigin.Begin);
            var responseText = await new StreamReader(responseBody).ReadToEndAsync();

            context.Response.Body = originalBodyStream;

            object? responseData = null;
            try
            {
                responseData = JsonConvert.DeserializeObject<JToken>(responseText);
            }
            catch (JsonException)
            {
                _logger.LogWarning("Failed to deserialize response: {ResponseText}", responseText);
                responseData = responseText;
            }

            var endpoint = context.GetEndpoint();
            var routePattern = endpoint?.Metadata.GetMetadata<ControllerActionDescriptor>();
            if (routePattern != null)
            {
                controllerAction = routePattern.ActionName;
            }

            if (context.Response.StatusCode is >= 200 and < 300)
            {
                var apiResponse = new ApiResponse<object>
                {
                    StatusCode = context.Response.StatusCode,
                    Data = responseData,
                    ErrorMessage = null
                };

                _logger.LogInformation("Controller: {ControllerAction}, Response: {@ApiResponse}", controllerAction, apiResponse);

                if (context.Response.StatusCode != 204)
                {
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(JsonConvert.SerializeObject(apiResponse)); 
                }
            }
            else
            {
                await HandleExceptionAsync(context, responseText);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"An unhandled exception has occurred: {ex.Message}");
            await HandleExceptionAsync(context, ex.Message);
        }
        finally
        {
            context.Response.Body = originalBodyStream;
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, string errorMessage)
    {
        var response = context.Response;
        response.ContentType = "application/json";

        var apiResponse = new ApiResponse<string>
        {
            StatusCode = response.StatusCode,
            ErrorMessage = errorMessage,
            Data = null
        };

        return response.WriteAsync(JsonConvert.SerializeObject(apiResponse));
    }
}