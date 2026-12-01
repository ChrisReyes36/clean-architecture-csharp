using Application.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace API.Middleware
{
    public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                var (status, problem) = ex switch
                {
                    ValidationException vex => (StatusCodes.Status400BadRequest,
                        (ProblemDetails)new ValidationProblemDetails(vex.Errors) { Status = 400, Title = vex.Message }),
                    NotFoundException nex => (StatusCodes.Status404NotFound,
                        new ProblemDetails { Status = 404, Title = nex.Message }),
                    _ => (StatusCodes.Status500InternalServerError,
                        new ProblemDetails { Status = 500, Title = "An unexpected error occurred" })
                };

                if (status == StatusCodes.Status500InternalServerError)
                    logger.LogError(ex, "Unhandled exception");

                context.Response.StatusCode = status;
                await context.Response.WriteAsJsonAsync(problem, problem.GetType(), options: null, contentType: "application/problem+json");
            }
        }
    }
}
