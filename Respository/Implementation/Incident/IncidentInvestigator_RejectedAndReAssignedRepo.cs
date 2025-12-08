using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Services.Contracts.Common;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using WebAPI.Respository.Contracts.Incident;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentInvestigator_RejectedAndReAssignedRepo : IIncidentInvestigator_RejectedAndReAssignedRepo
    {
        protected AppDbContext _context;
        public IncidentInvestigator_RejectedAndReAssignedRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<IncidentInvestigator_RejectedAndReAssigned>> GetRejectedHistory(long IncidentApprovalId)
        {
            try
            {
                var query = _context.IncidentInvestigator_RejectedAndReAssigned.AsQueryable();

                var resultQuery = from F in query
                                  where F.IncidentApprovalId == IncidentApprovalId && F.InvestigatorRejectedDate != null && F.IsDelete == false                                  
                                  join R in _context.UserMaster on F.RejectedInvestigatorId equals R.UserId
                                  join RD in _context.DepartmentMaster on R.DepartmentId equals RD.DepartmentId
                                  join RDG in _context.DesignationMaster on R.DesignationId equals RDG.DesignationId
                                  join A in _context.UserMaster on F.ReAssignedInvestigatorId equals A.UserId
                                  join AD in _context.DepartmentMaster on A.DepartmentId equals AD.DepartmentId
                                  join ADG in _context.DesignationMaster on A.DesignationId equals ADG.DesignationId
                                  join AB in _context.UserMaster on F.AssignedBy equals AB.UserId

                                  select new IncidentInvestigator_RejectedAndReAssigned
                                  {
                                      InvestigatorRejectedId = F.InvestigatorRejectedId,
                                      IncidentInvestigationId = F.IncidentInvestigationId,
                                      FacilityId = F.FacilityId,
                                      IncidentApprovalId = F.IncidentApprovalId,
                                      RejectedInvestigatorId = F.RejectedInvestigatorId,
                                      PrevInvestigatorName = R.UserName,
                                      PrevInvDepartment = RD.DepartmentName,
                                      PrevInvDesignation = RDG.DesignationName,
                                      AssignedBy = F.AssignedBy,
                                      AssignerUserName = AB.UserName,
                                      ReAssignedInvestigatorId = F.ReAssignedInvestigatorId,
                                      AssignedUserName = A.UserName,
                                      AssignUserDepartment = AD.DepartmentName,
                                      AssignUserDesignation = ADG.DesignationName,
                                      InvestigatorRejectedDate = F.InvestigatorRejectedDate,
                                      RejectedReason = F.RejectedReason,
                                      InvestigatorReAssignedDate = F.InvestigatorReAssignedDate,
                                      IsAssigned = F.IsAssigned
                                  };

                return await resultQuery.ToListAsync();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<IncidentInvestigator_RejectedAndReAssigned>> GetReAssignInvestigatorHistory(long IncidentApprovalId)
        {
            try
            {
                var query = _context.IncidentInvestigator_RejectedAndReAssigned.AsQueryable();

                var resultQuery = from F in query
                                  where F.IncidentApprovalId == IncidentApprovalId && F.InvestigatorRejectedDate == null && F.IsDelete == false
                                  join R in _context.UserMaster on F.RejectedInvestigatorId equals R.UserId
                                  join RD in _context.DepartmentMaster on R.DepartmentId equals RD.DepartmentId
                                  join RDG in _context.DesignationMaster on R.DesignationId equals RDG.DesignationId
                                  join A in _context.UserMaster on F.ReAssignedInvestigatorId equals A.UserId
                                  join AD in _context.DepartmentMaster on A.DepartmentId equals AD.DepartmentId
                                  join ADG in _context.DesignationMaster on A.DesignationId equals ADG.DesignationId
                                  join AB in _context.UserMaster on F.AssignedBy equals AB.UserId

                                  select new IncidentInvestigator_RejectedAndReAssigned
                                  {                                      
                                      InvestigatorRejectedId = F.InvestigatorRejectedId,
                                      IncidentInvestigationId = F.IncidentInvestigationId,
                                      FacilityId = F.FacilityId,
                                      IncidentApprovalId = F.IncidentApprovalId,
                                      RejectedInvestigatorId = F.RejectedInvestigatorId,
                                      PrevInvestigatorName = R.UserName,
                                      PrevInvDepartment = RD.DepartmentName,
                                      PrevInvDesignation = RDG.DesignationName,
                                      AssignedBy = F.AssignedBy,
                                      AssignerUserName = AB.UserName,
                                      ReAssignedInvestigatorId = F.ReAssignedInvestigatorId,
                                      AssignedUserName = A.UserName,
                                      AssignUserDepartment = AD.DepartmentName,
                                      AssignUserDesignation = ADG.DesignationName,
                                      ReAssigneRemarks = F.ReAssigneRemarks,
                                      InvestigatorReAssignedDate = F.InvestigatorReAssignedDate
                                  };

                return await resultQuery.ToListAsync();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<ReplaceHistory>> GetReplaceHistory(long IncidentApprovalId)
        {
            try
            {
                var query = _context.IncidentInvestigator_RejectedAndReAssigned.AsQueryable();

                var resultQuery = await (from F in query
                                   where F.IncidentApprovalId == IncidentApprovalId && F.InvestigatorRejectedDate != null && F.IsDelete == false && F.IsAssigned == false
                                   join IA in _context.IncidentApprovalInvestigators on F.RejectedInvestigatorId equals IA.UserId
                                   where IA.IncidentApprovalId == IncidentApprovalId && IA.IsDelete == false
                                   join R in _context.UserMaster on F.RejectedInvestigatorId equals R.UserId
                                   join RD in _context.DepartmentMaster on R.DepartmentId equals RD.DepartmentId
                                   join RDG in _context.DesignationMaster on R.DesignationId equals RDG.DesignationId

                                   select new ReplaceHistory
                                   {
                                       AssignedInvestigatorsId = IA.AssignedInvestigatorsId,
                                       InvestigatorRejectedId = F.InvestigatorRejectedId,
                                       IncidentInvestigationId = F.IncidentInvestigationId,
                                       FacilityId = F.FacilityId,
                                       IncidentApprovalId = F.IncidentApprovalId,
                                       RejectedInvestigatorId = F.RejectedInvestigatorId,
                                       PrevInvestigatorName = R.UserName,
                                       PrevInvDepartment = RD.DepartmentName,
                                       PrevInvDesignation = RDG.DesignationName,
                                       RejectedReason = F.RejectedReason,
                                   }).ToListAsync();

                return resultQuery;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
