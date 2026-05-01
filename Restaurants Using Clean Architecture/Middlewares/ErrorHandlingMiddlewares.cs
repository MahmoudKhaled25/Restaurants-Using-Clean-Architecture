namespace Restaurants_Using_Clean_Architecture.Middlewares;

public class ErrorHandlingMiddlewares(ILogger<ErrorHandlingMiddlewares> logger) : IMiddleware
{
    private readonly ILogger<ErrorHandlingMiddlewares> _logger = logger;

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next.Invoke(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            context.Response.StatusCode = 500;
            await context.Response.WriteAsync("Something went wrong");
        }
        
    }
}
