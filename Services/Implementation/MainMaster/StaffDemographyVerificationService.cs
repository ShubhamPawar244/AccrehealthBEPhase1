using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.Common;
namespace WebAPI.Services.Implementation.MainMaster
{
    public class StaffDemographyVerificationService : IStaffDemographyVerificationService
    {
        private readonly IStaffDemographyVerificationRepo _staffRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public StaffDemographyVerificationService(AppDbContext context, IStaffDemographyVerificationRepo staffRepository, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _staffRepository = staffRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }
        public async Task<Result> PageLoadStaffDemographyVerificationData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            int moduleId = await (from um in _context.Menu
                      .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            try
            {


                var staffdemoVerifyList = await _staffRepository.PageLoadStaffDemographyVerificationData(LoginUserId, moduleId, (int)MenuId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = staffdemoVerifyList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, (int)MenuId, "Location", "PageLoadLocationTypeData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

    }
}
