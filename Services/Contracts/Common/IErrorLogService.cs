using System;
using System.Threading.Tasks;

namespace WebAPI.Services.Contracts.Common
{
    public interface IErrorLogService
    {
        Task LogErrorAsync(int ModuleId,int MenuId, string action, string errorMessage, string stackTrace, long username);
    }
}
