using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using System.Linq.Expressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Bibliography;
using WebAPI.Services.Implementation.Common;
using System.Text;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Respository.Implementation.Common;
using WebAPI.Helpers.Common;
using Newtonsoft.Json;
using Microsoft.IdentityModel.Tokens;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Reflection;
using Microsoft.AspNetCore.Identity;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.ComponentModel;
using WebAPI.Models.Incident;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.VariantTypes;
using System.Net.Mail;

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class StaffDemographyVerificationRepo : IStaffDemographyVerificationRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        protected IEventLogService _eventLogService;
        protected ISendNotification _sendNotification;

        public StaffDemographyVerificationRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService, ISendNotification sendNotification)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
            _sendNotification = sendNotification;
        }
        public async Task<object> PageLoadStaffDemographyVerificationData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId)
        {
            try
            {
                // Facility List
                var staffDemographyList = await (from sd in _context.StaffDemography
                                                 join tab in _context.StaffDemographyTab
                                                 on sd.TabId equals tab.TabId
                                                 join um in _context.UserMaster
                                                 on sd.UserId equals um.UserId
                                                 where sd.FacilityId == HeaderFacilityId
                                                 select new
                                                 {
                                                     sd.TabId,
                                                     tab.TabName,
                                                     sd.Title,
                                                     sd.Institute,
                                                     sd.CountryId,
                                                     sd.FromDate,
                                                     sd.ToDate,
                                                     sd.IssueDate,
                                                     sd.ExpiryDate,
                                                     sd.OriginalFileName,
                                                     sd.AutogenFileName,
                                                     sd.FilePath,
                                                     um.EmployeeID,
                                                     sd.IsLatestCertificate,
                                                     sd.HRVerificationId,
                                                     sd.FormStatus,
                                                     sd.UserId,
                                                     sd.Lno,
                                                     sd.AdditionalTabId,
                                                     sd.HRAutogenFileName,
                                                     sd.HROriginalFileName,
                                                     sd.HRFilePath,
                                                     sd.CreatedBy,
                                                     sd.CreatedDate,
                                                     sd.ModifiedBy,
                                                     sd.ModifiedDate,
                                                     sd.ScreenName,
                                                     sd.FacilityId
                                                 })
                                 .OrderBy(sd => sd.TabId)
                                 .ToListAsync();




                // Construct the final JSON response
                var response = new
                {
                    StaffDemographyList = staffDemographyList,

                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadStaffDemographyData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

    }
}
