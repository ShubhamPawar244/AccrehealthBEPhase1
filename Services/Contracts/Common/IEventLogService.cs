using System;
using System.Threading.Tasks;

namespace WebAPI.Services.Contracts.Common
{
    public interface IEventLogService
    {
        Task<long> LogEventAsync(long FacilityId,string ReferenceNo,int ModuleId, int MenuId, string eventName, string eventDetails, long performedBy);
        long LogEvent(long FacilityId, string ReferenceNo,int ModuleId, int MenuId, string eventName, string eventDetails, long performedBy);
    }
}
