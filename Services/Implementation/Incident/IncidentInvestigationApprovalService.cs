using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Mail;
using System.Reflection;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using WebAPI.Services.Implementation.Common;

namespace WebAPI.Services.Implementation.Incident
{
    public class IncidentInvestigationApprovalService : IIncidentInvestigationApprovalService
    {
        private readonly IIncidentInvestigationApprovalRepo _IncidentInvestigationApprovalRepo;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public IncidentInvestigationApprovalService(AppDbContext context, IIncidentInvestigationApprovalRepo IncidentInvestigationApprovalRepo, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _IncidentInvestigationApprovalRepo = IncidentInvestigationApprovalRepo;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        public async Task<Result> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var loadList = await _IncidentInvestigationApprovalRepo.PageLoadData( ModuleId, (int)MenuId, (int)LoginUserId, HeaderFacilityId);                
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, (int)MenuId, "IncidentInvestigation", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentInvestigationApprovalPending(IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams)
        {
            try
            {

                await _eventLogService.LogEventAsync(incidentInvestigationApprovalListParams.HeaderFacilityId, "", incidentInvestigationApprovalListParams.ModuleId, incidentInvestigationApprovalListParams.MenuId, "GetIncidentInvestigationApprovalPending", "View the Get Incident Investigation Approval Pending", incidentInvestigationApprovalListParams.LoginUserId);

                var paginatedResponse = await _IncidentInvestigationApprovalRepo.GetIncidentInvestigationApprovalPending(incidentInvestigationApprovalListParams);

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
                await _errorLogService.LogErrorAsync(incidentInvestigationApprovalListParams.ModuleId, incidentInvestigationApprovalListParams.MenuId, "GetIncidentInvestigationApprovalPending - Service", ex.Message, ex.StackTrace, incidentInvestigationApprovalListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentInvestigationApprovalCompleted(IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams)
        {
            try
            {

                await _eventLogService.LogEventAsync(incidentInvestigationApprovalListParams.HeaderFacilityId, "", incidentInvestigationApprovalListParams.ModuleId, incidentInvestigationApprovalListParams.MenuId, "GetIncidentInvestigationApprovalCompleted", "View the Get Incident Investigation Approval Completed", incidentInvestigationApprovalListParams.LoginUserId);

                var paginatedResponse = await _IncidentInvestigationApprovalRepo.GetIncidentInvestigationApprovalCompleted(incidentInvestigationApprovalListParams);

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
                await _errorLogService.LogErrorAsync(incidentInvestigationApprovalListParams.ModuleId, incidentInvestigationApprovalListParams.MenuId, "GetIncidentInvestigationApprovalCompleted - Service", ex.Message, ex.StackTrace, incidentInvestigationApprovalListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _IncidentInvestigationApprovalRepo.GetIncidentDetailsById(IncidentId, LoginUserId, ModuleId, MenuId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get Incident By Incident No", $"Searched for Incident No -  {recordList.reportIncident.IncidentNo} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Incident By IncidentId", $"Search By Id - {IncidentId}", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentApprovalDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _IncidentInvestigationApprovalRepo.GetIncidentApprovalDetailsById(IncidentId, LoginUserId, ModuleId, MenuId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get Incident By Incident No", $"Searched for Incident No -  {recordList.incidentApproval.IncidentNo} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Incident By IncidentId", $"Search By Id - {IncidentId}", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentInvestigationApprovalDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _IncidentInvestigationApprovalRepo.GetIncidentInvestigationApprovalDetailsById(IncidentId, LoginUserId, ModuleId, MenuId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get IncidentInvestigationApproval Details By Id", $"Searched for Incident No -  {recordList.IncidentNumber} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get IncidentInvestigationApproval Details By Id", $"Search By Id - {IncidentId}", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentInvestigationDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _IncidentInvestigationApprovalRepo.GetIncidentInvestigationDetailsById(IncidentId, LoginUserId, ModuleId, MenuId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get Incident By Incident No", $"Searched for Incident No -  {recordList.Investigation.IncidentNo} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Incident By IncidentId", $"Search By Id - {IncidentId}", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateIncidentInvestigationApprovalAsync(long incidentId, long loginUserId, int moduleId, int menuId, string approverStatus, string approverRemarks)
        {
            try
            {
                var result = await _IncidentInvestigationApprovalRepo.UpdateIncidentInvestigationApprovalAsync(incidentId, loginUserId, moduleId, menuId, approverStatus, approverRemarks);

                if (result)
                {
                    return new Result
                    {
                        Message = Message.Update,
                        Status = Status.Success,
                        Data = Message.Success
                    };
                }

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    moduleId,
                    menuId,
                    "Service - UpdateIncidentInvestigationApproval",
                    ex.Message,
                    ex.StackTrace,
                    loginUserId
                );

                return new Result
                {
                    Message = "Error occurred while updating.",
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadInvestigationApprovalPending(IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentInvestigationApprovalListParams.HeaderFacilityId, "", incidentInvestigationApprovalListParams.ModuleId, incidentInvestigationApprovalListParams.MenuId, "DownloadData", "Initiated Incident Investigation Approval Pending download", incidentInvestigationApprovalListParams.LoginUserId);

                // Fetch query results
                var records = await _IncidentInvestigationApprovalRepo.DownloadInvestigationApprovalPending(incidentInvestigationApprovalListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentInvestigationApprovalListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from u in _context.UserMaster
                                     join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where u.UserId == incidentInvestigationApprovalListParams.LoginUserId
                                     select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;
                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 29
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
                await _errorLogService.LogErrorAsync(incidentInvestigationApprovalListParams.ModuleId, incidentInvestigationApprovalListParams.MenuId, "IncidentInvestigationApproval - Service", ex.Message, ex.StackTrace, incidentInvestigationApprovalListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadInvestigationApprovalCompleted(IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams, string downloadType = "Excel")
        {
            try
            {
                await _eventLogService.LogEventAsync(incidentInvestigationApprovalListParams.HeaderFacilityId, "", incidentInvestigationApprovalListParams.ModuleId, incidentInvestigationApprovalListParams.MenuId, "DownloadData", "Initiated IncidentInvestigationApprovalCompleted download", incidentInvestigationApprovalListParams.LoginUserId);

                var records = await _IncidentInvestigationApprovalRepo.DownloadInvestigationApprovalCompleted(incidentInvestigationApprovalListParams);

                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentInvestigationApprovalListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from u in _context.UserMaster
                                     join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where u.UserId == incidentInvestigationApprovalListParams.LoginUserId
                                     select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;
                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 29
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
                    else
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
                await _errorLogService.LogErrorAsync(incidentInvestigationApprovalListParams.ModuleId, incidentInvestigationApprovalListParams.MenuId, "IncidentInvestigationApproval - Service", ex.Message, ex.StackTrace, incidentInvestigationApprovalListParams.LoginUserId);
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
