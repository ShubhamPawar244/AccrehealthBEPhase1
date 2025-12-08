using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentApproval_ReoccurrenceLogRepo : IIncidentApproval_ReoccurrenceLogRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public IncidentApproval_ReoccurrenceLogRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<IncidentApproval_ReoccurrenceLog>> GetReoccurenceList(long IncidentApprovalId)
        {
            try
            {
                var query = _context.IncidentApproval_ReoccurrenceLog.AsQueryable();

                var resultQuery = from F in query where F.IncidentApprovalId == IncidentApprovalId && F.IsDelete == false
                                  join I in _context.IncidentDetail on F.IncidentDetailId equals I.IncidentDetailId

                                  select new IncidentApproval_ReoccurrenceLog
                                  {
                                      ReoccurrenceLogId = F.ReoccurrenceLogId,
                                      IncidentApprovalId = F.IncidentApprovalId,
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
                return null;
            }
        }
    }
}
