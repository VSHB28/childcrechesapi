using ChildApp_BRD.Models;

namespace ChildApp_BRD.Interfaces
{
    public interface IExceptionLogService
    {
        Task LogExceptionAsync(Exception exception, string source, int? userId = null);
    }
}
