using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PruebaTecnicaBancoLafise.Catalogs;
using PruebaTecnicaBancoLafise.Exceptions;
using PruebaTecnicaBancoLafise.Helpers;

namespace PruebaTecnicaBancoLafise.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (responseCode, description) = MapException(exception);

        if (responseCode == ResponseCode.Api500)
        {   
            _logger.LogError(exception, "Unhandled exception"); 
        }
        else
        {
            _logger.LogWarning(exception, "Handled business exception: {Code}", responseCode.Code);
        }

        var payload = ResponseFactory.Error(responseCode, description);
        httpContext.Response.StatusCode = (int)responseCode.HttpStatus; 
        httpContext.Response.ContentType = "application/json";

        await httpContext.Response.WriteAsync(  
        JsonSerializer.Serialize(payload, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase   
        }),
        cancellationToken);

        return true;

    }

    private static (ResponseCode Code, string? Description) MapException(Exception exception)
    {
        return exception switch
        {
            CustomException customException =>
                (customException.ResponseCode, customException.Message == customException.ResponseCode.Message
                    ? customException.ResponseCode.Description
                    : customException.Message),
            BadHttpRequestException badRequest =>
                (ResponseCode.Api400, badRequest.Message),
            _ => (ResponseCode.Api500, ResponseCode.Api500.Description)
        };
    }
}

public class ValidationExceptionFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.ModelState.IsValid)
        {
            return;
        }

        var errors = context.ModelState
            .Where(x => x.Value is { Errors.Count: > 0 })
            .SelectMany(x => x.Value!.Errors.Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? $"El campo '{x.Key}' no es válido." : e.ErrorMessage))
            .Distinct()
            .ToList();

        var description = string.Join(" ", errors);
        var payload = ResponseFactory.Error(ResponseCode.Api400, description);

        context.Result = new ObjectResult(payload)
        {
            StatusCode = (int)ResponseCode.Api400.HttpStatus
        };

    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}
