using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Models.MainMaster;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using WebAPI.Helpers.Common;

namespace WebAPI.Services.Implementation.MainMaster
{
    public class UserAssignmentService : IUserAssignmentService
    {
        private readonly IUserAssignmentRepo _userAssignmentRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public UserAssignmentService(IUserAssignmentRepo userAssignmentRepo, AppDbContext context, IEventLogService eventLogService, IErrorLogService errorLogService)
        {
            _userAssignmentRepository = userAssignmentRepo;
            _context = context;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        public async Task<Result> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            int moduleId = await (from um in _context.Menu
                      .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            try
            {
                //await _eventLogService.LogEventAsync(0, "",moduleId, (int)MenuId, "PageLoadData", "Searched for Page Load Data ", LoginUserId.ToString());

                var staffList = await _userAssignmentRepository.PageLoadData(LoginUserId, moduleId, (int)MenuId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = staffList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, (int)MenuId, "UserAssignment", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> GetAllUserAssignment(UserAssignmentListParams userAssignmentListParams)
        {
            try
            {

                await _eventLogService.LogEventAsync(2, "",userAssignmentListParams.ModuleId, userAssignmentListParams.MenuId, "GetAllUserAssignment", "Viewed the UserAssignment Master screen", userAssignmentListParams.LoginUserId);
                var paginatedResponse = await _userAssignmentRepository.GetAllUserAssignment(userAssignmentListParams);
                var responseMessage = "";
                if (paginatedResponse.TotalRecords == 0)
                {
                    responseMessage = Message.NoRecord;
                }
                else
                {
                    responseMessage = Message.Fetch;
                }
                return new Result
                {
                    Status = Status.Success,
                    Message = responseMessage,
                    Data = paginatedResponse
                };


            }
            catch (Exception ex)
            {
                // Log the error
                await _errorLogService.LogErrorAsync(userAssignmentListParams.ModuleId, userAssignmentListParams.MenuId, "GetAllUserAssignmnet", ex.Message, ex.StackTrace, userAssignmentListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetUserAssignmentById(long UserId, long LoginUserId, int MenuId)
        {
            var existingUser = await (from um in _context.UserAssignment
           .Where(u => u.UserId == UserId)
           .DefaultIfEmpty()
            select um).ToListAsync();

            if (existingUser == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = UserId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
             select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                
                var userassignmentList = await _userAssignmentRepository.GetUserAssignmentByID(UserId, LoginUserId, moduleId, MenuId);
                await _eventLogService.LogEventAsync(2, "",moduleId, MenuId, "Get User Assignent By Id", $"Searched for User Assignent", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = userassignmentList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Staff", "Get By Staff Id - Service", ex.Message, LoginUserId);
                return new Result
                {
                    Message = "An error occurred while Retrive Staff",
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateUserAssignment(UpdateUserAssignment request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                foreach (var role in request.RoleList)
                {
                    var existingUserAssignment = await _userAssignmentRepository.GetUserAssignmentByUserAndRoleAsync(request.UserId, role.RoleId);

                    if (existingUserAssignment == null)
                    {
                        // Create a new record
                        var newUserAssignment = new MM_UserAssignment
                        {
                            UserId = request.UserId,
                            RoleId = role.RoleId,
                            //DefaultFacilityId = request.DefaultFacilityId,
                            AdditionalFacilityId = role.AdditionalFacilityId,
                            IsDelete = role.IsDelete,
                            CreatedBy = request.LoginUserId,
                            ModifiedBy = request.LoginUserId,
                            CreatedDate = DateTime.Now,
                            ModifiedDate = DateTime.Now,
                            ScreenName = "User Assignment"
                        };

                        await _userAssignmentRepository.AddUserAssignmentAsync(newUserAssignment);
                        await _userAssignmentRepository.SaveChangesAsync();

                        // Log the creation event
                        long eventId = _eventLogService.LogEvent(2, "",request.ModuleId, request.MenuId, "Create", $"Created User Assignment: {newUserAssignment.UserId}", request.LoginUserId);

                        //_context.AddAuditLogs(eventId, request.ModuleId, request.MenuId, request.LoginUserId, null, newUserAssignment);
                    }
                    else
                    {
                        // Update the existing record
                        existingUserAssignment.DefaultFacilityId = existingUserAssignment.DefaultFacilityId;
                        existingUserAssignment.AdditionalFacilityId = role.AdditionalFacilityId;
                        existingUserAssignment.IsDelete = role.IsDelete;
                        existingUserAssignment.ModifiedBy = request.LoginUserId;
                        existingUserAssignment.ModifiedDate = DateTime.Now;

                        await _userAssignmentRepository.UpdateUserAssignmentAsync(existingUserAssignment);
                        await _userAssignmentRepository.SaveChangesAsync();

                        // Log the update event
                        long eventId = _eventLogService.LogEvent(2, "",request.ModuleId, request.MenuId, "Update", $"Updated User Assignment: {existingUserAssignment.UserId}", request.LoginUserId);

                        //_context.AddAuditLogs(eventId, request.ModuleId, request.MenuId, request.LoginUserId, existingUserAssignment, existingUserAssignment);
                    }
                }

                await transaction.CommitAsync();

                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = request
                };
            }
            catch (Exception ex)
            {
                // Rollback transaction on exception
                await transaction.RollbackAsync();

                // Log the error
                await _errorLogService.LogErrorAsync(request.ModuleId, request.MenuId, "Update User Assignment", ex.Message, ex.StackTrace, request.LoginUserId);

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> DownloadData(UserAssignmentListParams userAssignmentListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(1, "", userAssignmentListParams.ModuleId, userAssignmentListParams.MenuId, "DownloadData", "Initiated Userassignment records download", userAssignmentListParams.LoginUserId);

                // Fetch query results
                var records = await _userAssignmentRepository.DownloadData(userAssignmentListParams);
                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == userAssignmentListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == userAssignmentListParams.HeaderFacility
                                     select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == userAssignmentListParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 10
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
                await _errorLogService.LogErrorAsync(userAssignmentListParams.ModuleId, userAssignmentListParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, userAssignmentListParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

    }
}
