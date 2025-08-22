using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Models;
using ChildApp_BRD.Data;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Services
{
    public class ExceptionLogService : IExceptionLogService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ExceptionLogService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogExceptionAsync(Exception exception, string source, int? userId = null)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            
            var log = new ExceptionLog
            {
                ExceptionType = exception.GetType().Name,
                ExceptionMessage = exception.Message,
                StackTrace = exception.StackTrace ?? string.Empty,
                RequestUrl = httpContext?.Request.Path.ToString() ?? source,
                HttpMethod = httpContext?.Request.Method,
                UserAgent = httpContext?.Request.Headers.UserAgent.ToString(),
                IpAddress = httpContext?.Connection.RemoteIpAddress?.ToString(),
                UserId = userId, 
                CreatedAt = DateTime.UtcNow
            };
            
            try
            {
                _context.ExceptionLogs.Add(log);
                await _context.SaveChangesAsync();
            }
            catch
            {
                // Silently fail if we can't log the exception to avoid infinite loops
                // In a production environment, you might want to log to a different destination
            }
        }
    }
}
