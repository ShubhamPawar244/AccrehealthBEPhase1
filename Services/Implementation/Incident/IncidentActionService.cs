using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.InkML;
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
    public class IncidentActionService : IIncidentActionService
    {
        private readonly IIncidentActionRepo _IncidentActionRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public IncidentActionService(AppDbContext context, IIncidentActionRepo IncidentActionRepository, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _IncidentActionRepository = IncidentActionRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        #region Listing
       
        public async Task<Result> PageLoadActionData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {


                var loadList = await _IncidentActionRepository.PageLoadActionData( ModuleId, (int)MenuId, (int)LoginUserId, HeaderFacilityId);
                // await _eventLogService.LogEventAsync(HeaderFacilityId, "", ModuleId, (int)MenuId, "PageLoadData", "Staff Master Page Load", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, (int)MenuId, "IncidentAction", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadDataApprovalPendingActions(IncidentActionListParams incidentActionListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentActionListParams.HeaderFacilityId, "", incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "DownloadData", "Initiated Incident Approval Pending records download", incidentActionListParams.LoginUserId);



                // Fetch query results
                var records = await _IncidentActionRepository.DownloadDataApprovalPendingActions(incidentActionListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentActionListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await(from u in _context.UserMaster
                                    join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                    join c in _context.Company on f.CompanyId equals c.CompanyId
                                    where u.UserId == incidentActionListParams.LoginUserId
                                    select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;
                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 32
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
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "DownloadDataApprovalPendingActions - Service", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadDataCompletedIncidentActions(IncidentActionListParams incidentActionListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentActionListParams.HeaderFacilityId, "", incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "DownloadData", "Initiated Incident Approval Pending records download", incidentActionListParams.LoginUserId);



                // Fetch query results
                var records = await _IncidentActionRepository.DownloadDataCompletedIncidentActions(incidentActionListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentActionListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await(from u in _context.UserMaster
                                    join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                    join c in _context.Company on f.CompanyId equals c.CompanyId
                                    where u.UserId == incidentActionListParams.LoginUserId
                                    select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;
                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 32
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
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "DownloadDataCompletedIncidentActions - Service", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadDataPendingIncidentActions(IncidentActionListParams incidentActionListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentActionListParams.HeaderFacilityId, "", incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "DownloadData", "Initiated Incident Approval Pending records download", incidentActionListParams.LoginUserId);



                // Fetch query results
                var records = await _IncidentActionRepository.DownloadDataPendingIncidentActions(incidentActionListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentActionListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await(from u in _context.UserMaster
                                    join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                    join c in _context.Company on f.CompanyId equals c.CompanyId
                                    where u.UserId == incidentActionListParams.LoginUserId
                                    select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;
                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 32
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
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "DownloadDataPendingIncidentActions - Service", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetApprovalPendingActions(IncidentActionListParams incidentActionListParams)
        {
            try
            {
                await _eventLogService.LogEventAsync(incidentActionListParams.HeaderFacilityId, "", incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "Get Approval Pending Actions", "Viewed the Incident Action Screen", incidentActionListParams.LoginUserId);


                var paginatedResponse = await _IncidentActionRepository.GetApprovalPendingActions(incidentActionListParams);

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
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "GetApprovalPendingActions - Service", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetCompletedActions(IncidentActionListParams incidentActionListParams)
        {
            try
            {
                await _eventLogService.LogEventAsync(incidentActionListParams.HeaderFacilityId, "", incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "Get Completed Actions", "Viewed the Incident Actions Screen", incidentActionListParams.LoginUserId);


                var paginatedResponse = await _IncidentActionRepository.GetCompletedActions(incidentActionListParams);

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
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "GetCompletedActions - Service", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetPendingActions(IncidentActionListParams incidentActionListParams)
        {
            try
            {
                await _eventLogService.LogEventAsync(incidentActionListParams.HeaderFacilityId, "", incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "Get Pending Actions", "Viewed the Incident Action Screen", incidentActionListParams.LoginUserId);


                var paginatedResponse = await _IncidentActionRepository.GetPendingActions(incidentActionListParams);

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
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "GetPendingActions - Service", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion

        #region Detail
        public async Task<Result> GetIncidentActionsAttachmentById(long ActionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _IncidentActionRepository.GetIncidentActionsAttachmentById(ActionId, LoginUserId, ModuleId, MenuId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get IncidentAction Attachments By ActionId", $"Searched for Incident No -  {ActionId} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Incident By IncidentId", $"Search By Id - {ActionId}", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> GetIncidentActionsRejectionHistoryById(long ActionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _IncidentActionRepository.GetIncidentActionsRejectionHistoryById(ActionId, LoginUserId, ModuleId, MenuId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get Incident By Incident No", $"Searched for Incident No -  {ActionId} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Incident By IncidentId", $"Search By Id - {ActionId}", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetActionsById(long ActionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _IncidentActionRepository.GetActionsById(ActionId, LoginUserId, ModuleId, MenuId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get Actions By ActionId", $"ActionId -  {ActionId} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Actions By ActionId", $"Search By Id - {ActionId}", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetReAssignDetails(long HeaderFacilityId, long ActionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _IncidentActionRepository.GetReAssignDetails(HeaderFacilityId,ActionId, LoginUserId, ModuleId, MenuId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get ReAssign Details", $"ActionId -  {ActionId} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get ReAssign Details", $"Search By Id - {ActionId}", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion

        #region Save/Update
        public async Task<Result> CompleteActions(IncidentActionSave incidentActionSave, List<IFormFile> attachments)
        {
            try
            {

                var createdRecord = await _IncidentActionRepository.CompleteActions(incidentActionSave);
                //Attachment checking to store
                if (attachments != null)
                {
                    var incidentId = createdRecord.ActionsId;
                    var savedAttachments = new List<ActionAttachments>();
                    var folderPath = Path.Combine("Attachments", "Incident", "Actions");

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
                        var attachment = new ActionAttachments
                        {
                            ActionsId = incidentId,
                            OriginalFileName = originalFileName,
                            AutogenFileName = savedFileName,
                            AutogenFilePath = savedPath,
                            OriginalFilePath = orgFilePath,
                            IsDelete = false
                        };
                        savedAttachments.Add(attachment);
                    }
                    // Save attachment metadata in the database
                    var result = await _IncidentActionRepository.SaveAttachmentsAsync(savedAttachments, incidentActionSave.LoginUserId, incidentActionSave.ModuleId, incidentActionSave.MenuId);
                }

                long eventId = _eventLogService.LogEvent(incidentActionSave.HeaderFacilityId, createdRecord.IncidentNo, incidentActionSave.ModuleId, incidentActionSave.MenuId, "CompleteActions", $"Updated Incident Actions Complete: {createdRecord.ActionsId}", incidentActionSave.LoginUserId);

                return new Result
                {
                    Status = Status.Success,
                    Message = Message.Update,
                    Data = new { createdRecord.ActionsId }
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentActionSave.ModuleId, incidentActionSave.MenuId, "Complete IncidentActions - Service", "Update Incident Actions", ex.Message, incidentActionSave.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "No Actions Found")
                {
                    msg = Message.NoRecord;
                    status = Status.Success;
                }
                if (msg == "NoRecord")
                {
                    msg = Message.NoRecord;
                    status = Status.Failure;
                }
                else
                {
                    msg = Message.Failure;
                }
                return new Result
                {
                    Message = msg,
                    Status = status,
                    Data = null
                };
            }
        }

        public async Task<Result> ReAssignActions(ReAssignIncidentActions reAssignIncidentActions)
        {
            try
            {

                var createdRecord = await _IncidentActionRepository.ReAssignActions(reAssignIncidentActions);               

                long eventId = _eventLogService.LogEvent(reAssignIncidentActions.HeaderFacilityId, createdRecord.IncidentNo, reAssignIncidentActions.ModuleId, reAssignIncidentActions.MenuId, "ReAssign Actions", $"Create Incident Actions ReAssgin: {createdRecord.ActionsId}", reAssignIncidentActions.LoginUserId);

                return new Result
                {
                    Status = Status.Success,
                    Message = Message.Update,
                    Data = new { createdRecord.IncidentNo }
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reAssignIncidentActions.ModuleId, reAssignIncidentActions.MenuId, "Approve/Reject IncidentActions - Service", "Update Incident Actions", ex.Message, reAssignIncidentActions.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "NoIncidentNumber")
                {
                    msg = Message.NoIncidentNumber;
                    status = Status.Success;
                }
                if (msg == "NoRecord")
                {
                    msg = Message.NoRecord;
                    status = Status.Failure;
                }
                else
                {
                    msg = Message.Failure;
                }
                return new Result
                {
                    Message = msg,
                    Status = status,
                    Data = null
                };
            }
        }

        public async Task<Result> ApproveRejectActions(IncidentActionSave incidentActionSave, List<IFormFile> attachments)
        {
            try
            {

                var createdRecord = await _IncidentActionRepository.ApproveRejectActions(incidentActionSave);
                //Attachment checking to store
                if (attachments != null)
                {
                    var incidentId = createdRecord.ActionsId;
                    var savedAttachments = new List<ActionAttachments>();
                    var folderPath = Path.Combine("Attachments", "Incident", "Actions");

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
                        var attachment = new ActionAttachments
                        {
                            ActionsId = incidentId,
                            OriginalFileName = originalFileName,
                            AutogenFileName = savedFileName,
                            AutogenFilePath = savedPath,
                            OriginalFilePath = orgFilePath,
                            IsDelete = false
                        };
                        savedAttachments.Add(attachment);
                    }
                    // Save attachment metadata in the database
                    var result = await _IncidentActionRepository.SaveAttachmentsAsync(savedAttachments, incidentActionSave.LoginUserId, incidentActionSave.ModuleId, incidentActionSave.MenuId);
                }

                long eventId = _eventLogService.LogEvent(incidentActionSave.HeaderFacilityId, createdRecord.IncidentNo, incidentActionSave.ModuleId, incidentActionSave.MenuId, "CompleteActions", $"Updated Incident Actions Complete: {createdRecord.ActionsId}", incidentActionSave.LoginUserId);

                return new Result
                {
                    Status = Status.Success,
                    Message = Message.Update,
                    Data = new { createdRecord.IncidentNo }
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentActionSave.ModuleId, incidentActionSave.MenuId, "Approve/Reject IncidentActions - Service", "Update Incident Actions", ex.Message, incidentActionSave.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "NoIncidentNumber")
                {
                    msg = Message.NoIncidentNumber;
                    status = Status.Success;
                }
                if (msg == "NoRecord")
                {
                    msg = Message.NoRecord;
                    status = Status.Failure;
                }
                else
                {
                    msg = Message.Failure;
                }
                return new Result
                {
                    Message = msg,
                    Status = status,
                    Data = null
                };
            }
        }

        public async Task<Result> PrintIncidentActionsById(long HeaderFacilityId, long ActionId, long LoginUserId, int ModuleId, int MenuId, string DownloadType)
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(HeaderFacilityId, "", ModuleId, MenuId, "PrintPDF", "Printing Incident Action by Action Id", LoginUserId);



                // Fetch query results
                var records = await _IncidentActionRepository.PrintActionsById(ActionId,LoginUserId,ModuleId,MenuId);
                 
               
                if (records!=null)
                { 

                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.FileSuccess,
                        Data = records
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
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Printing IncidentActions - Service", ex.Message, ex.StackTrace, LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

       
        #endregion


    }
}
