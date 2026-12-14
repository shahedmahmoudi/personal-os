using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PersonalOS.Planner.Domain.Exceptions;

namespace PersonalOS.Planner.Presentation.Exceptions;

internal sealed class PlannerExceptionHandler(
    IProblemDetailsService problemDetailsService)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        if (exception is not PlannerTaskStateException stateException)
        {
            return false;
        }

        httpContext.Response.StatusCode =
            StatusCodes.Status409Conflict;

        return await problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Invalid task state",
                    Detail = stateException.Message,
                    Instance = httpContext.Request.Path
                }
            });
    }
}