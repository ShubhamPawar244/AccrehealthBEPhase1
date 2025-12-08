using System.Reflection;
using System;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models.MainMaster;
using DocumentFormat.OpenXml.ExtendedProperties;
using WebAPI.Helpers.Common;

namespace WebAPI.Services.Implementation.Incident
{
    public class IncidentCustomReportService : IIncidentCustomReportService
    {
        private readonly IIncidentCustomReportRepo _incidentCustomReportRepo;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public IncidentCustomReportService(AppDbContext context, IIncidentCustomReportRepo incidentCustomReportRepo, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _incidentCustomReportRepo = incidentCustomReportRepo;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        public async Task<Result> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var staffName = await _context.UserMaster.Where(u => u.UserId == LoginUserId).Select(u => u.UserName).FirstOrDefaultAsync();

                var loadList = await _incidentCustomReportRepo.PageLoadData( ModuleId, (int)MenuId, (int)LoginUserId, HeaderFacilityId);
                 await _eventLogService.LogEventAsync(HeaderFacilityId, "", ModuleId, (int)MenuId, "Custom Report", "Custom Report Screen viewed by - "+ staffName, LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, (int)MenuId, "IncidentCustomReport", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateReportName(CustomReportBuilder customReportBuilder)
        {
            try
            {
                
                bool isRecordExists = await _context.CustomReportBuilder
                    .AnyAsync(x => x.IsDelete == false && x.ReportUserId == customReportBuilder.ReportUserId && x.ReportName == customReportBuilder.ReportName);
                if (isRecordExists)
                {
                    return new Result
                    {
                        Message = "Report Name already exists.",
                        Status = Status.Success,
                        Data = null
                    };
                }
                var CreateReport = await _incidentCustomReportRepo.CreateReportName(customReportBuilder);
                long eventId = _eventLogService.LogEvent((long)customReportBuilder.FacilityId, "", customReportBuilder.ModuleId, customReportBuilder.MenuId, "Create", $"Created Report Name : {customReportBuilder.ReportName}", customReportBuilder.LoginUserId);
                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = CreateReport
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(customReportBuilder.ModuleId, customReportBuilder.MenuId, "Custom Report", "Create Custom Report Name", ex.Message, customReportBuilder.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetReportDetails(CustomReportBuilderParams customReportBuilderParams)
        {
            try
            {

                var CreateReport = await _incidentCustomReportRepo.GetReportDetails(customReportBuilderParams);
                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = CreateReport
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(customReportBuilderParams.ModuleId, customReportBuilderParams.MenuId, "Custom Report", "Get Report Details", ex.Message, customReportBuilderParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> SubmitReportFields(CustomReportBuilderDetailSubmit customReportBuilderDetailSubmit)
        {
            try
            {
               
                bool insertStatus = await _incidentCustomReportRepo.SubmitReportFields(customReportBuilderDetailSubmit);
                if (insertStatus)
                {
                    var reportName = await _context.CustomReportBuilder.Where(x => x.IsDelete == false && x.BuilderId == customReportBuilderDetailSubmit.BuilderId).Select(x => x.ReportName).FirstOrDefaultAsync();
                    long eventId = _eventLogService.LogEvent((long)customReportBuilderDetailSubmit.FacilityId, "", customReportBuilderDetailSubmit.ModuleId, customReportBuilderDetailSubmit.PageMenuId, "Create", $"Custom Report Fields submitted for : {reportName}", customReportBuilderDetailSubmit.LoginUserId);
                    return new Result
                    {
                        Message = Message.Add,
                        Status = Status.Success,
                        Data = null
                    };
                }
                else
                {
                    return new Result
                    {
                        Message = Message.Failure,
                        Status = Status.Failure,
                        Data = null
                    };
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(customReportBuilderDetailSubmit.ModuleId, customReportBuilderDetailSubmit.PageMenuId, "Custom Report", "Create Custom Report Name", ex.Message, customReportBuilderDetailSubmit.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GenerateExcelReport(CustomReportGenerateParams customReportGenerateParams)
        {
            try
            {
                // Log the event
                string reportName = await _context.CustomReportBuilder.Where(c => c.BuilderId == customReportGenerateParams.BuilderId).Select(c => c.ReportName).FirstOrDefaultAsync();
                await _eventLogService.LogEventAsync(customReportGenerateParams.HeaderFacility, "", customReportGenerateParams.ModuleId, customReportGenerateParams.MenuId, "Custom Report Download", "Initiated Custom Report Excel Download for - "+ reportName, customReportGenerateParams.LoginUserId);

                // Fetch query results
                var records = await _incidentCustomReportRepo.GenerateExcelReport(customReportGenerateParams);
                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 25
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

                        var excelFile = ExcelDownload.GenerateExcelFile(records, formattedMapping);
                        fileBytes = excelFile.FileContents;
                        mimeType = ExcelDownload.ExcelMimeType;
                        fileExtension = "xlsx";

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
                await _errorLogService.LogErrorAsync(customReportGenerateParams.ModuleId, customReportGenerateParams.MenuId, "Custom Report Download - Service", ex.Message, ex.StackTrace, customReportGenerateParams.LoginUserId);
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
