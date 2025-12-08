using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using Microsoft.AspNetCore.Http;

namespace WebAPI.Services.Implementation.MainMaster
{
    public class DesignationService : IDesignationService
    {
        private readonly AppDbContext _context;
        private readonly IDesignationRepo _designationRepository;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public DesignationService(AppDbContext context, IDesignationRepo designationRepository, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _designationRepository = designationRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        public async Task<Result> PageLoadDesignationData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            int moduleId = await (from um in _context.Menu
                      .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            try
            {
                await _eventLogService.LogEventAsync(HeaderFacilityId, "",moduleId, (int)MenuId, "PageLoadData", "Searched for Page Load Data ", LoginUserId);

                var designationList = await _designationRepository.PageLoadDesignationData(LoginUserId, moduleId, (int)MenuId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = designationList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, (int)MenuId, "Designation", "PageLoadDesignationData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetAllDesignations(DesignationListParams designationListParams)
        {
            try
            {
                var paginatedResponse = await _designationRepository.GetAllDesignations(designationListParams);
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
                await _errorLogService.LogErrorAsync(designationListParams.ModuleId, designationListParams.MenuId, "GetAllDesignations", ex.Message, ex.StackTrace, designationListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateDesignation(DesignationMaster designation)
        {
            try
            {
                

                // Check for existing Designation by code
                var existingDesignation = await _designationRepository.IsDesignationExists(designation);

                if (existingDesignation)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Success,
                        Data = designation.DesignationName
                    };
                }

                var createdDesignation = await _designationRepository.CreateDesignation(designation);

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = designation
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(designation.ModuleId, designation.MenuId, "Designation", "Create Designation", ex.Message, designation.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateDesignation(DesignationMaster designation)
        {
            try
            {
                var existingDesignation = await _context.DesignationMaster.FindAsync(designation.DesignationId);
                if (existingDesignation == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = designation
                    };
                }

                // Check for existing Designation by code
                bool isExistingDesignation = await _designationRepository.IsDesignationExists(designation);
                if (isExistingDesignation)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Success,
                        Data = designation.DesignationName
                    };
                }

                

                var updatedDesignation = await _designationRepository.UpdateDesignation(designation);
                if (updatedDesignation == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = designation
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(designation.ModuleId, designation.MenuId, "Update Designation", ex.Message, ex.StackTrace, designation.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteDesignation(int DesignationId,  long LoginUserId, long HeaderFacilityId, int MenuId)
        {
            var existingDesignation = await (from um in _context.DesignationMaster
                    .Where(u => u.DesignationId == DesignationId)
                    .DefaultIfEmpty()
                                          select um
            ).FirstOrDefaultAsync();

            if (existingDesignation == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = DesignationId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string designationName = await (from um in _context.DesignationMaster
               .Where(u => u.DesignationId == DesignationId)
                                             select um.DesignationName).FirstOrDefaultAsync();

                await _designationRepository.DeleteDesignation(DesignationId, LoginUserId, HeaderFacilityId, moduleId, MenuId);
                
                //_context.AddAuditLogs(eventId, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = DesignationId.ToString()

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Designation", "Delete", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetDesignationById(int DesignationId, long LoginUserId, long HeaderFacilityId, int MenuId)
        {
            var existingDesignation = await (from um in _context.DesignationMaster
           .Where(u => u.DesignationId == DesignationId)
           .DefaultIfEmpty()
                                          select um).FirstOrDefaultAsync();

            if (existingDesignation == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = DesignationId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string designationName = await (from um in _context.DesignationMaster
                .Where(u => u.DesignationId == DesignationId)
                                             select um.DesignationName).FirstOrDefaultAsync();

                var designationList = await _designationRepository.GetDesignationbyID(DesignationId, LoginUserId, HeaderFacilityId, moduleId, MenuId);
                
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = designationList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Designation", "Get Designation By Id - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadData(DesignationListParams designationListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(designationListParams.HeaderFacilityId, "",designationListParams.ModuleId, designationListParams.MenuId, "DownloadData", "Initiated Staff records download", designationListParams.LoginUserId);

                // Fetch query results
                var records = await _designationRepository.DownloadData(designationListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == designationListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == designationListParams.HeaderFacilityId
                                     select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == designationListParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 6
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
                        var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company, UserName, formattedMapping);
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
                // Log the error
                await _errorLogService.LogErrorAsync(designationListParams.ModuleId, designationListParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, designationListParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<(bool Success, List<DesignationMaster> Data, string ErrorMessage)> ImportExcel(IFormFile file)
        {
            var users = new List<DesignationMaster>();
            var errorMessages = new List<string>();
            var stagingRecords = new List<DesignationStaging>();
            var guid = Guid.NewGuid();
            int totalRecords = 0;
            int errorRecords = 0;

            if (file == null || file.Length == 0 || !file.FileName.EndsWith(".xlsx"))
            {
                return (false, null, Message.ExcelFormat);                
            }

            try
            {
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets[0]; // Read the first sheet
                        if (worksheet == null || worksheet.Dimension?.Rows <= 1)
                        {
                            return (false, null, Message.NoData);
                        }
                        var rowCount = worksheet.Dimension?.Rows ?? 0;

                        for (int row = 2; row <= rowCount; row++) // Assuming the first row is the header
                        {
                            var user = new DesignationStaging
                            {
                                DesignationName = worksheet.Cells[row, 1].Text,
                                FacilityId = long.TryParse(worksheet.Cells[row, 2].Text, out var facilityId) ? facilityId : (long?)null,
                                DepartmentName = worksheet.Cells[row, 3].Text,
                                Description = worksheet.Cells[row, 4].Text,
                            };

                            var errorMessage = string.Empty;

                            // Mandatory field checks
                            if (string.IsNullOrWhiteSpace(user.DesignationName))
                                errorMessage += "Designation Name is mandatory. ";

                            // Check for Designation name duplication
                            if (!string.IsNullOrEmpty(user.DepartmentName))
                            {
                                var isDuplicate = await _designationRepository.CheckDesignationNameDuplicationAsync(user.DesignationName);
                                if (isDuplicate)
                                {
                                    errorMessage += $"Designation Name '{user.DesignationName}' {Message.Exist}";
                                }
                            }

                            // Map the Facility name to its corresponding ID
                            var facilityCode = worksheet.Cells[row, 2].Text;
                            var facility = await _designationRepository.GetFacilityByCodeAsync(facilityCode);

                            if (facility == null)
                            {
                                errorMessage += $"Facility Code '{facilityCode}' not found. ";
                            }
                            else
                            {
                                user.FacilityId = facility.FacilityId;
                            }

                            //Department
                            if (facility == null)
                            {
                                errorMessage += $"Facility Code '{facilityCode}' not found. ";
                            }
                            else
                            {
                                var DepartmentId = worksheet.Cells[row, 3].Text;
                                var DepartmentIds = await _designationRepository.GetDepartmentByFacilityAsync(DepartmentId, facility.FacilityId);

                                if (DepartmentIds == null)
                                {
                                    errorMessage += $"Department Name '{DepartmentId}' not exists for the given Facility Code '{facilityCode}'. ";
                                }
                                else
                                {
                                    user.DepartmentId = DepartmentIds.DepartmentId;
                                }
                            }

                            if (!string.IsNullOrWhiteSpace(errorMessage))
                            {
                                errorMessages.Add($"Row {row}: {errorMessage}");
                                errorRecords++;
                            }

                            totalRecords++;

                            var stagingRecord = new DesignationStaging
                            {
                                GUID = guid,
                                FacilityId = user.FacilityId,
                                DepartmentId = user.DepartmentId,                                
                                DesignationName = user.DesignationName,
                                Description = user.Description,                               
                                CreatedBy = 1,
                                CreatedDate = System.DateTime.Now,
                                ModifiedBy = 1,
                                ModifiedDate = System.DateTime.Now,
                                FileName = file.FileName,
                                ErrorMessage = errorMessage
                            };

                            stagingRecords.Add(stagingRecord);
                        }
                    }
                }
                foreach (var record in stagingRecords)
                {
                    record.NoOfRecords = totalRecords;
                    record.NoOfErrorRecords = errorRecords;
                }

                // Insert the records into the staging table
                await _designationRepository.AddRangeToStagingAsync(stagingRecords);

                if (errorMessages.Any())
                {
                    return (false, null, string.Join(", ", errorMessages));
                    //return (false, null, string.Join(",", errorMessages.Select(e => $"\"{e}\"")));
                }

                var validUserMasters = stagingRecords
                    .Where(r => string.IsNullOrWhiteSpace(r.ErrorMessage))
                    .Select(r => new DesignationMaster
                    {                        
                        FacilityId = r.FacilityId,
                        DepartmentId = r.DepartmentId,
                        DesignationName = r.DesignationName,
                        Description = r.Description,
                        CreatedBy = 1,
                        CreatedDate = System.DateTime.Now,
                        ModifiedBy = 1,
                        ModifiedDate = System.DateTime.Now,
                        IsDelete = false
                    })
                    .ToList();

                await _designationRepository.AddRangeAsync(validUserMasters);

                return (true, validUserMasters,Message.Success);
            }
            catch (Exception ex)
            {
                return (false, null, $"{Message.ProcessingError}: {ex.Message}");
            }
        }
    }
}
