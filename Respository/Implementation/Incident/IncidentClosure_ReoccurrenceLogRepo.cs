using WebAPI.Respository.Contracts.Incident;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Services.Contracts.Common;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentClosure_ReoccurrenceLogRepo : IIncidentClosure_ReoccurrenceLogRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public IncidentClosure_ReoccurrenceLogRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<IncidentClosure_ReoccurrenceLog>> GetReoccurrenceLog(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentClosure_ReoccurrenceLog.AsQueryable();

                var resultQuery = from F in query
                                  where F.IncidentClosureId == IncidentClosureId && F.IsDelete == false
                                  join I in _context.IncidentDetail on F.IncidentDetailId equals I.IncidentDetailId

                                  select new IncidentClosure_ReoccurrenceLog
                                  {
                                      ReoccurrenceLogId = F.ReoccurrenceLogId,
                                      IncidentNo = F.IncidentNo,
                                      IncidentDetailId = F.IncidentDetailId,
                                      IncidentDetail = F.IncidentDetail,
                                      IncidentDate = F.IncidentDate,
                                      LocationDetails = F.LocationDetails,
                                      IncidentReason = F.IncidentReason,
                                      Recommendation = F.Recommendation
                                  };

                return await resultQuery.ToListAsync();
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetReoccurrenceLog - Repository", ex.Message, ex.StackTrace, LoginUserId);
                return null;
            }
        }
    }
}
