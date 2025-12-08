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
    public class StaffDemographyService : IStaffDemographyService
    {
        private readonly IStaffDemographyRepo _staffRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public StaffDemographyService(AppDbContext context, IStaffDemographyRepo staffRepository, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _staffRepository = staffRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }


        public async Task<Result> ReorderStaffDemographyTabs(List<MM_Tabs> staffDemographyTabs)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                //var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);
                //var oldcadata = existingCA.Clone();
                var reorderedData = await _staffRepository.ReorderStaffDemographyTabs(staffDemographyTabs);
                if (reorderedData == null || !reorderedData.Any())
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                //long eventId = _eventLogService.LogEvent(categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, "Update", $"Updated category affected for {categoryAffected.CategoryAffected}", categoryAffected.LoginUserId);
                //_context.AddAuditLogs(eventId, categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, categoryAffected.LoginUserId, oldcadata, categoryAffected);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = staffDemographyTabs
                };
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Service",
                //    ex.Message, ex.StackTrace, categoryAffected.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> PageLoadStaffDemographyData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            int moduleId = await (from um in _context.Menu
                      .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            try
            {


                var locationList = await _staffRepository.PageLoadStaffDemographyData(LoginUserId, moduleId, (int)MenuId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = locationList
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

        public async Task<Result> CreateStaffDemography(List<MM_StaffDemography> staffDemogrpahySave, List<IFormFile> attachments)
        {
            try
            {
                if (staffDemogrpahySave == null || !staffDemogrpahySave.Any())
                {
                    return new Result { Status = Status.Failure, Message = "Invalid Data", Data = null };
                }

                var staffDemographyAttachments = new List<MM_StaffDemography>();

                if (attachments != null)
                {
                    var folderPath = Path.Combine("Attachments", "MainMaster", "StaffDemography");
                    Directory.CreateDirectory(folderPath); // Ensure the directory exists

                    foreach (var file in attachments)
                    {
                        var guid = Guid.NewGuid().ToString();
                        var fileExtension = Path.GetExtension(file.FileName);
                        var savedFileName = $"{guid}{fileExtension}";
                        var savedPath = Path.Combine(folderPath, savedFileName);

                        // Save the file
                        using (var stream = new FileStream(savedPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                        var firstStaffDemo = staffDemogrpahySave.First();


                        // Create MM_StaffDemography object
                        staffDemographyAttachments.Add(new MM_StaffDemography
                        {
                            StaffDemographyMappingId = firstStaffDemo.StaffDemographyMappingId,
                            OriginalFileName = file.FileName,
                            AutogenFileName = savedFileName,
                            FilePath = savedPath,
                            IsDelete = false
                        });
                    }
                }

                // Now call the repository method with the correct parameter type
                var createdRole = await _staffRepository.CreateStaffDemography(staffDemogrpahySave, staffDemographyAttachments);
                var logItem = staffDemogrpahySave.First();            
            

                long eventId = _eventLogService.LogEvent(1, "", logItem.ModuleId, logItem.MenuId, "Create", $"Create Staff Demography: {logItem.StaffDemographyMappingId}", logItem.LoginUserId);

                return new Result
                {
                    Status = Status.Success,
                    Message = Message.Add,
                    Data = new { logItem.StaffDemographyMappingId }
                };
            }
            catch (Exception ex)
            {
                var logItem2 = staffDemogrpahySave.First();

                await _errorLogService.LogErrorAsync(logItem2.ModuleId, logItem2.MenuId, "Create Staff Demography - Service", "Create Staff Demography", ex.Message, logItem2.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "NoIncidentNumber")
                {
                    msg = Message.NoIncidentNumber;
                    status = Status.Success;
                }
                else
                {
                    msg = Message.Failure;
                }
                return new Result
                {
                    Message = msg,
                    Status = status,
                    Data = null
                };
            }
        }
        public async Task<Result> CreateStaffDemographyTab(MM_Tabs mm_tabs)
        {
            try
            {
                long eventId = _eventLogService.LogEvent(0, "", mm_tabs.ModuleId, mm_tabs.MenuId, "Create", $"Created TabName: {mm_tabs.TabName}", mm_tabs.LoginUserId);

                // Check for existing facility by code
                var existingTab = await _context.StaffDemographyTab.Where(x => x.IsDelete == false && x.TabName == mm_tabs.TabName).FirstOrDefaultAsync();

                if (existingTab != null)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Success,
                        Data = existingTab.TabName
                    };
                }


                var createdTab = await _staffRepository.CreateStaffDemographyTab(mm_tabs);
                // var UserId = facility.LoginUserId;


                //_context.Entry(facility).State = EntityState.Added;
                // _context.AddAuditLogs(eventId, UserId);
                //await _context.SaveChangesAsync();

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = mm_tabs
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_tabs.ModuleId, mm_tabs.MenuId, "Tab", "Create TabName", ex.Message, mm_tabs.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateStaffDemographyAdditional(MM_AdditionalTab mm_additionaltab)
        {
            try
            {
                long eventId = _eventLogService.LogEvent(0, "", mm_additionaltab.ModuleId, mm_additionaltab.MenuId, "Create", $"Created AdditionalTab: {mm_additionaltab.Title}", mm_additionaltab.LoginUserId);

                // Check for existing facility by code
                var existingLicense = await _context.StaffDemographyAdditional.Where(x => x.IsDelete == false && x.Title == mm_additionaltab.Title).FirstOrDefaultAsync();

                if (existingLicense != null)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Failure,
                        Data = existingLicense.Title
                    };
                }


                var createdTab = await _staffRepository.CreateStaffDemographyAdditional(mm_additionaltab);
                // var UserId = facility.LoginUserId;


                //_context.Entry(facility).State = EntityState.Added;
                // _context.AddAuditLogs(eventId, UserId);
                //await _context.SaveChangesAsync();

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = mm_additionaltab
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_additionaltab.ModuleId, mm_additionaltab.MenuId, "AdditionalTab", "Create AdditionalTab", ex.Message, mm_additionaltab.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateStaffDemographyCertification(MM_Certification mm_certification)
        {
            try
            {
                long eventId = _eventLogService.LogEvent(0, "", mm_certification.ModuleId, mm_certification.MenuId, "Create", $"Created Certificstion: {mm_certification.CertificationTitle}", mm_certification.LoginUserId);

                // Check for existing facility by code
                var existingCerti = await _context.StaffDemographyCertification.Where(x => x.IsDelete == false && x.CertificationTitle == mm_certification.CertificationTitle).FirstOrDefaultAsync();

                if (existingCerti != null)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Failure,
                        Data = existingCerti.CertificationTitle
                    };
                }


                var createdTab = await _staffRepository.CreateStaffDemographyCertification(mm_certification);
                // var UserId = facility.LoginUserId;


                //_context.Entry(facility).State = EntityState.Added;
                // _context.AddAuditLogs(eventId, UserId);
                //await _context.SaveChangesAsync();

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = mm_certification
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_certification.ModuleId, mm_certification.MenuId, "License", "Create Certification", ex.Message, mm_certification.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateStaffDemographyLicense(MM_License mm_license)
        {
            try
            {
                long eventId = _eventLogService.LogEvent(0, "", mm_license.ModuleId, mm_license.MenuId, "Create", $"Created License: {mm_license.Title}", mm_license.LoginUserId);

                // Check for existing facility by code
                var existingLicense = await _context.StaffDemographyLicense.Where(x => x.IsDelete == false && x.Title == mm_license.Title).FirstOrDefaultAsync();

                if (existingLicense != null)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Failure,
                        Data = existingLicense.Title
                    };
                }


                var createdTab = await _staffRepository.CreateStaffDemographyLicense(mm_license);
                // var UserId = facility.LoginUserId;


                //_context.Entry(facility).State = EntityState.Added;
                // _context.AddAuditLogs(eventId, UserId);
                //await _context.SaveChangesAsync();

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = mm_license
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_license.ModuleId, mm_license.MenuId, "License", "Create License", ex.Message, mm_license.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }

        }

        public async Task<Result> CreateStaffDemographyVerificationStatus(MM_VerificationStatus mm_verificationstatus)
        {
            try
            {
                long eventId = _eventLogService.LogEvent(0, "", mm_verificationstatus.ModuleId, mm_verificationstatus.MenuId, "Create", $"Created Certificstion: {mm_verificationstatus.VerificationStatus}", mm_verificationstatus.LoginUserId);

                // Check for existing facility by code
                var existingCerti = await _context.StaffDemographyVerificationStatus.Where(x => x.IsDelete == false && x.VerificationStatus == mm_verificationstatus.VerificationStatus).FirstOrDefaultAsync();

                if (existingCerti != null)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Failure,
                        Data = existingCerti.VerificationStatus
                    };
                }


                var createdTab = await _staffRepository.CreateStaffDemographyVerificationStatus(mm_verificationstatus);
                // var UserId = facility.LoginUserId;


                //_context.Entry(facility).State = EntityState.Added;
                // _context.AddAuditLogs(eventId, UserId);
                //await _context.SaveChangesAsync();

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = mm_verificationstatus
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_verificationstatus.ModuleId, mm_verificationstatus.MenuId, "License", "Create Certification", ex.Message, mm_verificationstatus.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> CreateStaffDemographyVerificationByHR(MM_VerificationByHR mm_verificationbyhr)
        {
            try
            {
                long eventId = _eventLogService.LogEvent(0, "", mm_verificationbyhr.ModuleId, mm_verificationbyhr.MenuId, "Create", $"Created Certificstion: {mm_verificationbyhr.HRVerificationStatus}", mm_verificationbyhr.LoginUserId);

                // Check for existing facility by code
                var existingCerti = await _context.StaffDemographyVerificationByHR.Where(x => x.IsDelete == false && x.HRVerificationStatus == mm_verificationbyhr.HRVerificationStatus).FirstOrDefaultAsync();

                if (existingCerti != null)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Failure,
                        Data = existingCerti.HRVerificationStatus
                    };
                }


                var createdTab = await _staffRepository.CreateStaffDemographyVerificationByHR(mm_verificationbyhr);
                // var UserId = facility.LoginUserId;


                //_context.Entry(facility).State = EntityState.Added;
                // _context.AddAuditLogs(eventId, UserId);
                //await _context.SaveChangesAsync();

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = mm_verificationbyhr
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_verificationbyhr.ModuleId, mm_verificationbyhr.MenuId, "License", "Create Certification", ex.Message, mm_verificationbyhr.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }



        public async Task<Result> DeleteStaffDemographyTab(int TabId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existingTab = await (from um in _context.StaffDemography
                   .Where(u => u.TabId == TabId)
                   .DefaultIfEmpty()
                                     select um).FirstOrDefaultAsync();
            // var existingFacility = await _facilityRepository.DeleteFacility(facilityId, LoginUserId,moduleId,menuId);
            if (existingTab == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = TabId.ToString()

                };
            }

            try
            {
                var originalValues = _context.Entry(existingTab).OriginalValues.Clone();

                existingTab.IsDelete = true;
                await _staffRepository.DeleteStaffDemographyTab(TabId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(TabId, "", moduleId, MenuId, "Delete", $"Deleted Tab - {existingTab.TabName}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = TabId.ToString()

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Tab", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteStaffDemographyAddition(int AdditionalTabId, long LoginUserId, int MenuId)
        {
            int moduleId = await(from um in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                 select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existingAdditional = await(from um in _context.StaffDemographyAdditional
                   .Where(u => u.AdditionalTabId == AdditionalTabId)
                   .DefaultIfEmpty()
                                        select um).FirstOrDefaultAsync();
            // var existingFacility = await _facilityRepository.DeleteFacility(facilityId, LoginUserId,moduleId,menuId);
            if (existingAdditional == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = AdditionalTabId.ToString()

                };
            }

            try
            {
                var originalValues = _context.Entry(existingAdditional).OriginalValues.Clone();

                existingAdditional.IsDelete = true;
                await _staffRepository.DeleteStaffDemographyAddition(AdditionalTabId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(AdditionalTabId, "", moduleId, MenuId, "Delete", $"Deleted AdditionTab - {existingAdditional.Title}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = AdditionalTabId.ToString()

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Tab", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteStaffDemographyLicense(int LicenseId, long LoginUserId, int MenuId)
        {
            int moduleId = await(from um in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                 select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existingLicense = await(from um in _context.StaffDemographyLicense
                   .Where(u => u.LicenseId == LicenseId)
                   .DefaultIfEmpty()
                                    select um).FirstOrDefaultAsync();
            // var existingFacility = await _facilityRepository.DeleteFacility(facilityId, LoginUserId,moduleId,menuId);
            if (existingLicense == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = LicenseId.ToString()

                };
            }

            try
            {
                var originalValues = _context.Entry(existingLicense).OriginalValues.Clone();

                existingLicense.IsDelete = true;
                await _staffRepository.DeleteStaffDemographyLicense(LicenseId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(LicenseId, "", moduleId, MenuId, "Delete", $"Deleted License - {existingLicense.Title}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = LicenseId.ToString()

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Tab", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetAllStaffDemographyTab(StaffDemographyListParams staffdemographyListParams)
        {
            try
            {


                var paginatedResponse = await _staffRepository.GetAllStaffDemographyTab(staffdemographyListParams);
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    await _eventLogService.LogEventAsync(staffdemographyListParams.HeaderFacility, "", staffdemographyListParams.ModuleId, staffdemographyListParams.MenuId, "Get All StaffDemography", "Searched for All StaffDemography", staffdemographyListParams.LoginUserId);
                    return new Result
                    {
                        Message = Message.Fetch,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };

                }


            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffdemographyListParams.ModuleId, staffdemographyListParams.MenuId, "GetAllStaffDemography", ex.Message, ex.StackTrace, staffdemographyListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetAllStaffDemographyAdditional(StaffDemographyAdditionalListParams staffdemographyAdditionalListParams)
        {
            try
            {


                var paginatedResponse = await _staffRepository.GetAllStaffDemographyAdditional(staffdemographyAdditionalListParams);
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    await _eventLogService.LogEventAsync(staffdemographyAdditionalListParams.HeaderFacility, "", staffdemographyAdditionalListParams.ModuleId, staffdemographyAdditionalListParams.MenuId, "Get All StaffDemography Additional", "Searched for All StaffDemography Additional", staffdemographyAdditionalListParams.LoginUserId);
                    return new Result
                    {
                        Message = Message.Fetch,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };

                }


            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffdemographyAdditionalListParams.ModuleId, staffdemographyAdditionalListParams.MenuId, "GetAllStaffDemographyAdditional", ex.Message, ex.StackTrace, staffdemographyAdditionalListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetAllStaffDemographyCertification(StaffDemographyCertificationListParams staffdemographyCertificationListParams)
        {
            try
            {


                var paginatedResponse = await _staffRepository.GetAllStaffDemographyCertification(staffdemographyCertificationListParams);
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    await _eventLogService.LogEventAsync(staffdemographyCertificationListParams.HeaderFacility, "", staffdemographyCertificationListParams.ModuleId, staffdemographyCertificationListParams.MenuId, "Get All StaffDemography Certification", "Searched for All StaffDemography Certification", staffdemographyCertificationListParams.LoginUserId);
                    return new Result
                    {
                        Message = Message.Fetch,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };

                }


            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffdemographyCertificationListParams.ModuleId, staffdemographyCertificationListParams.MenuId, "GetAllStaffDemographyCertification", ex.Message, ex.StackTrace, staffdemographyCertificationListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetAllStaffDemographyLicense(StaffDemographyLicenseListParams staffdemographyLicenseListParams)
        {
            try
            {


                var paginatedResponse = await _staffRepository.GetAllStaffDemographyLicense(staffdemographyLicenseListParams);
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    await _eventLogService.LogEventAsync(staffdemographyLicenseListParams.HeaderFacility, "", staffdemographyLicenseListParams.ModuleId, staffdemographyLicenseListParams.MenuId, "Get All StaffDemography License", "Searched for All StaffDemography License", staffdemographyLicenseListParams.LoginUserId);
                    return new Result
                    {
                        Message = Message.Fetch,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };

                }


            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffdemographyLicenseListParams.ModuleId, staffdemographyLicenseListParams.MenuId, "GetAllStaffDemographyLicense", ex.Message, ex.StackTrace, staffdemographyLicenseListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetStaffDemographyAllVerificationStatus(StaffDemographyVerificationStatusListParams staffdemographyVerificationStatusListParams)
        {
            try
            {


                var paginatedResponse = await _staffRepository.GetStaffDemographyAllVerificationStatus(staffdemographyVerificationStatusListParams);
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    await _eventLogService.LogEventAsync(staffdemographyVerificationStatusListParams.HeaderFacility, "", staffdemographyVerificationStatusListParams.ModuleId, staffdemographyVerificationStatusListParams.MenuId, "Get All StaffDemography Certification", "Searched for All StaffDemography Certification", staffdemographyVerificationStatusListParams.LoginUserId);
                    return new Result
                    {
                        Message = Message.Fetch,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };

                }


            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffdemographyVerificationStatusListParams.ModuleId, staffdemographyVerificationStatusListParams.MenuId, "GetAllStaffDemographyCertification", ex.Message, ex.StackTrace, staffdemographyVerificationStatusListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetStaffDemographyAllVerificationByHR(StaffDemographyVerificationByHRListParams staffDemographyVerificationByHRListParams)
        {
            try
            {


                var paginatedResponse = await _staffRepository.GetStaffDemographyAllVerificationByHR(staffDemographyVerificationByHRListParams);
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    await _eventLogService.LogEventAsync(staffDemographyVerificationByHRListParams.HeaderFacility, "", staffDemographyVerificationByHRListParams.ModuleId, staffDemographyVerificationByHRListParams.MenuId, "Get All StaffDemography Certification", "Searched for All StaffDemography Certification", staffDemographyVerificationByHRListParams.LoginUserId);
                    return new Result
                    {
                        Message = Message.Fetch,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };

                }


            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffDemographyVerificationByHRListParams.ModuleId, staffDemographyVerificationByHRListParams.MenuId, "GetAllStaffDemographyCertification", ex.Message, ex.StackTrace, staffDemographyVerificationByHRListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> GetStaffDemographyAdditionalById(int AdditionalTabId, long LoginUserId)
        {
            var existingAdditional = await(from um in _context.StaffDemographyAdditional
         .Where(u => u.AdditionalTabId == AdditionalTabId).DefaultIfEmpty()
                                        select um).FirstOrDefaultAsync();
            if (existingAdditional == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await(from um in _context.StaffDemographyAdditional
           .Where(u => u.AdditionalTabId == AdditionalTabId)
                                 select um.ModuleId).FirstOrDefaultAsync();

            int menuId = await(from um in _context.StaffDemographyAdditional
           .Where(u => u.AdditionalTabId == AdditionalTabId)
                               select um.MenuId).FirstOrDefaultAsync();
            try
            {
                string Title = await(from um in _context.StaffDemographyAdditional
               .Where(u => u.AdditionalTabId == AdditionalTabId)
                                     select um.Title).FirstOrDefaultAsync();


                var tab = await _staffRepository.GetStaffDemographyAdditionabyID(AdditionalTabId, LoginUserId, moduleId, menuId);
                await _eventLogService.LogEventAsync(0, "", moduleId, menuId, "Get Additionaltab By Id", $"Searched for Additionaltab {Title} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = tab
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "AdditionTab", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetStaffDemographyById(int TabId, long LoginUserId)
        {
            var existingTab = await (from um in _context.StaffDemographyTab
          .Where(u => u.TabId == TabId).DefaultIfEmpty()
                                     select um).FirstOrDefaultAsync();
            if (existingTab == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from um in _context.StaffDemographyTab
           .Where(u => u.TabId == TabId)
                                  select um.ModuleId).FirstOrDefaultAsync();

            int menuId = await (from um in _context.StaffDemographyTab
           .Where(u => u.TabId == TabId)
                                select um.MenuId).FirstOrDefaultAsync();
            try
            {
                string TabName = await (from um in _context.StaffDemographyTab
               .Where(u => u.TabId == TabId)
                                        select um.TabName).FirstOrDefaultAsync();


                var tab = await _staffRepository.GetStaffDemographybyID(TabId, LoginUserId, moduleId, menuId);
                await _eventLogService.LogEventAsync(0, "", moduleId, menuId, "Get Tab By Id", $"Searched for Facility {TabName} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = tab
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "Tab", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetStaffDemographyCertificationById(int CertificateId, long LoginUserId)
        {
            var existingCerti = await(from um in _context.StaffDemographyCertification
        .Where(u => u.CertificateId == CertificateId).DefaultIfEmpty()
                                           select um).FirstOrDefaultAsync();
            if (existingCerti == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await(from um in _context.StaffDemographyCertification
           .Where(u => u.CertificateId == CertificateId)
                                 select um.ModuleId).FirstOrDefaultAsync();

            int menuId = await(from um in _context.StaffDemographyCertification
           .Where(u => u.CertificateId == CertificateId)
                               select um.MenuId).FirstOrDefaultAsync();
            try
            {
                string Title = await(from um in _context.StaffDemographyCertification
               .Where(u => u.CertificateId == CertificateId)
                                     select um.CertificationTitle).FirstOrDefaultAsync();


                var tab = await _staffRepository.GetStaffDemographyCertificationbyID(CertificateId, LoginUserId, moduleId, menuId);
                await _eventLogService.LogEventAsync(0, "", moduleId, menuId, "Get Certification By Id", $"Searched for Certification {Title} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = tab
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "AdditionTab", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetStaffDemographyLicenseById(int LicenseId, long LoginUserId)
        {
            var existingLicense = await(from um in _context.StaffDemographyLicense
          .Where(u => u.LicenseId == LicenseId).DefaultIfEmpty()
                                    select um).FirstOrDefaultAsync();
            if (existingLicense == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await(from um in _context.StaffDemographyLicense
           .Where(u => u.LicenseId == LicenseId)
                                 select um.ModuleId).FirstOrDefaultAsync();

            int menuId = await(from um in _context.StaffDemographyLicense
           .Where(u => u.LicenseId == LicenseId)
                               select um.MenuId).FirstOrDefaultAsync();
            try
            {
                string Title = await(from um in _context.StaffDemographyLicense
               .Where(u => u.LicenseId == LicenseId)
                                       select um.Title).FirstOrDefaultAsync();


                var tab = await _staffRepository.GetStaffDemographyLicensebyID(LicenseId, LoginUserId, moduleId, menuId);
                await _eventLogService.LogEventAsync(0, "", moduleId, menuId, "Get License By Id", $"Searched for License {Title} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = tab
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "License", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetStaffdemographyVerificationStatusById(int VerificationId, long LoginUserId)
        {
            var existingCerti = await (from um in _context.StaffDemographyVerificationStatus
        .Where(u => u.VerificationId == VerificationId).DefaultIfEmpty()
                                       select um).FirstOrDefaultAsync();
            if (existingCerti == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from um in _context.StaffDemographyVerificationStatus
           .Where(u => u.VerificationId == VerificationId)
                                  select um.ModuleId).FirstOrDefaultAsync();

            int menuId = await (from um in _context.StaffDemographyVerificationStatus
           .Where(u => u.VerificationId == VerificationId)
                                select um.MenuId).FirstOrDefaultAsync();
            try
            {
                string Title = await (from um in _context.StaffDemographyVerificationStatus
               .Where(u => u.VerificationId == VerificationId)
                                      select um.VerificationStatus).FirstOrDefaultAsync();


                var tab = await _staffRepository.GetStaffdemographyVerificationStatusById(VerificationId, LoginUserId, moduleId, menuId);
                await _eventLogService.LogEventAsync(0, "", moduleId, menuId, "Get Certification By Id", $"Searched for Certification {Title} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = tab
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "AdditionTab", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetStaffdemographyVerificationByHRById(int HRVerificationId, long LoginUserId)
        {
            var existingCerti = await (from um in _context.StaffDemographyVerificationByHR
        .Where(u => u.HRVerificationId == HRVerificationId).DefaultIfEmpty()
                                       select um).FirstOrDefaultAsync();
            if (existingCerti == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from um in _context.StaffDemographyVerificationByHR
           .Where(u => u.HRVerificationId == HRVerificationId)
                                  select um.ModuleId).FirstOrDefaultAsync();

            int menuId = await (from um in _context.StaffDemographyVerificationByHR
           .Where(u => u.HRVerificationId == HRVerificationId)
                                select um.MenuId).FirstOrDefaultAsync();
            try
            {
                string Title = await (from um in _context.StaffDemographyVerificationByHR
               .Where(u => u.HRVerificationId == HRVerificationId)
                                      select um.HRVerificationStatus).FirstOrDefaultAsync();


                var tab = await _staffRepository.GetStaffdemographyVerificationByHRById(HRVerificationId, LoginUserId, moduleId, menuId);
                await _eventLogService.LogEventAsync(0, "", moduleId, menuId, "Get Certification By Id", $"Searched for Certification {Title} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = tab
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "AdditionTab", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }




        public async Task<Result> UpdateStaffDemographyTab(MM_Tabs mm_tabs)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingTab = await _context.StaffDemographyTab.FindAsync(mm_tabs.TabId);
                //long eventId = _eventLogService.LogEvent(0, "",facility.ModuleId, facility.MenuId, "Update", $"Update facility Button Clicked for {facility.FacilityName}", facility.LoginUserId);

                // Call the repository to update the facility and capture the modified entity
                var updatedTab = await _staffRepository.UpdateStaffDemographyTab(mm_tabs);
                if (updatedTab == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                var olduserdata = existingTab.Clone();
                // _context.AddAuditLogs(eventId, facility.LoginUserId, updatedFacility,facility);
                //await _context.SaveChangesAsync(); // Save the audit logs

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(mm_tabs.TabId, "", mm_tabs.ModuleId, mm_tabs.MenuId, "Update", $"Updated facility for {mm_tabs.TabName}", mm_tabs.LoginUserId);
                _context.AddAuditLogs(eventId, mm_tabs.TabId, "", mm_tabs.ModuleId, mm_tabs.MenuId, mm_tabs.LoginUserId, olduserdata, mm_tabs);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = mm_tabs
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_tabs.ModuleId, mm_tabs.MenuId, "UpdateTab - Service",
                    ex.Message, ex.StackTrace, mm_tabs.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateStaffDemographyAdditional(MM_AdditionalTab mm_additionaltab)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingLicense = await _context.StaffDemographyAdditional.FindAsync(mm_additionaltab.AdditionalTabId);
                //long eventId = _eventLogService.LogEvent(0, "",facility.ModuleId, facility.MenuId, "Update", $"Update facility Button Clicked for {facility.FacilityName}", facility.LoginUserId);

                // Call the repository to update the facility and capture the modified entity
                var updatedLicense = await _staffRepository.UpdateStaffDemographyAdditional(mm_additionaltab);
                if (updatedLicense == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                var olduserdata = existingLicense.Clone();
                // _context.AddAuditLogs(eventId, facility.LoginUserId, updatedFacility,facility);
                //await _context.SaveChangesAsync(); // Save the audit logs

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(mm_additionaltab.AdditionalTabId, "", mm_additionaltab.ModuleId, mm_additionaltab.MenuId, "Update", $"Updated AdditionalTab for {mm_additionaltab.Title}", mm_additionaltab.LoginUserId);
                _context.AddAuditLogs(eventId, mm_additionaltab.AdditionalTabId, "", mm_additionaltab.ModuleId, mm_additionaltab.MenuId, mm_additionaltab.LoginUserId, olduserdata, mm_additionaltab);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = mm_additionaltab
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_additionaltab.ModuleId, mm_additionaltab.MenuId, "UpdateAdditionalTab - Service",
                    ex.Message, ex.StackTrace, mm_additionaltab.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateStaffDemographyCertification(MM_Certification mm_Certification)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingcerti = await _context.StaffDemographyCertification.FindAsync(mm_Certification.CertificateId);
                //long eventId = _eventLogService.LogEvent(0, "",facility.ModuleId, facility.MenuId, "Update", $"Update facility Button Clicked for {facility.FacilityName}", facility.LoginUserId);

                // Call the repository to update the facility and capture the modified entity
                var updatedCerti = await _staffRepository.UpdateStaffDemographyCertification(mm_Certification);
                if (updatedCerti == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                var olduserdata = existingcerti.Clone();
                // _context.AddAuditLogs(eventId, facility.LoginUserId, updatedFacility,facility);
                //await _context.SaveChangesAsync(); // Save the audit logs

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(mm_Certification.CertificateId, "", mm_Certification.ModuleId, mm_Certification.MenuId, "Update", $"Updated Staffdemography for {mm_Certification.CertificationTitle}", mm_Certification.LoginUserId);
                _context.AddAuditLogs(eventId, mm_Certification.CertificateId, "", mm_Certification.ModuleId, mm_Certification.MenuId, mm_Certification.LoginUserId, olduserdata, mm_Certification);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = mm_Certification
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_Certification.ModuleId, mm_Certification.MenuId, "UpdateCertification - Service",
                    ex.Message, ex.StackTrace, mm_Certification.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateStaffDemographyLicense(MM_License mm_license)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingLicense = await _context.StaffDemographyLicense.FindAsync(mm_license.LicenseId);
                //long eventId = _eventLogService.LogEvent(0, "",facility.ModuleId, facility.MenuId, "Update", $"Update facility Button Clicked for {facility.FacilityName}", facility.LoginUserId);

                // Call the repository to update the facility and capture the modified entity
                var updatedLicense = await _staffRepository.UpdateStaffDemographyLicense(mm_license);
                if (updatedLicense == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                var olduserdata = existingLicense.Clone();
                // _context.AddAuditLogs(eventId, facility.LoginUserId, updatedFacility,facility);
                //await _context.SaveChangesAsync(); // Save the audit logs

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(mm_license.LicenseId, "", mm_license.ModuleId, mm_license.MenuId, "Update", $"Updated license for {mm_license.Title}", mm_license.LoginUserId);
                _context.AddAuditLogs(eventId, mm_license.LicenseId, "", mm_license.ModuleId, mm_license.MenuId, mm_license.LoginUserId, olduserdata, mm_license);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = mm_license
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_license.ModuleId, mm_license.MenuId, "UpdateLicense - Service",
                    ex.Message, ex.StackTrace, mm_license.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateStaffDemographyVerificationStatus(MM_VerificationStatus mm_verificationstatus)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingcerti = await _context.StaffDemographyVerificationStatus.FindAsync(mm_verificationstatus.VerificationId);
                //long eventId = _eventLogService.LogEvent(0, "",facility.ModuleId, facility.MenuId, "Update", $"Update facility Button Clicked for {facility.FacilityName}", facility.LoginUserId);

                // Call the repository to update the facility and capture the modified entity
                var updatedCerti = await _staffRepository.UpdateStaffDemographyVerificationStatus(mm_verificationstatus);
                if (updatedCerti == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                var olduserdata = existingcerti.Clone();
                // _context.AddAuditLogs(eventId, facility.LoginUserId, updatedFacility,facility);
                //await _context.SaveChangesAsync(); // Save the audit logs

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(mm_verificationstatus.VerificationId, "", mm_verificationstatus.VerificationId, mm_verificationstatus.MenuId, "Update", $"Updated Staffdemography for {mm_verificationstatus.VerificationStatus}", mm_verificationstatus.LoginUserId);
                _context.AddAuditLogs(eventId, mm_verificationstatus.VerificationId, "", mm_verificationstatus.ModuleId, mm_verificationstatus.MenuId, mm_verificationstatus.LoginUserId, olduserdata, mm_verificationstatus);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = mm_verificationstatus
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_verificationstatus.ModuleId, mm_verificationstatus.MenuId, "UpdateCertification - Service",
                    ex.Message, ex.StackTrace, mm_verificationstatus.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> UpdateStaffDemographyVerificationByHR(MM_VerificationByHR mm_VerificationByHR)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingcerti = await _context.StaffDemographyVerificationByHR.FindAsync(mm_VerificationByHR.HRVerificationId);
                //long eventId = _eventLogService.LogEvent(0, "",facility.ModuleId, facility.MenuId, "Update", $"Update facility Button Clicked for {facility.FacilityName}", facility.LoginUserId);

                // Call the repository to update the facility and capture the modified entity
                var updatedCerti = await _staffRepository.UpdateStaffDemographyVerificationByHR(mm_VerificationByHR);
                if (updatedCerti == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                var olduserdata = existingcerti.Clone();
                // _context.AddAuditLogs(eventId, facility.LoginUserId, updatedFacility,facility);
                //await _context.SaveChangesAsync(); // Save the audit logs

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(mm_VerificationByHR.HRVerificationId, "", mm_VerificationByHR.ModuleId, mm_VerificationByHR.MenuId, "Update", $"Updated Staffdemography for {mm_VerificationByHR.HRVerificationStatus}", mm_VerificationByHR.LoginUserId);
               // _context.AddAuditLogs(eventId,(long) mm_VerificationByHR.HRVerificationId, "", mm_VerificationByHR.ModuleId, mm_VerificationByHR.MenuId, mm_VerificationByHR.LoginUserId, olduserdata, mm_VerificationByHR);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = mm_VerificationByHR
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_VerificationByHR.ModuleId, mm_VerificationByHR.MenuId, "UpdateCertification - Service",
                    ex.Message, ex.StackTrace, mm_VerificationByHR.LoginUserId);

                await transaction.RollbackAsync();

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
