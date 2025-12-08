using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Services.Contracts.Common;
using WebAPI.Respository.Contracts.Incident;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Data;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentClosure_ContributingFactorRepo : IIncidentClosure_ContributingFactorRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public IncidentClosure_ContributingFactorRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<ContributingFactor>> GetContributingFactorList(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentClosure_ContributingFactor.AsQueryable();

                var resultQuery = from F in query
                                  join M in _context.ContributingFactor on F.MainFactorId equals M.MainFactorId
                                  join S in _context.ContributingSubFactor on F.SubFactorId equals S.SubFactorId
                                  where F.IsDelete == false && F.IncidentClosureId == IncidentClosureId
                                  select new ContributingFactor
                                  {
                                      ContributingFactorId = F.ContributingFactorId,
                                      MainFactorId = F.MainFactorId,
                                      SubFactorId = F.SubFactorId,
                                      MainFactor = M.ContributingFactor,
                                      MainFactorCode = M.ContributingFactorCode,
                                      SubFactor = S.ContributingSubFactor,
                                      SubFactorCode = S.ContributingSubFactorCode,
                                  };

                return await resultQuery.ToListAsync();
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetContributingFactorList - Repository", ex.Message, ex.StackTrace, LoginUserId);
                return null;
            }
        }
    }
}
