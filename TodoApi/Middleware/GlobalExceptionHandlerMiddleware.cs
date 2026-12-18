using TodoApi.Utilities;

namespace TodoApi.Middleware
{
    public class GlobalExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

        public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);         
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var (errorDetails, statusCode) = ExceptionMapper.MapException(exception, context.Request.Path);

            if (statusCode >= 500)
                _logger.LogError(exception, "{Method} {Path} failed: {Reason}", context.Request.Method, context.Request.Path, errorDetails.ErrorReason);
            else
                _logger.LogWarning("{Method} {Path} -> {Status} {Reason}: {Message}", context.Request.Method, context.Request.Path, statusCode, errorDetails.ErrorReason, exception.Message);

            
            if (context.Response.HasStarted)
            {
                return;
            }

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(errorDetails);   
        }
    }
}