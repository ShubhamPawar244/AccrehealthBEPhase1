using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using System.Linq;
using System.Data;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentClosure_ActionsRepo : IIncidentClosure_ActionsRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public IncidentClosure_ActionsRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<Actions>> GetActionsList(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentClosure_Actions.AsQueryable();

                var resultQuery = from F in query
                                  join S in _context.UserMaster on F.UserId equals S.UserId
                                  join D in _context.DepartmentMaster on S.DepartmentId equals D.DepartmentId
                                  join G in _context.DesignationMaster on S.DesignationId equals G.DesignationId
                                  where F.IsDelete == false && F.IncidentClosureId == IncidentClosureId
                                  select new Actions
                                  {
                                      ClosureActionId = F.ClosureActionId,
                                      RowNo = F.RowNo,
                                      TaskAssigned = F.TaskAssigned,
                                      TargetDate = F.TargetDate,
                                      UserId = F.UserId,
                                      UserName = S.UserName,
                                      Department = D.DepartmentName,
                                      Designation = G.DesignationName,
                                  };

                return await resultQuery.ToListAsync();
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetActionsList - Repository", ex.Message, ex.StackTrace, LoginUserId);
                return null;
            }
        }
    }
}
