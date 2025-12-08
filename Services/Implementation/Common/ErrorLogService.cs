using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Services.Contracts.Common;
using System;
using System.Diagnostics;

namespace WebAPI.Services.Implementation.Common
{
   public class ErrorLogService : IErrorLogService
{
    private readonly AppDbContext _context;

    public ErrorLogService(AppDbContext context)
    {
        _context = context;
    }

    public async Task LogErrorAsync(int moduleId, int menuId, string action, string errorMessage, string stackTrace, long username)
        {
            try
            {
                var errorLog = new ErrorLog
                {
                    ModuleId = moduleId,
                    MenuId = menuId,
                    Action = action,
                    ErrorMessage = errorMessage,
                    StackTrace = stackTrace,
                    Username = username,
                    LoggedAt = DateTime.Now
                };

                _context.Set<ErrorLog>().Add(errorLog);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            { }
    }
}

}
