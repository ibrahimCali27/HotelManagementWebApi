using FluentValidation;
using HotelManagement.Application.Contracts;
using HotelManagement.Domain.Shared;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private static readonly HashSet<string> NotFoundErrorCodes = new(StringComparer.OrdinalIgnoreCase)
    {
        HotelDomainErrorCodes.HotelNotFound,
        HotelDomainErrorCodes.UserNotFound,
        HotelDomainErrorCodes.RoomNotFound,
        HotelDomainErrorCodes.ReservationNotExist
    };

    private static readonly HashSet<string> ConflictErrorCodes = new(StringComparer.OrdinalIgnoreCase)
    {
       HotelDomainErrorCodes.ReservationDatesCollide,
       HotelDomainErrorCodes.ReservationCantCreate
    };

    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IErrorMessageProvider _messageProvider;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IErrorMessageProvider messageProvider)
    {
        _logger = logger;
        _messageProvider = messageProvider;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ProblemDetails problemDetails;

        switch (exception)
        {
            case BusinessException businessEx:
                {
                    var code = string.IsNullOrWhiteSpace(businessEx.Code)
                        ? "Library.Error:00000"
                        : businessEx.Code;

                    var statusCode = NotFoundErrorCodes.Contains(code)
                        ? StatusCodes.Status404NotFound
                        : ConflictErrorCodes.Contains(code)
                            ? StatusCodes.Status409Conflict
                            : StatusCodes.Status400BadRequest;

                    _logger.LogWarning(businessEx, "BusinessException yakalandı. Kod: {Code}", code);

                    problemDetails = CreateProblemDetails(
                        httpContext,
                        statusCode,
                        title: GetTitleForStatus(statusCode),
                        detail: _messageProvider.GetMessage(code, businessEx.Message),
                        errorCode: code);
                    break;
                }

            case ValidationException validationEx:
                {
                    const int statusCode = StatusCodes.Status400BadRequest;
                    const string code = "ValidationError";

                    var errors = validationEx.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage).Distinct().ToArray()
                        );

                    _logger.LogWarning(validationEx, "ValidationException yakalandı.");

                    problemDetails = CreateProblemDetails(
                        httpContext,
                        statusCode,
                        title: "Validation Error",
                        detail: _messageProvider.GetMessage(code, "Girilen veriler geçersiz."),
                        errorCode: code);
                    problemDetails.Extensions["errors"] = errors;
                    break;
                }

            case UnauthorizedAccessException unauthorizedEx:
                {
                    const int statusCode = StatusCodes.Status403Forbidden;
                    const string code = "Forbidden";

                    _logger.LogWarning(unauthorizedEx, "Yetkisiz işlem denemesi (403) yakalandı.");

                    problemDetails = CreateProblemDetails(
                        httpContext,
                        statusCode,
                        title: "Forbidden",
                        detail: _messageProvider.GetMessage(code, "Bu kayıt üzerinde işlem yapma yetkiniz yok."),
                        errorCode: code);
                    break;
                }

            default:
                {
                    const int statusCode = StatusCodes.Status500InternalServerError;
                    const string code = "InternalServerError";

                    _logger.LogError(exception, "Beklenmeyen hata oluştu. TraceId: {TraceId}", httpContext.TraceIdentifier);

                    problemDetails = CreateProblemDetails(
                        httpContext,
                        statusCode,
                        title: "Internal Server Error",
                        detail: _messageProvider.GetMessage(code, "Beklenmeyen bir hata oluştu."),
                        errorCode: code);
                    break;
                }
        }

        httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
        httpContext.Response.ContentType = "application/problem+json";

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }

    private static ProblemDetails CreateProblemDetails(
        HttpContext context,
        int statusCode,
        string title,
        string detail,
        string errorCode)
    {
        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        problem.Extensions["code"] = errorCode;
        problem.Extensions["traceId"] = context.TraceIdentifier;
        return problem;
    }

    private static string GetTitleForStatus(int statusCode) => statusCode switch
    {
        StatusCodes.Status400BadRequest => "Bad Request",
        StatusCodes.Status403Forbidden => "Forbidden",
        StatusCodes.Status404NotFound => "Not Found",
        StatusCodes.Status409Conflict => "Conflict",
        _ => "Error"
    };
}
