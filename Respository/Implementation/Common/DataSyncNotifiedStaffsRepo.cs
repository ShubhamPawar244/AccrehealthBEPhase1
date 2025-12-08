using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Services.Contracts.Common;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using NHapi.Model.V23.Datatype;

namespace WebAPI.Respository.Implementation.Common
{
    public class DataSyncNotifiedStaffsRepo : IDataSyncNotifiedStaffsRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public DataSyncNotifiedStaffsRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<DataSyncNotifiedStaffs>> GetDataSyncNotifiedStaffs()
        {
            try
            {
                var query = _context.DataSyncNotifiedStaffs.AsQueryable();

                var resultQuery = from F in query
                                  join AD in _context.UserMaster on F.UserId equals AD.UserId
                                  join D in _context.DepartmentMaster on AD.DepartmentId equals D.DepartmentId
                                  join DS in _context.DesignationMaster on AD.DesignationId equals DS.DesignationId
                                  join FC in _context.Facility on AD.DefaultFacilityId equals FC.FacilityId
                                  join C in _context.Company on FC.CompanyId equals C.CompanyId
                                  select new DataSyncNotifiedStaffs
                                  {
                                      DataSyncNotifyId = F.DataSyncNotifyId,
                                      ADConfigurationId = F.ADConfigurationId,
                                      UserName = AD.UserName,
                                      Department = D.DepartmentName,
                                      Designation = DS.DesignationName,
                                      UserId = F.UserId,
                                      FacilityName = FC.FacilityName,
                                      CompanyName =C.CompanyName,
                                      FacilityId = (long)AD.DefaultFacilityId
                                  };

                var notifyStaffs = await resultQuery.ToListAsync();

                return notifyStaffs;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<DataSyncNotifiedStaffs>> SaveNotifyStaffs(int ADConfigurationId, List<DataSyncNotifiedStaffs> dataSyncNotifiedStaffs)
        {
            try
            {
                var existData = _context.DataSyncNotifiedStaffs.ToList();

                foreach (var staff in existData)
                {
                    _context.DataSyncNotifiedStaffs.RemoveRange(staff);
                    await _context.SaveChangesAsync();
                }

                foreach (var staff in dataSyncNotifiedStaffs)
                {
                    DataSyncNotifiedStaffs notifyStaff = new DataSyncNotifiedStaffs(); notifyStaff.ADConfigurationId = ADConfigurationId;
                    notifyStaff.UserId = staff.UserId;

                    _context.DataSyncNotifiedStaffs.Add(notifyStaff);
                    await _context.SaveChangesAsync();
                }

                return dataSyncNotifiedStaffs;
            }
            catch (DbUpdateException ex)
            {
                return null;
            }

        }
    }
}
