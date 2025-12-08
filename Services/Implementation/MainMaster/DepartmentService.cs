using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.Common;

namespace WebAPI.Services.Implementation.MainMaster
{
    public class DepartmentService : IDepartmentService
    {
        private readonly AppDbContext _context;
        private readonly IDepartmentRepo _departmentRepository;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;
        private readonly IDepartmentGroupRepo _departmentGroupRepository;

        public DepartmentService(AppDbContext context, IDepartmentRepo departmentRepository, IErrorLogService errorLogService, IEventLogService eventLogService, IDepartmentGroupRepo departmentGroupRepository)
        {
            _context = context;
            _departmentRepository = departmentRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            _departmentGroupRepository = departmentGroupRepository;
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        #region Department
        public async Task<Result> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            int moduleId = await (from um in _context.Menu
                      .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            try
            {
                await _eventLogService.LogEventAsync(HeaderFacilityId, "", moduleId, (int)MenuId, "PageLoadData", "Searched for Page Load Data ", LoginUserId);

                var departmentList = await _departmentRepository.PageLoadData(LoginUserId, moduleId, (int)MenuId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = departmentList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, (int)MenuId, "Department", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetAllDepartments(DepartmentListParams departmentListParams)
        {
            try
            {
                var paginatedResponse = await _departmentRepository.GetAllDepartment(departmentListParams);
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
                await _errorLogService.LogErrorAsync(departmentListParams.ModuleId, departmentListParams.MenuId, "GetAllDepartment", ex.Message, ex.StackTrace, departmentListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateDepartment(DepartmentMaster department)
        {
            try
            {
                

                // Check for existing facility by code
                var existingDepartment = await _departmentRepository.IsDepartmentExists(department);

                if (existingDepartment)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Success,
                        Data = department.DepartmentName
                    };
                }


                var createdDepartment = await _departmentRepository.CreateDepartment(department);
                
                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = department
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(department.ModuleId, department.MenuId, "Department", "Create Department", ex.Message, department.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateDepartment(DepartmentMaster department)
        {
            try
            {
                var existingDepartment = await _context.DepartmentMaster.FindAsync(department.DepartmentId);
                if (existingDepartment == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                var checkExistingDepartment = await _departmentRepository.IsDepartmentExists(department);
                if (checkExistingDepartment)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Success,
                        Data = department.DepartmentName
                    };
                }

               
                var updatedDepartment = await _departmentRepository.UpdateDepartment(department);
                if (updatedDepartment == null)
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
                    Data = department
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(department.ModuleId, department.MenuId, "Update Department", ex.Message, ex.StackTrace, department.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteDepartment(int DepartmentId, long HeaderFacilityId, long LoginUserId, int MenuId)
        {
            var existingDepartment = await (from um in _context.DepartmentMaster
                    .Where(u => u.DepartmentId == DepartmentId)
                    .DefaultIfEmpty()
                                            select um
            ).FirstOrDefaultAsync();

            if (existingDepartment == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = DepartmentId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string departmentName = await (from um in _context.DepartmentMaster
               .Where(u => u.DepartmentId == DepartmentId)
                                               select um.DepartmentName).FirstOrDefaultAsync();

                await _departmentRepository.DeleteDepartment(DepartmentId, HeaderFacilityId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent((long)existingDepartment.FacilityId, "", moduleId, MenuId, "Delete", $"Deleted Department - {departmentName}", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = DepartmentId.ToString()

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Department", "Delete", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetDepartmentById(int DepartmentId, long HeaderFacilityId, long LoginUserId, int MenuId)
        {
            var existingDepartment = await (from um in _context.DepartmentMaster
           .Where(u => u.DepartmentId == DepartmentId)
           .DefaultIfEmpty()
                                            select um).FirstOrDefaultAsync();

            if (existingDepartment == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = DepartmentId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string departmentName = await (from um in _context.DepartmentMaster
                .Where(u => u.DepartmentId == DepartmentId)
                                               select um.DepartmentName).FirstOrDefaultAsync();

                var departmentList = await _departmentRepository.GetDepartmentbyID(DepartmentId, HeaderFacilityId, LoginUserId, moduleId, MenuId);
                _eventLogService.LogEvent(HeaderFacilityId, "", moduleId, MenuId, "Get Department By Id", $"Searched for Department - {departmentName} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = departmentList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Department", "Get Department By Id - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadData(DepartmentListParams departmentListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(departmentListParams.HeaderFacilityId, "", departmentListParams.ModuleId, departmentListParams.MenuId, "DownloadData", "Initiated Staff records download", departmentListParams.LoginUserId);



                // Fetch query results
                var records = await _departmentRepository.DownloadData(departmentListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == departmentListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == departmentListParams.HeaderFacilityId
                                     select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == departmentListParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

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
                await _errorLogService.LogErrorAsync(departmentListParams.ModuleId, departmentListParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, departmentListParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<(bool Success, List<DepartmentMaster> Data, string ErrorMessage)> ImportExcel(IFormFile file)
        {
            var users = new List<DepartmentMaster>();
            var errorMessages = new List<string>();
            var stagingRecords = new List<DepartmentStaging>();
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
                            var user = new DepartmentMaster
                            {
                                DepartmentName = worksheet.Cells[row, 1].Text,
                                FacilityId = long.TryParse(worksheet.Cells[row, 2].Text, out var facilityId) ? facilityId : (long?)null,
                                LocationId = int.TryParse(worksheet.Cells[row, 3].Text, out var locationId) ? locationId : (int?)null,
                                Description = worksheet.Cells[row, 4].Text,
                            };

                            var errorMessage = string.Empty;

                            // Mandatory field checks
                            if (string.IsNullOrWhiteSpace(user.DepartmentName))
                                errorMessage += "Department Name is mandatory. ";            

                            // Check for staff name duplication
                            if (!string.IsNullOrEmpty(user.DepartmentName))
                            {
                                var isDuplicate = await _departmentRepository.CheckDepartmentNameDuplicationAsync(user.DepartmentName);
                                if (isDuplicate)
                                {
                                    errorMessage += $"Department Name '{user.DepartmentName}'" + Message.Exist;
                                }
                            }                                                  

                            // Map the Facility name to its corresponding ID
                            var facilityCode = worksheet.Cells[row, 2].Text;
                            var facility = await _departmentRepository.GetFacilityByCodeAsync(facilityCode);

                            if (facility == null)
                            {
                                errorMessage += $"Facility Code '{facilityCode}' not found. ";
                            }
                            else
                            {
                                user.FacilityId = facility.FacilityId;
                            }

                            //Location
                            if (facility == null)
                            {
                                errorMessage += $"Facility Code '{facilityCode}' not found. ";
                            }
                            else
                            {
                                var LocationId = worksheet.Cells[row, 3].Text;
                                var LocationIds = await _departmentRepository.GetLocationByFacilityAsync(LocationId, facility.FacilityId);

                                if (LocationIds == null)
                                {
                                    errorMessage += $"Location '{LocationId}' does not exists for the given Facility Code '{facilityCode}'. ";
                                }
                                else
                                {
                                    user.LocationId = LocationIds.LocationId;
                                }
                            }

                            if (!string.IsNullOrWhiteSpace(errorMessage))
                            {
                                errorMessages.Add($"Row {row}: {errorMessage}");
                                errorRecords++;
                            }

                            totalRecords++;

                            var stagingRecord = new DepartmentStaging
                            {
                                GUID = guid,
                                DepartmentName = user.DepartmentName,
                                FacilityId = user.FacilityId,
                                LocationId = user.LocationId,
                                Description = user.Description,                                         
                                FileName = file.FileName,
                                CreatedBy = 1,
                                CreatedDate = System.DateTime.Now,
                                ModifiedBy = 1,
                                ModifiedDate = System.DateTime.Now,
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
                await _departmentRepository.AddRangeToStagingAsync(stagingRecords);

                if (errorMessages.Any())
                {
                    return (false, null, string.Join(", ", errorMessages));
                }

                var validUserMasters = stagingRecords
                    .Where(r => string.IsNullOrWhiteSpace(r.ErrorMessage))
                    .Select(r => new DepartmentMaster
                    {
                        DepartmentName = r.DepartmentName,
                        FacilityId = r.FacilityId,
                        LocationId = r.LocationId,
                        Description = r.Description,                     
                        CreatedBy = 1,
                        CreatedDate = System.DateTime.Now,                        
                        ModifiedBy = 1,
                        ModifiedDate = System.DateTime.Now,
                        IsDelete = false
                    })
                    .ToList();

                await _departmentRepository.AddRangeAsync(validUserMasters);

                return (true, validUserMasters, Message.Success);
            }
            catch (Exception ex)
            {
                return (false, null, $"{Message.ProcessingError}: {ex.Message}");
            }
        }
        #endregion

        #region Department Grouping
        public async Task<Result> GetAllDepartmentGroups(DepartmentGroupListParams departmentGroupListParams)
        {
            try
            {
                var paginatedResponse = await _departmentGroupRepository.GetAllDepartmentGroups(departmentGroupListParams);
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
                await _errorLogService.LogErrorAsync(departmentGroupListParams.ModuleId, departmentGroupListParams.MenuId, "GetAllDepartmentGroups", ex.Message, ex.StackTrace, departmentGroupListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

public async Task<Result> GetAllDepartmentGroupSearch(DepartmentGroupListParams departmentGroupListParams)
        {
            try
            {
                var paginatedResponse = await _departmentGroupRepository.GetAllDepartmentGroupSearch(departmentGroupListParams);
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
                await _errorLogService.LogErrorAsync(departmentGroupListParams.ModuleId, departmentGroupListParams.MenuId, "GetAllDepartmentGroups", ex.Message, ex.StackTrace, departmentGroupListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateDepartmentGroup(DepartmentGroup departmentGroup)
        {
            try
            {
                long eventId = _eventLogService.LogEvent(departmentGroup.HeaderFacility, "", departmentGroup.ModuleId, departmentGroup.MenuId, "Create", $"Created Department Group: {departmentGroup.DepartmentGroupName}", departmentGroup.LoginUserId);

                // Check for existing Department Group by code
                var existingDepartmentGroup = await _departmentGroupRepository.IsDepartmentGroupExists(departmentGroup);

                if (existingDepartmentGroup)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Success,
                        Data = departmentGroup.DepartmentGroupName
                    };
                }

                var createdDepartmentGroup = await _departmentGroupRepository.CreateDepartmentGroup(departmentGroup);

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = departmentGroup
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(departmentGroup.ModuleId, departmentGroup.MenuId, "Department Group", "Create Department Group", ex.Message, departmentGroup.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateDepartmentGroup(DepartmentGroup departmentGroup)
        {
            try
            {
                var existingDepartmentGroup = await _context.DepartmentGroup.FindAsync(departmentGroup.DepartmentGroupId);
                if (existingDepartmentGroup == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = departmentGroup
                    };
                }

                // Check for existing Department Group by code
                bool isExistingDepartmentGroup = await _departmentGroupRepository.IsDepartmentGroupExists(departmentGroup);
                if (isExistingDepartmentGroup)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Success,
                        Data = departmentGroup.DepartmentGroupName
                    };
                }

                // Log the update event
                long eventId = _eventLogService.LogEvent(departmentGroup.HeaderFacility, "", departmentGroup.ModuleId, departmentGroup.MenuId, "Update", $"Updated Department Group: {departmentGroup.DepartmentGroupName}", departmentGroup.LoginUserId);

                var updatedDepartmentGroup = await _departmentGroupRepository.UpdateDepartmentGroup(departmentGroup);
                if (updatedDepartmentGroup == null)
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
                    Data = departmentGroup
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(departmentGroup.ModuleId, departmentGroup.MenuId, "Update Department Group", ex.Message, ex.StackTrace, departmentGroup.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteDepartmentGroup(int DepartmentGroupId, long LoginUserId, int MenuId)
        {
            var existingDepartmentGroup = await (from um in _context.DepartmentGroup
                    .Where(u => u.DepartmentGroupId == DepartmentGroupId)
                    .DefaultIfEmpty()
                                                 select um
            ).FirstOrDefaultAsync();

            if (existingDepartmentGroup == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = DepartmentGroupId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string departmentGroupName = await (from um in _context.DepartmentGroup
               .Where(u => u.DepartmentGroupId == DepartmentGroupId)
                                                    select um.DepartmentGroupName).FirstOrDefaultAsync();

                await _departmentGroupRepository.DeleteDepartmentGroup(DepartmentGroupId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent((long)existingDepartmentGroup.FacilityId, "", moduleId, MenuId, "Delete", $"Deleted Department Group - {departmentGroupName}", (int)LoginUserId);
                //_context.AddAuditLogs(eventId, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = DepartmentGroupId.ToString()

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Department Group", "Delete", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetDepartmentGroupById(int DepartmentGroupId, long LoginUserId, int MenuId)
        {
            var existingDepartmentGroup = await (from um in _context.DepartmentGroup
           .Where(u => u.DepartmentGroupId == DepartmentGroupId)
           .DefaultIfEmpty()
                                                 select um).FirstOrDefaultAsync();

            if (existingDepartmentGroup == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = DepartmentGroupId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string departmentGroupName = await (from um in _context.DepartmentGroup
                .Where(u => u.DepartmentGroupId == DepartmentGroupId)
                                                    select um.DepartmentGroupName).FirstOrDefaultAsync();

                var departmentGroupList = await _departmentGroupRepository.GetDepartmentGroupbyID(DepartmentGroupId, LoginUserId, moduleId, MenuId);
                await _eventLogService.LogEventAsync((long)existingDepartmentGroup.FacilityId, "", moduleId, MenuId, "Get Department Group By Id", $"Searched for Department Group - {departmentGroupName} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = departmentGroupList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Department Group", "Get Department Group By Id - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion
    }
}
