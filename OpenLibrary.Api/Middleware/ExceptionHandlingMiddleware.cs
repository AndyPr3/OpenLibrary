using Microsoft.AspNetCore.Mvc;
using OpenLibrary.Domain.Exceptions;

namespace OpenLibrary.Api.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next) => _next = next;

        public async Task Invoke(HttpContext ctx)
        {
            try
            {
                await _next(ctx);
            }
            catch (Exception ex)
            {
                var (status, title) = ex switch
                {
                    NotFoundException => (StatusCodes.Status404NotFound, "Not Found"),
                    DomainException => (StatusCodes.Status400BadRequest, "Bad Request"),
                    UnauthorizedDomainException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
                    _ => (StatusCodes.Status500InternalServerError, "Unexpected error")
                };

                var problem = new ProblemDetails
                {
                    Status = status,
                    Title = title,
                    Detail = ex.Message
                };

                problem.Extensions["traceId"] = ctx.TraceIdentifier;

                ctx.Response.StatusCode = status;
                await ctx.Response.WriteAsJsonAsync(problem);
            }
        }
    }
}
