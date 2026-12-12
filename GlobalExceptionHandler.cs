using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TeledocClients.Api.Domain;

namespace TeledocClients.Api.Web.Errors;

/// <summary>
/// Переводит исключения в HTTP-коды и ответы ProblemDetails (RFC 7807).
/// Ошибки валидации DTO (400) формирует [ApiController] автоматически.
/// </summary>
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    // Коды нарушения уникальности в SQL Server
    private const int SqlUniqueViolation = 2601;
    private const int SqlUniqueConstraint = 2627;

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, title) = exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Ресурс не найден"),
            ConflictException => (StatusCodes.Status409Conflict, "Конфликт данных"),
            DomainException => (StatusCodes.Status422UnprocessableEntity, "Нарушено бизнес-правило"),
            DbUpdateException { InnerException: SqlException { Number: SqlUniqueViolation or SqlUniqueConstraint } }
                => (StatusCodes.Status409Conflict, "Конфликт данных"),
            _ => (StatusCodes.Status500InternalServerError, "Внутренняя ошибка сервера")
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Необработанная ошибка");

        string? detail = exception switch
        {
            DbUpdateException => "Запись с такими данными уже существует.",
            _ when status == StatusCodes.Status500InternalServerError => null, // внутренности не отдаём клиенту
            _ => exception.Message
        };

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(problem, ct);
        return true;
    }
}
