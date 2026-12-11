using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Plejd.Domain;

namespace Plejd.Api.ErrorHandling;

/// <summary>Översätter kända undantag till ProblemDetails. Domänregelbrott → 409 Conflict.</summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problem;
    private readonly IHostEnvironment _env;
    private readonly ILogger<GlobalExceptionHandler> _log;

    public GlobalExceptionHandler(IProblemDetailsService problem, IHostEnvironment env, ILogger<GlobalExceptionHandler> log)
    {
        _problem = problem;
        _env = env;
        _log = log;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        var (status, title) = ex switch
        {
            ValideringException => (StatusCodes.Status400BadRequest, ex.Message),
            ResursSaknasException => (StatusCodes.Status404NotFound, ex.Message),
            DomainException => (StatusCodes.Status409Conflict, ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "Ett oväntat fel inträffade.")
        };

        if (status == StatusCodes.Status500InternalServerError)
            _log.LogError(ex, "Ohanterat fel");

        ctx.Response.StatusCode = status;
        var problem = new ProblemDetails { Status = status, Title = title };

        // Visa aldrig stacktrace i produktion – bara i utveckling/test.
        if (!_env.IsProduction() && status == StatusCodes.Status500InternalServerError)
            problem.Detail = ex.ToString();

        return await _problem.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = ctx,
            ProblemDetails = problem
        });
    }
}
