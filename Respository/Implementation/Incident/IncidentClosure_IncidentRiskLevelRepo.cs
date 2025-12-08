using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using System.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentClosure_IncidentRiskLevelRepo : IIncidentClosure_IncidentRiskLevelRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public IncidentClosure_IncidentRiskLevelRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<IncidentRiskLevelClosure>> GetIncidentRiskLevelClosureList(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentClosure_IncidentRiskLevel.AsQueryable();

                var resultQuery = from F in query
                                  join CA in _context.CategoryAffected on F.CategoryAffectedId equals CA.CategoryAffectedId
                                  join CL in _context.ConsequenceLevel on F.ConsequenceLevelId equals CL.ConsequenceLevelId
                                  join C in _context.Consequence on F.ConsequenceId equals C.ConsequenceId
                                  where F.IsDelete == false && F.IncidentClosureId == IncidentClosureId
                                  select new IncidentRiskLevelClosure
                                  {
                                      IncidentRiskLevelId = F.IncidentRiskLevelId,
                                      CategoryAffectedId = F.CategoryAffectedId,
                                      CategoryAffected = CA.CategoryAffected,
                                      ConsequenceLevelId = F.ConsequenceLevelId,
                                      ConsequenceLevel = CL.ConsequenceLevel,
                                      ConsequenceId = F.ConsequenceId,
                                      Consequence = C.Consequence,
                                  };

                return await resultQuery.ToListAsync();
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentRiskLevelClosureList - Repository", ex.Message, ex.StackTrace, LoginUserId);
                return null;
            }
        }
    }
}
