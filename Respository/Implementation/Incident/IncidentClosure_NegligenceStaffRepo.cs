using System.Linq;
using System.Data;
using WebAPI.Respository.Contracts.Incident;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Services.Contracts.Common;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentClosure_NegligenceStaffRepo : IIncidentClosure_NegligenceStaffRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public IncidentClosure_NegligenceStaffRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<NegligenceStaff>> GetNegligenceStaffList(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentClosure_NegligenceStaff.AsQueryable();

                var resultQuery = from F in query
                                  join S in _context.UserMaster on F.UserId equals S.UserId
                                  join D in _context.DepartmentMaster on S.DepartmentId equals D.DepartmentId
                                  join G in _context.DesignationMaster on S.DesignationId equals G.DesignationId
                                  join N in _context.StaffNegligence on F.StaffNegligenceId equals N.StaffNegligenceId
                                  where F.IsDelete == false && F.IncidentClosureId == IncidentClosureId

                                  select new NegligenceStaff
                                  {
                                      ClosureNegligenceStaffId = F.ClosureNegligenceStaffId,
                                      StaffNegligenceId = F.StaffNegligenceId,
                                      UserId = F.UserId,
                                      Department = D.DepartmentName,
                                      Designation = G.DesignationName,
                                      NegligenceLevel = N.StaffNegligenceLevel,
                                      UserName = S.UserName,
                                  };

                return await resultQuery.ToListAsync();
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetNegligenceStaffList - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
    }
}
