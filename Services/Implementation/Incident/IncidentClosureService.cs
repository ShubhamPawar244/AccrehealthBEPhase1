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
    public class IncidentClosureService : IIncidentClosureService
    {
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;
        private readonly IIncidentClosureRepo _incidentClosureRepository;

        public IncidentClosureService(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService, IIncidentClosureRepo incidentClosureRepository)
        {
            _context = context;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            _incidentClosureRepository = incidentClosureRepository;
        }

        #region Listing
        public async Task<Result> GetIncidentClosurePageLoadData(int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId)
        {
            try
            {
                var loadList = await _incidentClosureRepository.IncidentClosurePageLoadData(ModuleId, MenuId, LoginUserId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Incident Closure Page Load Data", "GetIncidentClosurePageLoadData - Service", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> GetClosurePending(IncidentClosureListParams incidentClosureListParams)
        {
            try
            {
                await _eventLogService.LogEventAsync(incidentClosureListParams.HeaderFacilityId, "", incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "Get Closure Pending", "Viewed the Incident Closure Screen", incidentClosureListParams.LoginUserId);


                var paginatedResponse = await _incidentClosureRepository.GetClosurePending(incidentClosureListParams);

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
                await _errorLogService.LogErrorAsync(incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "GetClosurePending - Service", ex.Message, ex.StackTrace, incidentClosureListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> GetClosureCompleted(IncidentClosureListParams incidentClosureListParams)
        {
            try
            {
                await _eventLogService.LogEventAsync(incidentClosureListParams.HeaderFacilityId, "", incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "Get Closure Completed", "Viewed the Incident Closure Screen", incidentClosureListParams.LoginUserId);


                var paginatedResponse = await _incidentClosureRepository.GetClosureCompleted(incidentClosureListParams);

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
                await _errorLogService.LogErrorAsync(incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "GetClosureCompleted - Service", ex.Message, ex.StackTrace, incidentClosureListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> GetClosureDrafted(IncidentClosureListParams incidentClosureListParams)
        {
            try
            {
                await _eventLogService.LogEventAsync(incidentClosureListParams.HeaderFacilityId, "", incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "Get Closure Drafted", "Viewed the Incident Closure Screen", incidentClosureListParams.LoginUserId);


                var paginatedResponse = await _incidentClosureRepository.GetClosureDrafted(incidentClosureListParams);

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
                await _errorLogService.LogErrorAsync(incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "GetClosureDrafted - Service", ex.Message, ex.StackTrace, incidentClosureListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> DownloadDataIncidentClosurePending(IncidentClosureListParams incidentClosureListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentClosureListParams.HeaderFacilityId, "", incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "DownloadData", "Initiated Incident Closure Pending records download", incidentClosureListParams.LoginUserId);

                // Fetch query results
                var records = await _incidentClosureRepository.DownloadDataIncidentClosurePending(incidentClosureListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentClosureListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from u in _context.UserMaster
                                     join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where u.UserId == incidentClosureListParams.LoginUserId
                                     select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 30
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
                        var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company, Company.UserName);
                        fileBytes = pdfFile.FileContents;
                        mimeType = PDFDownload.PdfMimeType;
                        fileExtension = "pdf";
                    }
                    else // Default to Excel
                    {
                        var excelFile = ExcelDownload.GenerateExcelFile(records);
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
                await _errorLogService.LogErrorAsync(incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "DownloadDataIncidentClosurePending - Service", ex.Message, ex.StackTrace, incidentClosureListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }
        public async Task<Result> DownloadDataIncidentClosureCompleted(IncidentClosureListParams incidentClosureListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentClosureListParams.HeaderFacilityId, "", incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "DownloadData", "Initiated Incident Closure Completed records download", incidentClosureListParams.LoginUserId);

                // Fetch query results
                var records = await _incidentClosureRepository.DownloadDataIncidentClosureCompleted(incidentClosureListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentClosureListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from u in _context.UserMaster
                                     join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where u.UserId == incidentClosureListParams.LoginUserId
                                     select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 30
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
                await _errorLogService.LogErrorAsync(incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "DownloadDataIncidentClosureCompleted - Service", ex.Message, ex.StackTrace, incidentClosureListParams.LoginUserId);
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
        public async Task<Result> GetIncidentClosureEntryData(long IncidentClosureId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _incidentClosureRepository.GetIncidentClosureEntryData(IncidentClosureId, ModuleId, MenuId, LoginUserId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get Incident Closure Entry Data", $"Searched for Incident No -  {recordList.IncidentNo} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentClosureEntryData", $"Search By Id - {IncidentClosureId}", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentClosureDraftData(long IncidentClosureId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _incidentClosureRepository.GetIncidentClosureDraftData(IncidentClosureId, ModuleId, MenuId, LoginUserId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get Incident Closure Draft Data", $"Searched for Incident No -  {recordList.IncidentNo} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentClosureDraftData", $"Search By Id - {IncidentClosureId}", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentRiskLevel(IncidentRiskLevelClosureParams incidentRiskLevelClosureParams)
        {
            try
            {
                var recordList = await _incidentClosureRepository.GetIncidentRiskLevel(incidentRiskLevelClosureParams);
                if (recordList.incidentRiskLevelClosure == null)
                {
                    return new Result
                    {
                        Message = recordList.Message,
                        Status = Status.Success,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(incidentRiskLevelClosureParams.HeaderFacilityId, incidentRiskLevelClosureParams.IncidentNo, incidentRiskLevelClosureParams.ModuleId, incidentRiskLevelClosureParams.MenuId, "Get Incident Risk Level", $"Searched for Incident No -  {incidentRiskLevelClosureParams.IncidentNo} ", incidentRiskLevelClosureParams.LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentRiskLevelClosureParams.ModuleId, incidentRiskLevelClosureParams.MenuId, "GetIncidentRiskLevel", $"Search By Id - {incidentRiskLevelClosureParams.IncidentNo}", ex.Message, incidentRiskLevelClosureParams.LoginUserId);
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
        public async Task<Result> SaveClosure(ClosureSave closureSave, List<IFormFile> attachments)
        {
            Result result = new Result();
            var savedAttachments = new List<IncidentClosure_Attachment>();
            try
            {
                if (attachments != null)
                {
                    var IncidentClosureId = closureSave.IncidentClosureId;
                    var folderPath = Path.Combine("Attachments", "Incident", "IncidentClosure");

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
                        var attachment = new IncidentClosure_Attachment
                        {
                            IncidentClosureId = IncidentClosureId,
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

                var createdRecord = await _incidentClosureRepository.SaveClosure(closureSave, savedAttachments);

                long eventId = _eventLogService.LogEvent(closureSave.FacilityId, createdRecord.IncidentNo, closureSave.ModuleId, closureSave.MenuId, "Incident Closure", $"Incident Closure : {createdRecord.IncidentNo}", closureSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Success,
                    Message = Message.Success,
                    Data = closureSave
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(closureSave.ModuleId, closureSave.MenuId, "Save Closure - Service", "Save Closure", ex.Message, closureSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = closureSave
                };
            }

            return result;
        }

        public async Task<Result> FillRCA(FillRCAClosureSave fillRCAClosureSave, List<IFormFile> attachments)
        {
            Result result = new Result();
            var savedAttachments = new List<IncidentClosure_Attachment>();
            try
            {
                if (attachments != null)
                {
                    var IncidentClosureId = fillRCAClosureSave.IncidentClosureId;
                    var folderPath = Path.Combine("Attachments", "Incident", "IncidentClosure");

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
                        var attachment = new IncidentClosure_Attachment
                        {
                            IncidentClosureId = IncidentClosureId,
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

                var createdRecord = await _incidentClosureRepository.FillRCA(fillRCAClosureSave, savedAttachments);

                long eventId = _eventLogService.LogEvent(fillRCAClosureSave.FacilityId, createdRecord.IncidentNo, fillRCAClosureSave.ModuleId, fillRCAClosureSave.MenuId, "Fill RCA", $"Fill RCA : {createdRecord.IncidentNo}", fillRCAClosureSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Success,
                    Message = Message.Success,
                    Data = fillRCAClosureSave
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(fillRCAClosureSave.ModuleId, fillRCAClosureSave.MenuId, "Fill RCA - Service", "Fill RCA", ex.Message, fillRCAClosureSave.LoginUserId);

                result = new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = fillRCAClosureSave
                };
            }

            return result;
        }

        public async Task<Result> EditClosure(EditClosureSave editClosure, List<IFormFile> attachments)
        {
            Result result = new Result();
            var savedAttachments = new List<IncidentClosure_Attachment>();
            try
            {
                if (attachments != null)
                {
                    var IncidentClosureId = editClosure.IncidentClosureId;
                    var folderPath = Path.Combine("Attachments", "Incident", "IncidentClosure");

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
                        var attachment = new IncidentClosure_Attachment
                        {
                            IncidentClosureId = IncidentClosureId,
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

                var createdRecord = await _incidentClosureRepository.EditClosure(editClosure, savedAttachments);

                long eventId = _eventLogService.LogEvent(editClosure.FacilityId, createdRecord.IncidentNo, editClosure.ModuleId, editClosure.MenuId, "Edit Closure", $"Edit Closure : {createdRecord.IncidentNo}", editClosure.LoginUserId);

                result = new Result
                {
                    Status = Status.Success,
                    Message = Message.Success,
                    Data = editClosure
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(editClosure.ModuleId, editClosure.MenuId, "EditClosure - Service", "Edit Closure", ex.Message, editClosure.LoginUserId);

                result = new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = editClosure
                };
            }

            return result;
        }
        #endregion

        #region View

        public async Task<Result> GetIncidentClosureViewData(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _incidentClosureRepository.GetIncidentClosureViewData(IncidentId, ModuleId, MenuId, LoginUserId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get Incident Closure View Data", $"Searched for Incident No -  {recordList.IncidentNo} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentClosureViewData", $"Search By Id - {IncidentId}", ex.Message, (int)LoginUserId);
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
