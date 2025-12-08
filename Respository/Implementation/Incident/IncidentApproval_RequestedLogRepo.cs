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
    public class IncidentApproval_RequestedLogRepo : IIncidentApproval_RequestedLogRepo
    {
        protected AppDbContext _context;
        public IncidentApproval_RequestedLogRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<IncidentApproval_RequestedLog>> GetRequestedHistory(long IncidentId)
        {
            try
            {
                var query = _context.IncidentApproval_RequestedLog.AsQueryable();

                var resultQuery = from F in query
                                  where F.IncidentId == IncidentId && F.IsDelete == false
                                  join R in _context.UserMaster on F.RequestedUserId equals R.UserId
                                  join RD in _context.DepartmentMaster on R.DepartmentId equals RD.DepartmentId
                                  join RDG in _context.DesignationMaster on R.DesignationId equals RDG.DesignationId

                                  select new IncidentApproval_RequestedLog
                                  {
                                      RequestIncidentId = F.RequestIncidentId,
                                      IncidentId = F.IncidentId,
                                      RequestedUserId = F.RequestedUserId,
                                      RequestedUserName = R.UserName,
                                      Department = RD.DepartmentName,
                                      Designation = RDG.DesignationName,
                                      RequestedDate = F.RequestedDate,
                                      RequestedRemarks = F.RequestedRemarks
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
