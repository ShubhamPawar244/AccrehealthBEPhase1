using Microsoft.EntityFrameworkCore;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Respository.Implementation.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.Common;

namespace WebAPI.Services.Implementation.MainMaster
{
    public class FacilityService : IFacilityService
    {
        private readonly IFacilityRepo _facilityRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public FacilityService(AppDbContext context, IFacilityRepo facilityRepository, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _facilityRepository = facilityRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }        

        public async Task<Result> GetAllFacility(FacilityListParams facilityListParams)
        {
            try
            {
                
                
                var paginatedResponse = await _facilityRepository.GetAllFacility(facilityListParams);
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
                    await _eventLogService.LogEventAsync(facilityListParams.HeaderFacility, "", facilityListParams.ModuleId, facilityListParams.MenuId, "View", "Viewed All Facility", facilityListParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(facilityListParams.ModuleId,facilityListParams.MenuId, "GetAllFacility", ex.Message, ex.StackTrace, facilityListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetAllFacilitySearch(FacilityListParams facilityListParams)
        {
            try
            {


                var paginatedResponse = await _facilityRepository.GetAllFacilitySearch(facilityListParams);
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
                    await _eventLogService.LogEventAsync(facilityListParams.HeaderFacility, "", facilityListParams.ModuleId, facilityListParams.MenuId, "Search", "Searched for Facility", facilityListParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(facilityListParams.ModuleId, facilityListParams.MenuId, "GetAllFacility", ex.Message, ex.StackTrace, facilityListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> GetFacilityById(long FacilityId, long LoginUserId)
        {
            
            var existingFacility = await (from um in _context.Facility
           .Where(u => u.FacilityId == FacilityId).DefaultIfEmpty()select um).FirstOrDefaultAsync();
            if (existingFacility == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from um in _context.Facility
           .Where(u => u.FacilityId == FacilityId)
                                  select um.ModuleId).FirstOrDefaultAsync();

            int menuId = await (from um in _context.Facility
           .Where(u => u.FacilityId == FacilityId)
                                select um.MenuId).FirstOrDefaultAsync();
            try
            {
                string FacilityName = await (from um in _context.Facility
               .Where(u => u.FacilityId == FacilityId)
                                         select um.FacilityName).FirstOrDefaultAsync();

                
                var facility = await _facilityRepository.GetFacilityByID(FacilityId, LoginUserId, moduleId, menuId);
                await _eventLogService.LogEventAsync(2, "",moduleId, menuId, "View", $"viewed Facility {FacilityName}",LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = facility
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "Facility", "Search Facility By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateFacility(Facility facility)
        {
            try
            {

                // Check for existing facility by code and name
                bool isFacilityExistsInSameCompany = await _context.Facility
            .AnyAsync(x => x.IsDelete == false
                        && x.FacilityName == facility.FacilityName && x.FacilityCode==facility.FacilityCode
                        && x.CompanyId == facility.CompanyId);

                bool isFacilityNameExistsInSameCompany = await _context.Facility
            .AnyAsync(x => x.IsDelete == false
                        && x.FacilityName == facility.FacilityName 
                        && x.CompanyId == facility.CompanyId);

                bool isFacilityCodeExistsInSameCompany = await _context.Facility
            .AnyAsync(x => x.IsDelete == false
                        && x.FacilityCode == facility.FacilityCode
                        && x.CompanyId == facility.CompanyId);

                bool isFacilityCodeExists = await _context.Facility
            .AnyAsync(x => x.IsDelete == false
                        && x.FacilityCode == facility.FacilityCode);

                if (isFacilityExistsInSameCompany)
                {
                    return new Result
                    {
                        Message = "A facility with the same name already exists in this company.",
                        Status = Status.Success,
                        Data = null
                    };
                }

                if (isFacilityNameExistsInSameCompany)
                {
                    return new Result
                    {
                        Message = "A facilityname with already exists in this company.",
                        Status = Status.Success,
                        Data = null
                    };
                }

                if (isFacilityCodeExistsInSameCompany)
                {
                    return new Result
                    {
                        Message = "A facilitycode with already exists in this company.",
                        Status = Status.Success,
                        Data = null
                    };
                }

                if (isFacilityCodeExists)
                {
                    return new Result
                    {
                        Message = "A facilitycode with already exists.",
                        Status = Status.Success,
                        Data = null
                    };
                }

                var createdFacility = await _facilityRepository.CreateFacility(facility);
                
                // var UserId = facility.LoginUserId;


                //_context.Entry(facility).State = EntityState.Added;
                // _context.AddAuditLogs(eventId, UserId);
                //await _context.SaveChangesAsync();

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = facility
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(facility.ModuleId, facility.MenuId, "Facility", "Create facility", ex.Message, facility.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }  
        }

        public async Task<Result> UpdateFacility(Facility facility)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingFacility = await _context.Facility.FindAsync(facility.FacilityId);

                if (existingFacility == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                // Call the repository to update the facility and capture the modified entity
                var updatedFacility = await _facilityRepository.UpdateFacility(facility);
                //For Event Log
                
                if (updatedFacility == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = facility
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(facility.ModuleId, facility.MenuId, "UpdateFacility - Service",
                    ex.Message, ex.StackTrace, facility.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> DeleteFacility(long facilityId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            

            var existingFacility = await (from um in _context.Facility
                   .Where(u => u.FacilityId == facilityId)
                   .DefaultIfEmpty() select um).FirstOrDefaultAsync();
           // var existingFacility = await _facilityRepository.DeleteFacility(facilityId, LoginUserId,moduleId,menuId);
            if (existingFacility == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = facilityId.ToString()

                };
            }

            try
            {
                var originalValues = _context.Entry(existingFacility).OriginalValues.Clone();

                existingFacility.IsDelete = true;
                await _facilityRepository.DeleteFacility(facilityId,LoginUserId,moduleId,MenuId);
                long eventId = _eventLogService.LogEvent(2, "", moduleId, MenuId, "Delete", $"Deleted facility - {existingFacility.FacilityCode}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = facilityId.ToString()

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Facility", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadData(FacilityListParams facilityListParams, string downloadType = "Excel")
        {
            try
            {
                var records = await _facilityRepository.DownloadData(facilityListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == facilityListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == facilityListParams.HeaderFacility
                                     select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == facilityListParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 3
                                                            && !string.IsNullOrEmpty(lr.TableColumnMapping)
                                                            && pu.ScreenSection != "Search"
                                                      select new
                                                      {
                                                          lr.FieldEnglishLabel,
                                                          lr.TableColumnMapping,
                                                          IsShow = pu.IsShow ?? true // Convert nullable bool to non-nullable
                                                      })
                                 .Distinct()
                                 .ToListAsync();
                    var formattedMapping = labelResourceMapping
                    .Select(lr => (lr.TableColumnMapping, lr.FieldEnglishLabel, lr.IsShow))
                    .ToList();

                    if (downloadType.Equals("PDF", StringComparison.OrdinalIgnoreCase))
                    {
                        var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company,UserName, formattedMapping);
                        fileBytes = pdfFile.FileContents;
                        mimeType = PDFDownload.PdfMimeType;
                        fileExtension = "pdf";
                    }
                    else // Default to Excel
                    {
                        var excelFile = ExcelDownload.GenerateExcelFile(records, formattedMapping);
                        fileBytes = excelFile.FileContents;
                        mimeType = ExcelDownload.ExcelMimeType;
                        fileExtension = "xlsx";
                    }
                    await _eventLogService.LogEventAsync(facilityListParams.HeaderFacility, "", facilityListParams.ModuleId, facilityListParams.MenuId, "DownloadData", $"Facility List Downloaded as {downloadType}", facilityListParams.LoginUserId);
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.FileSuccess,
                        Data = new { fileBytes, mimeType, fileExtension }
                    };
                }
                else
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.NoRecord,
                        Data = null
                    };
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(facilityListParams.ModuleId, facilityListParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, facilityListParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> PageLoadData(long MenuId, long LoginUserId)
        {
            int moduleId = await (from um in _context.Menu
                      .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            try
            {
                //await _eventLogService.LogEventAsync(HeaderFacilityId, "", moduleId, (int)MenuId, "PageLoadData", "Searched for Page Load Data ", LoginUserId);

                var departmentList = await _facilityRepository.PageLoadData(LoginUserId, moduleId, (int)MenuId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = departmentList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, (int)MenuId, "Facility", "PageLoadData - Service", ex.Message, (int)LoginUserId);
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
