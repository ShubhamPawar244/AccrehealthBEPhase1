using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using WebAPI.Models.Incident;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WebAPI.Helpers.Common;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Services.Implementation.Incident
{
    public class IncidentApprovalService : IIncidentApprovalService
    {
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;
        private readonly IIncidentApprovalRepo _incidentApprovalRepository;
        private readonly IReportIncidentRepo _reportIncidentRepository;
        public IncidentApprovalService(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService, IIncidentApprovalRepo incidentApprovalRepository,IReportIncidentRepo reportIncidentRepository)
        {
            _context = context;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            _incidentApprovalRepository = incidentApprovalRepository;
            _reportIncidentRepository = reportIncidentRepository;
        }

        #region Listing
        public async Task<Result> GetIncidentApprovalPageLoad(int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId)
        {
            try
            {
                var loadList = await _incidentApprovalRepository.IncidentApprovalPageLoadData(ModuleId, MenuId, LoginUserId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Incident Approval Page Load", "GetIncidentApprovalPageLoad - Service", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetApprovalPending(IncidentApprovalListParams incidentApprovalListParams)
        {
            try
            {
                await _eventLogService.LogEventAsync(incidentApprovalListParams.HeaderFacilityId, "", incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "Get Approval Pending", "Viewed the Incident Approval Screen", incidentApprovalListParams.LoginUserId);


                var paginatedResponse = await _incidentApprovalRepository.GetApprovalPending(incidentApprovalListParams);
                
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
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "GetApprovalPending - Service", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetApprovalCompleted(IncidentApprovalListParams incidentApprovalListParams)
        {
            try
            {
                await _eventLogService.LogEventAsync(incidentApprovalListParams.HeaderFacilityId, "", incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "Get Approval Completed", "Viewed the Incident Approval Screen", incidentApprovalListParams.LoginUserId);


                var paginatedResponse = await _incidentApprovalRepository.GetApprovalCompleted(incidentApprovalListParams);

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
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "GetApprovalCompleted - Service", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetApprovalRejected(IncidentApprovalListParams incidentApprovalListParams)
        {
            try
            {
                await _eventLogService.LogEventAsync(incidentApprovalListParams.HeaderFacilityId, "", incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "Get Approval Rejected", "Viewed the Incident Approval Screen", incidentApprovalListParams.LoginUserId);


                var paginatedResponse = await _incidentApprovalRepository.GetApprovalRejected(incidentApprovalListParams);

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
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "GetApprovalRejected - Service", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadDataIncidentApprovalPending(IncidentApprovalListParams incidentApprovalListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentApprovalListParams.HeaderFacilityId, "", incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "DownloadData", "Initiated Incident Approval Pending records download", incidentApprovalListParams.LoginUserId);



                // Fetch query results
                var records = await _incidentApprovalRepository.DownloadDataIncidentApprovalPending(incidentApprovalListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentApprovalListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from u in _context.UserMaster
                                     join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where u.UserId == incidentApprovalListParams.LoginUserId
                                     select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 26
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
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "DownloadDataIncidentApprovalPending - Service", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }
        public async Task<Result> DownloadDataIncidentApprovalCompleted(IncidentApprovalListParams incidentApprovalListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentApprovalListParams.HeaderFacilityId, "", incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "DownloadData", "Initiated Incident Approval Completed records download", incidentApprovalListParams.LoginUserId);



                // Fetch query results
                var records = await _incidentApprovalRepository.DownloadDataIncidentApprovalCompleted(incidentApprovalListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentApprovalListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from u in _context.UserMaster
                                     join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where u.UserId == incidentApprovalListParams.LoginUserId
                                     select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 26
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
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "DownloadDataIncidentApprovalCompleted - Service", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadDataIncidentApprovalRejected(IncidentApprovalListParams incidentApprovalListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentApprovalListParams.HeaderFacilityId, "", incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "DownloadData", "Initiated Incident Approval Rejected records download", incidentApprovalListParams.LoginUserId);



                // Fetch query results
                var records = await _incidentApprovalRepository.DownloadDataIncidentApprovalRejected(incidentApprovalListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentApprovalListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from u in _context.UserMaster
                                     join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where u.UserId == incidentApprovalListParams.LoginUserId
                                     select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 26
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
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "DownloadDataIncidentApprovalRejected - Service", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }
        #endregion

        #region Detail
        public async Task<Result> GetIncidentById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _reportIncidentRepository.GetIncidentById(IncidentId, LoginUserId, ModuleId, MenuId, false);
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

        public async Task<Result> GetIncidentApprovalEntryData(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _incidentApprovalRepository.GetIncidentApprovalEntryData(IncidentId, ModuleId, MenuId, LoginUserId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get Incident Approval Entry Data", $"Searched for Incident No -  {recordList.IncidentNo} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Incident Approval Entry Data", $"Search By Id - {IncidentId}", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentCategoryList(IncidentCategoryParams incidentCategoryParams)
        {
            try
            {
                await _eventLogService.LogEventAsync(incidentCategoryParams.HeaderFacilityId, "", incidentCategoryParams.ModuleId, incidentCategoryParams.MenuId, "Get Incident Category List", "Viewed the Incident Approval Screen", incidentCategoryParams.LoginUserId);


                var paginatedResponse = await _incidentApprovalRepository.GetIncidentCategoryList(incidentCategoryParams);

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
                await _errorLogService.LogErrorAsync(incidentCategoryParams.ModuleId, incidentCategoryParams.MenuId, "GetIncidentCategoryList - Service", ex.Message, ex.StackTrace, incidentCategoryParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion

        #region Merge Incident
        public async Task<Result> MergeIncidentData(MergeIncidentSave mergeIncidentSave)
        {
            Result result=new Result();
            try
            {
                var createdRecord = await _incidentApprovalRepository.MergeIncidentData(mergeIncidentSave);

                long eventId = _eventLogService.LogEvent(mergeIncidentSave.FacilityId, createdRecord.IncidentNo, mergeIncidentSave.ModuleId, mergeIncidentSave.MenuId, "Merge", $"Incident Merge : {createdRecord.IncidentNo}", mergeIncidentSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Success,
                    Message = Message.Merge,
                    Data = mergeIncidentSave
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mergeIncidentSave.ModuleId, mergeIncidentSave.MenuId, "Merge Incident Data - Service", "Incident Merge", ex.Message, mergeIncidentSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = mergeIncidentSave
                };
            }

            return result;
        }
        #endregion

        #region Request More Information
        public async Task<Result> RequestMoreInformationIncident(RequestIncidentSave requestIncidentSave)
        {
            Result result = new Result();
            try
            {
                var createdRecord = await _incidentApprovalRepository.RequestMoreInformationIncident(requestIncidentSave);

                long eventId = _eventLogService.LogEvent(requestIncidentSave.FacilityId, createdRecord.IncidentNo, requestIncidentSave.ModuleId, requestIncidentSave.MenuId, "Request More Information", $"Requested Incident Number : {createdRecord.IncidentNo}", requestIncidentSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Success,
                    Message = Message.Success,
                    Data = requestIncidentSave
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(requestIncidentSave.ModuleId, requestIncidentSave.MenuId, "Request More Information Incident - Service", "Request More Information", ex.Message, requestIncidentSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = requestIncidentSave
                };
            }

            return result;
        }
        #endregion

        #region Skip Investigation
        public async Task<Result> SkipInvestigation(SkipIncidentSave skipIncidentSave)
        {
            Result result = new Result();
            try
            {
                var createdRecord = await _incidentApprovalRepository.SkipInvestigation(skipIncidentSave);

                long eventId = _eventLogService.LogEvent(skipIncidentSave.FacilityId, createdRecord.IncidentNo, skipIncidentSave.ModuleId, skipIncidentSave.MenuId, "Skip", $"Skip Investigation : {createdRecord.IncidentNo}", skipIncidentSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Success,
                    Message = Message.Skip,
                    Data = skipIncidentSave
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(skipIncidentSave.ModuleId, skipIncidentSave.MenuId, "Skip Investigation - Service", "Skip Investigation", ex.Message, skipIncidentSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = skipIncidentSave
                };
            }

            return result;
        }
        #endregion

        #region Opinions
        public async Task<Result> CreateRequestOpinion(OpinionRequestSave opinionRequestSave)
        {
            Result result = new Result();
            try
            {
                var createdRecord = await _incidentApprovalRepository.CreateRequestOpinion(opinionRequestSave);

                long eventId = _eventLogService.LogEvent(opinionRequestSave.FacilityId, opinionRequestSave.IncidentNo, opinionRequestSave.ModuleId, opinionRequestSave.MenuId, "Opinion Request", $"Opinion Requested : {opinionRequestSave.IncidentNo}", opinionRequestSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Success,
                    Message = Message.Request,
                    Data = opinionRequestSave
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(opinionRequestSave.ModuleId, opinionRequestSave.MenuId, "Create Request Opinion - Service", "Opinion Request", ex.Message, opinionRequestSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = opinionRequestSave
                };
            }

            return result;
        }

        public async Task<Result> ReassignOpinions(ReassignOpinionSave reassignOpinionSave)
        {
            Result result = new Result();
            try
            {
                var createdRecord = await _incidentApprovalRepository.ReassignOpinions(reassignOpinionSave);

                long eventId = _eventLogService.LogEvent(reassignOpinionSave.FacilityId, reassignOpinionSave.IncidentNo, reassignOpinionSave.ModuleId, reassignOpinionSave.MenuId, "Reassign Opinions", $"Reassigned Opinion Users : {reassignOpinionSave.IncidentNo}", reassignOpinionSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Success,
                    Message = string.Format(Message.ReAssigned, "Opinion Users"),
                    Data = reassignOpinionSave
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reassignOpinionSave.ModuleId, reassignOpinionSave.MenuId, "Reassign Opinions - Service", "Reassign Opinions", ex.Message, reassignOpinionSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = reassignOpinionSave
                };
            }

            return result;
        }
        #endregion

        #region Investigators
        public async Task<Result> AssignInvestigator(AssignInvestigatorSave assignInvestigatorSave)
        {
            Result result = new Result();
            try
            {
                var createdRecord = await _incidentApprovalRepository.AssignInvestigator(assignInvestigatorSave);

                long eventId = _eventLogService.LogEvent(assignInvestigatorSave.FacilityId, assignInvestigatorSave.IncidentNo, assignInvestigatorSave.ModuleId, assignInvestigatorSave.MenuId, "Assign Investigator", $"Investigator Assigned : {assignInvestigatorSave.IncidentNo}", assignInvestigatorSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Success,
                    Message = Message.Assigned,
                    Data = assignInvestigatorSave
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(assignInvestigatorSave.ModuleId, assignInvestigatorSave.MenuId, "Assign Investigator - Service", "Opinion Request", ex.Message, assignInvestigatorSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = assignInvestigatorSave
                };
            }

            return result;
        }

        public async Task<Result> AdditionalInvestigators(AdditionalInvestigatorSave additionalInvestigatorSave)
        {
            Result result = new Result();
            try
            {
                var createdRecord = await _incidentApprovalRepository.AdditionalInvestigators(additionalInvestigatorSave);

                long eventId = _eventLogService.LogEvent(additionalInvestigatorSave.FacilityId, additionalInvestigatorSave.IncidentNo, additionalInvestigatorSave.ModuleId, additionalInvestigatorSave.MenuId, "Additional Investigators", $"Additional Investigators : {additionalInvestigatorSave.IncidentNo}", additionalInvestigatorSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Success,
                    Message = Message.Update,
                    Data = additionalInvestigatorSave
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(additionalInvestigatorSave.ModuleId, additionalInvestigatorSave.MenuId, "Additional Investigators - Service", "Additional Investigators", ex.Message, additionalInvestigatorSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = additionalInvestigatorSave
                };
            }

            return result;
        }

        public async Task<Result> ReassignInvestigators(ReassignInvestigatorSave reassignInvestigatorSave)
        {
            Result result = new Result();
            try
            {
                var createdRecord = await _incidentApprovalRepository.ReassignInvestigators(reassignInvestigatorSave);

                long eventId = _eventLogService.LogEvent(reassignInvestigatorSave.FacilityId, reassignInvestigatorSave.IncidentNo, reassignInvestigatorSave.ModuleId, reassignInvestigatorSave.MenuId, "Reassign Investigators", $"Reassigned Investigators : {reassignInvestigatorSave.IncidentNo}", reassignInvestigatorSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Success,
                    Message = string.Format(Message.ReAssigned, "Investigators"),
                    Data = reassignInvestigatorSave
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reassignInvestigatorSave.ModuleId, reassignInvestigatorSave.MenuId, "Reassign Investigators - Service", "Reassign Investigators", ex.Message, reassignInvestigatorSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = reassignInvestigatorSave
                };
            }

            return result;
        }

        public async Task<Result> DeleteInvestigators(DeleteInvestigatorSave deleteInvestigatorSave)
        {
            Result result = new Result();
            try
            {
                var createdRecord = await _incidentApprovalRepository.DeleteInvestigators(deleteInvestigatorSave);

                long eventId = _eventLogService.LogEvent(deleteInvestigatorSave.FacilityId, deleteInvestigatorSave.IncidentNo, deleteInvestigatorSave.ModuleId, deleteInvestigatorSave.MenuId, "Delete Investigators", $"Deleted Investigators : {deleteInvestigatorSave.IncidentNo}", deleteInvestigatorSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Success,
                    Message = Message.Delete,
                    Data = deleteInvestigatorSave
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(deleteInvestigatorSave.ModuleId, deleteInvestigatorSave.MenuId, "Delete Investigators - Service", "Delete Investigators", ex.Message, deleteInvestigatorSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = deleteInvestigatorSave
                };
            }

            return result;
        }
        #endregion

        #region Approval Reject
        public async Task<Result> IncidentApprovalRejection(ApprovalRejectSave approvalRejectSave)
        {
            Result result = new Result();
            try
            {
                var createdRecord = await _incidentApprovalRepository.IncidentApprovalRejection(approvalRejectSave);

                long eventId = _eventLogService.LogEvent(approvalRejectSave.FacilityId, approvalRejectSave.IncidentNo, approvalRejectSave.ModuleId, approvalRejectSave.MenuId, "Incident Approval Rejection", $"Incident Approval Rejected : {approvalRejectSave.IncidentNo}", approvalRejectSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Success,
                    Message = Message.Reject,
                    Data = approvalRejectSave
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(approvalRejectSave.ModuleId, approvalRejectSave.MenuId, "Incident Approval Rejection - Service", "Approval Rejection", ex.Message, approvalRejectSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = approvalRejectSave
                };
            }

            return result;
        }
        #endregion

        #region Fill RCA
        public async Task<Result> FillRCA(FillRCASave fillRCASave)
        {
            Result result = new Result();
            try
            {
                var createdRecord = await _incidentApprovalRepository.FillRCA(fillRCASave);

                long eventId = _eventLogService.LogEvent(fillRCASave.FacilityId, createdRecord.IncidentNo, fillRCASave.ModuleId, fillRCASave.MenuId, "Fill RCA", $"Fill RCA : {createdRecord.IncidentNo}", fillRCASave.LoginUserId);

                result = new Result
                {
                    Status = Status.Success,
                    Message = Message.Submit,
                    Data = fillRCASave
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(fillRCASave.ModuleId, fillRCASave.MenuId, "Fill RCA - Service", "Fill RCA", ex.Message, fillRCASave.LoginUserId);

                result = new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = fillRCASave
                };
            }

            return result;
        }
        #endregion

        #region View

        public async Task<Result> GetIncidentApprovalViewData(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _incidentApprovalRepository.GetIncidentApprovalViewData(IncidentId, ModuleId, MenuId, LoginUserId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get Incident Approval View Data", $"Searched for Incident No -  {recordList.IncidentNo} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Incident Approval View Data", $"Search By Id - {IncidentId}", ex.Message, (int)LoginUserId);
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
