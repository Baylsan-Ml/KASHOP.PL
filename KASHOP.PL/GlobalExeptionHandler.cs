using KASHOP.DAL.DTO;
using Microsoft.AspNetCore.Diagnostics;

namespace KASHOP.PL
{
    public class GlobalExeptionHandler : IExceptionHandler
    {
        private ILogger<GlobalExeptionHandler> _logger;

        public GlobalExeptionHandler(ILogger<GlobalExeptionHandler> logger)
        {
            _logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, 
            CancellationToken cancellationToken)
        {
            var result = new Result<object>
            {
                Success = false,
                Message = exception.InnerException.Message,
            };

            _logger.LogError(exception, "An unhandled exception occurred on {Method}  {Path}",
                httpContext.Request.Method, httpContext.Request.Path);

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await httpContext.Response.WriteAsJsonAsync(result, cancellationToken);

            return true;
        }
    }
}
