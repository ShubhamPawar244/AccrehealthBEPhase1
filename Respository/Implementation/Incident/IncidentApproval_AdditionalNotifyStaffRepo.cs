using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using WebAPI.Models.Incident;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentApproval_AdditionalNotifyStaffRepo : IIncidentApproval_AdditionalNotifyStaffRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public IncidentApproval_AdditionalNotifyStaffRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<IncidentApproval_AdditionalNotifyStaff>> GetAdditionalNotifiedStaffs(long IncidentApprovalId)
        {
            try
            {
                var query = _context.IncidentApproval_AdditionalNotifyStaff.AsQueryable();

                var resultQuery = from F in query where F.IncidentApprovalId == IncidentApprovalId && F.IsDelete == false
                                  join AD in _context.UserMaster on F.AdditionalStaffId equals AD.UserId
                                  join D in _context.DepartmentMaster on AD.DepartmentId equals D.DepartmentId
                                  join DS in _context.DesignationMaster on AD.DesignationId equals DS.DesignationId
                                  join FC in _context.Facility on AD.DefaultFacilityId equals FC.FacilityId
                                  join C in _context.Company on FC.CompanyId equals C.CompanyId
                                  select new IncidentApproval_AdditionalNotifyStaff
                                  {
                                      ApprovalAdditionalNotifyId = F.ApprovalAdditionalNotifyId,
                                      IncidentApprovalId = F.IncidentApprovalId,
                                      UserName = AD.UserName,
                                      Department = D.DepartmentName,
                                      Designation = DS.DesignationName,
                                      AdditionalStaffId = F.AdditionalStaffId,
                                      FacilityName = C.CompanyName + " - " + FC.FacilityName,
                                      FacilityId = (long)AD.DefaultFacilityId,
                                      RowNo = F.RowNo
                                  };

                var additionalStaffs = await resultQuery.ToListAsync();

                return additionalStaffs;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
