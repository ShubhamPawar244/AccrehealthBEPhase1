using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Data;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentRCA_ActionsRepo : IIncidentRCA_ActionsRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public IncidentRCA_ActionsRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<RCAActions>> GetRCAActionsList(long RCAId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentRCA_Actions.AsQueryable();

                var resultQuery = from F in query
                                  join R in _context.UserMaster on F.UserId equals R.UserId
                                  join RD in _context.DepartmentMaster on R.DepartmentId equals RD.DepartmentId
                                  join RDG in _context.DesignationMaster on R.DesignationId equals RDG.DesignationId
                                  where F.IsDelete == false && F.RCAId == RCAId
                                  orderby F.RowNo
                                  select new RCAActions
                                  {
                                      RowNo = F.RowNo,
                                      RootCauseFinding = F.RootCauseFinding,
                                      RootCauseReference = F.RootCauseReference,
                                      AssignedTask = F.AssignedTask,
                                      UserId = F.UserId,
                                      UserName = R.UserName,
                                      Department = RD.DepartmentName,
                                      Designation = RDG.DesignationName,
                                      TargetDate = F.TargetDate,
                                      RootCause = F.RootCause,
                                      ExistingControl = F.ExistingControl,
                                      EffectivenessMeasure = F.EffectivenessMeasure,
                                  };

                return await resultQuery.ToListAsync();
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetRCAActionsList - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
    }
}
