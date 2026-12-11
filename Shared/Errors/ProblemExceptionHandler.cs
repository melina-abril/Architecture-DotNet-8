using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace App.Shared.Errors;

/** Convierte las AppException en ProblemDetail { title, status, detail, code, errors }. */
public sealed class ProblemExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not AppException error) return false;

        var problem = new ProblemDetails { Title = error.Code, Status = error.Status, Detail = error.Message };
        problem.Extensions["code"] = error.Code;
        if (error.Field is not null) problem.Extensions["errors"] = new Dictionary<string, string[]> { [error.Field] = [error.Message] };

        context.Response.StatusCode = error.Status;
        await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken);
        return true;
    }
}

public static class ValidationProblems
{
    public static IActionResult Create(ActionContext context)
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => JsonNamingPolicy.CamelCase.ConvertName(entry.Key),
                entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray());
        var problem = new ProblemDetails { Title = "VALIDATION_ERROR", Status = 400, Detail = "Revisa los datos ingresados." };
        problem.Extensions["code"] = "VALIDATION_ERROR";
        problem.Extensions["errors"] = errors;
        return new BadRequestObjectResult(problem);
    }
}
