using System.Reflection;
using System;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using System.Linq;
using WebAPI.Helpers.Common;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Dynamic;

namespace WebAPI.Services.Implementation.Incident
{
    public class IncidentDashboardService : IIncidentDashboardService
    {
        private readonly IIncidentDashboardRepo _incidentDashboardRepo;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public IncidentDashboardService(AppDbContext context, IIncidentDashboardRepo incidentDashboardRepo, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _incidentDashboardRepo = incidentDashboardRepo;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }
        public async Task<Result> PageLoadActionData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {


                var loadList = await _incidentDashboardRepo.PageLoadActionData(ModuleId, (int)MenuId, (int)LoginUserId, HeaderFacilityId);
                await _eventLogService.LogEventAsync(HeaderFacilityId, "", ModuleId, (int)MenuId, "PageLoadData", "Dashboard Filter Page Load", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, (int)MenuId, "IncidentDashboardFilter", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadDashboardFilterReports(IncidentDashboardReportParams incidentDashboardReportParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentDashboardReportParams.HeaderFacility, "", incidentDashboardReportParams.ModuleId, incidentDashboardReportParams.MenuId, "DownloadData", "Initiated Incident Dashboard Pending records download", incidentDashboardReportParams.LoginUserId);

                incidentDashboardReportParams.PageSize = int.MaxValue;
                incidentDashboardReportParams.PageIndex = 1;

                // Fetch query results
                var recordsResponse = await _incidentDashboardRepo.GetIncidentDetails(incidentDashboardReportParams);
                var records = recordsResponse.Records
                                 .Select(dict => {
                                     IDictionary<string, object> expando = new ExpandoObject();
                                     foreach (var kvp in dict)
                                     {
                                         expando[kvp.Key] = kvp.Value;
                                     }
                                     return (dynamic)expando;
                                 }).ToList();

                if (!records.Any())
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.NoRecord,
                        Data = null
                    };
                }

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentDashboardReportParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from u in _context.UserMaster
                                     join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where u.UserId == incidentDashboardReportParams.LoginUserId
                                     select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;
                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 34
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
                        var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company, Company.UserName, formattedMapping);
                        fileBytes = pdfFile.FileContents;
                        mimeType = PDFDownload.PdfMimeType;
                        fileExtension = "pdf";
                    }
                    else // Default to Excel
                    {
                        var excelFile = ExcelDownload.GenerateDashboardExcelFile(records);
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
                await _errorLogService.LogErrorAsync(incidentDashboardReportParams.ModuleId, incidentDashboardReportParams.MenuId, "DownloadDataApprovalPendingActions - Service", ex.Message, ex.StackTrace, incidentDashboardReportParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }

            throw new NotImplementedException();
        }

        async Task<Result> IIncidentDashboardService.GenerateIncidentDashBoardFilterReport(IncidentDashboardReportParams IncidentDashboardReportParams)
        {
            try
            {
                var loadList = await _incidentDashboardRepo.GenerateIncidentDashBoardFilterReport(IncidentDashboardReportParams);
                await _eventLogService.LogEventAsync(IncidentDashboardReportParams.HeaderFacility, "", IncidentDashboardReportParams.ModuleId, IncidentDashboardReportParams.MenuId, "GenerateIncidentDashBoardFilterReport", "Generate Dashboard Filter Report", IncidentDashboardReportParams.LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(IncidentDashboardReportParams.ModuleId, IncidentDashboardReportParams.MenuId, "DashboardFilter", "GenerateIncidentDashBoardFilterReport - Service", ex.Message, IncidentDashboardReportParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        async Task<Result> IIncidentDashboardService.GetIncidentDetails(IncidentDashboardReportParams IncidentDashboardReportParams)
        {
            try
            {
                var loadList = await _incidentDashboardRepo.GetIncidentDetails(IncidentDashboardReportParams);
                await _eventLogService.LogEventAsync(IncidentDashboardReportParams.HeaderFacility, "", IncidentDashboardReportParams.ModuleId, IncidentDashboardReportParams.MenuId, "GetIncidentDetails", "Get Incident Dashboard Filter Report", IncidentDashboardReportParams.LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(IncidentDashboardReportParams.ModuleId, IncidentDashboardReportParams.MenuId, "DashboardFilter", "GetIncidentDetails - Service", ex.Message, IncidentDashboardReportParams.LoginUserId);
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
