using System.Linq;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models.MainMaster;
using WebAPI.Helpers.Common;

namespace WebAPI.Services.Implementation.MainMaster
{
    public class MailLogService : IMailLogService
    {
        private readonly IMailLogRepo _mailLogRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public MailLogService(IMailLogRepo mailLogRepo, AppDbContext context, IEventLogService eventLogService, IErrorLogService errorLogService)
        {
            _mailLogRepository = mailLogRepo;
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

                var moduleList = await _mailLogRepository.PageLoadData(LoginUserId, moduleId, (int)MenuId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = moduleList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, (int)MenuId, "MailLog", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetAllMailLog(MailLogListParams mailLogListParams)
        {
            try
            {

                await _eventLogService.LogEventAsync(0, "",mailLogListParams.ModuleId, mailLogListParams.MenuId, "Get All Mail Log", "Searched for All Mail Log", mailLogListParams.LoginUserId);
                var paginatedResponse = await _mailLogRepository.GetAllMailLog(mailLogListParams);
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
                await _errorLogService.LogErrorAsync(mailLogListParams.ModuleId, mailLogListParams.MenuId, "GetAllMailLog", ex.Message, ex.StackTrace, mailLogListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadData(MailLogListParams mailLogListParams)
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(1, "", mailLogListParams.ModuleId, mailLogListParams.MenuId, "DownloadData", "Initiated Mail Log records download", mailLogListParams.LoginUserId);

                // Fetch query results
                var records = await _mailLogRepository.DownloadData(mailLogListParams);

                if (records.Count > 0)
                {
                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 15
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

                    // Generate the Excel file
                    var excelFile = ExcelDownload.GenerateExcelFile(records, formattedMapping);

                    // Convert FileContentResult to byte array
                    var fileBytes = excelFile.FileContents;

                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.FileSuccess,
                        Data = fileBytes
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
                await _errorLogService.LogErrorAsync(mailLogListParams.ModuleId, mailLogListParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, mailLogListParams.LoginUserId);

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
