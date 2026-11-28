using Microsoft.AspNetCore.Diagnostics;

namespace Lokallagsportalen.Exceptions;

// Turns our own exceptions into ProblemDetails responses. Anything else returns
// false and falls through to the default 500 response (no exception details leaked).
public class AppExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        int? status = exception switch
        {
            NotFoundException => StatusCodes.Status404NotFound,
            ValidationException => StatusCodes.Status400BadRequest,
            ConflictException => StatusCodes.Status409Conflict,
            _ => null,
        };
        if (status is null) return false;

        context.Response.StatusCode = status.Value;
        // Title and type are filled in from the status code by the ProblemDetails service.
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = { Status = status, Detail = exception.Message },
        });
    }
}
