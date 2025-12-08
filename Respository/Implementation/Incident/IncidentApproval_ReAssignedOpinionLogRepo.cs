using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Contracts.Incident;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentApproval_ReAssignedOpinionLogRepo : IIncidentApproval_ReAssignedOpinionLogRepo
    {
        protected AppDbContext _context;
        public IncidentApproval_ReAssignedOpinionLogRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<IncidentApproval_ReAssignedOpinionLog>> GetReAssignedOpinionHistory(long IncidentApprovalId)
        {
            try
            {
                var query = _context.IncidentApproval_ReAssignedOpinionLog.AsQueryable();

                var resultQuery = from F in query
                                  where F.IncidentApprovalId == IncidentApprovalId && F.IsDelete == false
                                  join R in _context.UserMaster on F.OpinionUserId equals R.UserId
                                  join RD in _context.DepartmentMaster on R.DepartmentId equals RD.DepartmentId
                                  join RDG in _context.DesignationMaster on R.DesignationId equals RDG.DesignationId
                                  join A in _context.UserMaster on F.ReAssignedOpinionUserId equals A.UserId
                                  join AD in _context.DepartmentMaster on A.DepartmentId equals AD.DepartmentId
                                  join ADG in _context.DesignationMaster on A.DesignationId equals ADG.DesignationId
                                  join AB in _context.UserMaster on F.CreatedBy equals AB.UserId
                                  join O in _context.IncidentOpinion on F.OpinionId equals O.OpinionId

                                  select new IncidentApproval_ReAssignedOpinionLog
                                  {
                                      ReAssignedOpinionLogId = F.ReAssignedOpinionLogId,
                                      IncidentApprovalId = F.IncidentApprovalId,
                                      OpinionId = F.OpinionId,
                                      OpinionNo = O.OpinionNo,
                                      CreatedBy = F.CreatedBy,
                                      ReAssignedBy = AB.UserName,
                                      ReAssignedDate = F.CreatedDate,
                                      OpinionUserId = F.OpinionUserId,
                                      PrevRespondentName = R.UserName,
                                      PrevInvDepartment = RD.DepartmentName,
                                      PrevInvDesignation = RDG.DesignationName,
                                      ReAssignedOpinionUserId = F.ReAssignedOpinionUserId,
                                      AssignedUserName = A.UserName,
                                      AssignUserDepartment = AD.DepartmentName,
                                      AssignUserDesignation = ADG.DesignationName,
                                      ReAssignedRemarks = F.ReAssignedRemarks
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
