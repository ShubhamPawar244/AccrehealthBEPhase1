using System.Linq;
using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Helpers.Common;

namespace WebAPI.Services.Implementation.Common
{
    
    public class AuditLogService : IAuditLogService
    {
        private readonly IAuditLogRepo _auditLogRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public AuditLogService(IAuditLogRepo auditLogRepo, AppDbContext context, IEventLogService eventLogService, IErrorLogService errorLogService)
        {
            _auditLogRepository = auditLogRepo;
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

                var moduleList = await _auditLogRepository.PageLoadData(LoginUserId, moduleId, (int)MenuId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = moduleList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, (int)MenuId, "Auditlog", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetAllEventLog(EventLogListParams eventLogListParams)
        {
            try
            {

                await _eventLogService.LogEventAsync(2, "",eventLogListParams.ModuleId, eventLogListParams.MenuId, "Get All Event Log", "Searched for All Event Log", eventLogListParams.LoginUserId);
                var paginatedResponse = await _auditLogRepository.GetAllEventLog(eventLogListParams);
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
                await _errorLogService.LogErrorAsync(eventLogListParams.ModuleId, eventLogListParams.MenuId, "GetAllEventLog", ex.Message, ex.StackTrace, eventLogListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetAuditLogById(long EventId, long LoginUserId)
        {

            var existingAuditLog = await (from al in _context.AuditLog
           .Where(u => u.EventId == EventId).DefaultIfEmpty()
                                          select al).FirstOrDefaultAsync();
            if (existingAuditLog == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from um in _context.AuditLog
           .Where(u => u.EventId == EventId)
                                  select (int)um.ModuleId).FirstOrDefaultAsync();

            int menuId = await (from um in _context.AuditLog
           .Where(u => u.EventId == EventId)
                                select (int)um.MenuId).FirstOrDefaultAsync();
            try
            {
                long FacilityId = await (from um in _context.AuditLog
               .Where(u => u.EventId == EventId)
                                             select (long)um.FacilityId).FirstOrDefaultAsync();


                var auditlog = await _auditLogRepository.GetAuditLogById(EventId, LoginUserId, moduleId, menuId);
                await _eventLogService.LogEventAsync(FacilityId, "", moduleId, menuId, "Get Auditlog By Id", $"Searched for auditlog", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = auditlog
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "AuditLog", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> DownloadData(EventLogListParams eventLogListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(eventLogListParams.HeaderFacility, "", eventLogListParams.ModuleId, eventLogListParams.MenuId, "DownloadData", "Initiated audit Log records download", eventLogListParams.LoginUserId);

                // Fetch query results
                var records = await _auditLogRepository.DownloadData(eventLogListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == eventLogListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == eventLogListParams.HeaderFacility
                                     select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == eventLogListParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 14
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
                await _errorLogService.LogErrorAsync(eventLogListParams.ModuleId, eventLogListParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, eventLogListParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetUserSessionLog(UserSessionLogListParams userSessionLogListParams)
        {
            try
            {                
                var paginatedResponse = await _auditLogRepository.GetUserSessionLog(userSessionLogListParams);
                                           
                    return new Result
                    {
                        Message = Message.Fetch,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };                

            }
            catch (Exception ex)
            {                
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
