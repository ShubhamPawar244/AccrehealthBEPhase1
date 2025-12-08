using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using WebAPI.Models.Incident;
using System.Linq;
using WebAPI.Helpers.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;

namespace WebAPI.Services.Implementation.Incident
{
    public class IncidentRCAService : IIncidentRCAService
    {
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;
        private readonly IIncidentRCARepo _incidentRCARepository;

        public IncidentRCAService(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService,IIncidentRCARepo incidentRCARepository)
        {
            _context = context;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            _incidentRCARepository = incidentRCARepository;
        }

        #region Listing
        public async Task<Result> GetIncidentRCAPageLoadData(int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId)
        {
            try
            {
                var loadList = await _incidentRCARepository.IncidentRCAPageLoadData(ModuleId, MenuId, LoginUserId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Incident RCA Page Load Data", "GetIncidentRCAPageLoadData - Service", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetRCAPending(IncidentRCAListParams incidentRCAListParams)
        {
            try
            {
                await _eventLogService.LogEventAsync(incidentRCAListParams.HeaderFacilityId, "", incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "Get RCA Pending", "Viewed the Incident RCA Screen", incidentRCAListParams.LoginUserId);


                var paginatedResponse = await _incidentRCARepository.GetRCAPending(incidentRCAListParams);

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
                await _errorLogService.LogErrorAsync(incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "GetRCAPending - Service", ex.Message, ex.StackTrace, incidentRCAListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetRCACompleted(IncidentRCAListParams incidentRCAListParams)
        {
            try
            {
                await _eventLogService.LogEventAsync(incidentRCAListParams.HeaderFacilityId, "", incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "Get RCA Completed", "Viewed the Incident RCA Screen", incidentRCAListParams.LoginUserId);


                var paginatedResponse = await _incidentRCARepository.GetRCACompleted(incidentRCAListParams);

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
                await _errorLogService.LogErrorAsync(incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "GetRCACompleted - Service", ex.Message, ex.StackTrace, incidentRCAListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetRCADrafted(IncidentRCAListParams incidentRCAListParams)
        {
            try
            {
                await _eventLogService.LogEventAsync(incidentRCAListParams.HeaderFacilityId, "", incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "Get RCA Drafted", "Viewed the Incident RCA Screen", incidentRCAListParams.LoginUserId);


                var paginatedResponse = await _incidentRCARepository.GetRCADrafted(incidentRCAListParams);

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
                await _errorLogService.LogErrorAsync(incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "GetRCADrafted - Service", ex.Message, ex.StackTrace, incidentRCAListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadDataIncidentRCAPending(IncidentRCAListParams incidentRCAListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentRCAListParams.HeaderFacilityId, "", incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "DownloadData", "Initiated Incident RCA Pending records download", incidentRCAListParams.LoginUserId);

                // Fetch query results
                var records = await _incidentRCARepository.DownloadDataIncidentRCAPending(incidentRCAListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentRCAListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from u in _context.UserMaster
                                     join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where u.UserId == incidentRCAListParams.LoginUserId
                                     select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 31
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
                await _errorLogService.LogErrorAsync(incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "DownloadDataIncidentRCAPending - Service", ex.Message, ex.StackTrace, incidentRCAListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadDataIncidentRCACompleted(IncidentRCAListParams incidentRCAListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentRCAListParams.HeaderFacilityId, "", incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "DownloadData", "Initiated Incident RCA Completed records download", incidentRCAListParams.LoginUserId);

                // Fetch query results
                var records = await _incidentRCARepository.DownloadDataIncidentRCACompleted(incidentRCAListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentRCAListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from u in _context.UserMaster
                                     join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where u.UserId == incidentRCAListParams.LoginUserId
                                     select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 31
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
                await _errorLogService.LogErrorAsync(incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "DownloadDataIncidentRCACompleted - Service", ex.Message, ex.StackTrace, incidentRCAListParams.LoginUserId);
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
        public async Task<Result> GetIncidentRCAEntryData(long RCAId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _incidentRCARepository.GetIncidentRCAEntryData(RCAId, ModuleId, MenuId, LoginUserId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get Incident RCA Entry Data", $"Searched for Incident No -  {recordList.IncidentNo} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentRCAEntryData", $"Search By Id - {RCAId}", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentRCADraftData(long RCAId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _incidentRCARepository.GetIncidentRCADraftData(RCAId, ModuleId, MenuId, LoginUserId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(recordList.FacilityId, "", ModuleId, MenuId, "Get Incident RCA Draft Data", $"Searched for Incident No -  {recordList.IncidentNo} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentRCADraftData", $"Search By Id - {RCAId}", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion

        #region Save
        public async Task<Result> SaveRCA(RCASave rcaSave, List<IFormFile> attachments)
        {
            Result result = new Result();
            var savedAttachments = new List<IncidentRCA_Attachment>();
            try
            {
                if (attachments != null)
                {
                    var RCAId = rcaSave.RCAId;
                    var folderPath = Path.Combine("Attachments", "Incident", "IncidentRCA");

                    foreach (var file in attachments)
                    {
                        var guid = Guid.NewGuid().ToString(); // Generate unique identifier
                        var originalFileName = file.FileName;
                        var fileExtension = Path.GetExtension(file.FileName);
                        var savedFileName = $"{guid}{fileExtension}";
                        var savedPath = Path.Combine(folderPath, savedFileName);
                        var orgFilePath = Path.Combine(folderPath, originalFileName);
                        // Ensure directory exists
                        Directory.CreateDirectory(folderPath);

                        // Save the file
                        using (var stream = new FileStream(savedPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        // Prepare metadata for the database
                        var attachment = new IncidentRCA_Attachment
                        {
                            RCAId = RCAId,
                            OriginalFileName = originalFileName,
                            AutogenFileName = savedFileName,
                            AutogenFilePath = savedPath,
                            OriginalFilePath = orgFilePath,
                            IsDelete = false
                        };
                        savedAttachments.Add(attachment);
                    }
                    // Save attachment metadata in the database
                }

                var createdRecord = await _incidentRCARepository.SaveRCA(rcaSave, savedAttachments);              

                long eventId = _eventLogService.LogEvent(rcaSave.FacilityId, createdRecord.IncidentNo, rcaSave.ModuleId, rcaSave.MenuId, "Root Cause Analysis", $"Root Cause Analysis : {createdRecord.IncidentNo}", rcaSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Success,
                    Message = Message.Success,
                    Data = rcaSave
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(rcaSave.ModuleId, rcaSave.MenuId, "Save RCA - Service", "Save RCA", ex.Message, rcaSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = rcaSave
                };
            }

            return result;
        }

        public async Task<Result> PreviewSaveRCA(PreviewRCASave rcaSave, List<IFormFile> attachments)
        {
            Result result = new Result();
            var savedAttachments = new List<IncidentRCA_Attachment>();
            try
            {
                if (attachments != null)
                {
                    var RCAId = rcaSave.RCAId;
                    var folderPath = Path.Combine("Attachments", "Incident", "IncidentRCA");

                    foreach (var file in attachments)
                    {
                        var guid = Guid.NewGuid().ToString(); // Generate unique identifier
                        var originalFileName = file.FileName;
                        var fileExtension = Path.GetExtension(file.FileName);
                        var savedFileName = $"{guid}{fileExtension}";
                        var savedPath = Path.Combine(folderPath, savedFileName);
                        var orgFilePath = Path.Combine(folderPath, originalFileName);
                        // Ensure directory exists
                        Directory.CreateDirectory(folderPath);

                        // Save the file
                        using (var stream = new FileStream(savedPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        // Prepare metadata for the database
                        var attachment = new IncidentRCA_Attachment
                        {
                            RCAId = RCAId,
                            OriginalFileName = originalFileName,
                            AutogenFileName = savedFileName,
                            AutogenFilePath = savedPath,
                            OriginalFilePath = orgFilePath,
                            IsDelete = false
                        };
                        savedAttachments.Add(attachment);
                    }
                    // Save attachment metadata in the database
                }

                var createdRecord = await _incidentRCARepository.PreviewSaveRCA(rcaSave, savedAttachments);

                long eventId = _eventLogService.LogEvent(rcaSave.FacilityId, createdRecord.IncidentNo, rcaSave.ModuleId, rcaSave.MenuId, "Root Cause Analysis", $"Root Cause Analysis : {createdRecord.IncidentNo}", rcaSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Success,
                    Message = Message.Success,
                    Data = rcaSave
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(rcaSave.ModuleId, rcaSave.MenuId, "Preview Save RCA - Service", "Preview Save RCA", ex.Message, rcaSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = rcaSave
                };
            }

            return result;
        }
        #endregion

        #region View
        public async Task<Result> GetIncidentRCAViewData(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _incidentRCARepository.GetIncidentRCAViewData(IncidentId, ModuleId, MenuId, LoginUserId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(recordList.FacilityId, "", ModuleId, MenuId, "Get Incident RCA View Data", $"Searched for Incident No -  {recordList.IncidentNo} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentRCAViewData", $"Search By Id - {IncidentId}", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetPreviewIncidentRCAViewData(long RCAId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _incidentRCARepository.GetPreviewIncidentRCAViewData(RCAId, ModuleId, MenuId, LoginUserId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(recordList.FacilityId, "", ModuleId, MenuId, "Get Preview Incident RCA View Data", $"Searched for Incident No -  {recordList.IncidentNo} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetPreviewIncidentRCAViewData", $"Search By Id - {RCAId}", ex.Message, (int)LoginUserId);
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
