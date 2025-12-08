using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Services.Contracts.Common;
using System;

namespace WebAPI.Services.Implementation.Common
{
    public class EventLogService: IEventLogService
    {
        private readonly AppDbContext _context;

        public EventLogService(AppDbContext context)
        {
            _context = context;
        }
        public long LogEvent(long FacilityId, string ReferenceNo,int moduleId, int menuId, string eventName, string eventDetails, long performedBy)
        {
            var eventLog = new EventLog
            {
                FacilityId = FacilityId,
                ReferenceNo = ReferenceNo,
                ModuleId = moduleId,
                MenuId = menuId,
                EventName = eventName,
                EventDetails = eventDetails,
                EventTimestamp = DateTime.Now,
                PerformedBy = performedBy
            };
            _context.Set<EventLog>().Add(eventLog);
            _context.SaveChanges();
            return eventLog.Id;
        }
        public async Task<long> LogEventAsync(long FacilityId, string ReferenceNo, int moduleId, int menuId, string eventName, string eventDetails, long performedBy)
        {
            var eventLog = new EventLog
            {
                FacilityId = FacilityId,
                ReferenceNo = ReferenceNo,
                ModuleId = moduleId,
                MenuId= menuId,
                EventName = eventName,
                EventDetails = eventDetails,
                EventTimestamp = DateTime.Now,
                PerformedBy = performedBy
            };
            _context.Set<EventLog>().Add(eventLog);
            await _context.SaveChangesAsync();
            return eventLog.Id;
        }

       
    }
}
