namespace UserApp;

// checks that an api key header exists
public class AuthMiddleware(RequestDelegate next, ILogger<AuthMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        // log every request
        logger.LogInformation("{Method} {Path}", context.Request.Method, context.Request.Path);

        if (!context.Request.Headers.ContainsKey("token"))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Missing token header.");
            return;
        }

        await next(context);
    }
}
