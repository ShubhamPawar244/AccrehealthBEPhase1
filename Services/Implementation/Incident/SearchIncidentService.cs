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
    public class SearchIncidentService : ISearchIncidentService
    {
        private readonly ISearchIncidentRepo _SearchIncidentRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public SearchIncidentService(AppDbContext context, ISearchIncidentRepo SearchIncidentRepository, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _SearchIncidentRepository = SearchIncidentRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        public async Task<Result> GetIncidentSubmitted(SubmittedByMeListParams submittedByMeListParams)
        {
            try
            {
                var paginatedResponse = await _SearchIncidentRepository.GetIncidentSubmitted(submittedByMeListParams);
                var responseMessage = "";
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
                await _errorLogService.LogErrorAsync(submittedByMeListParams.ModuleId, submittedByMeListParams.MenuId, "GetIncidentSubmittedByMe - Service", ex.Message, ex.StackTrace, submittedByMeListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetAllIncident(AllIncidentListParams allIncidentListParams)
        {
            try
            {
           
                var paginatedResponse = await _SearchIncidentRepository.GetAllIncident(allIncidentListParams);
                var responseMessage = "";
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
                await _errorLogService.LogErrorAsync(allIncidentListParams.ModuleId, allIncidentListParams.MenuId, "GetAllIncident - Service", ex.Message, ex.StackTrace, allIncidentListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetDeletedIncident(DeletedIncidentListParams deletedIncidentListParams)
        {
            try
            {

                var paginatedResponse = await _SearchIncidentRepository.GetDeletedIncident(deletedIncidentListParams);
                var responseMessage = "";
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
                await _errorLogService.LogErrorAsync(deletedIncidentListParams.ModuleId, deletedIncidentListParams.MenuId, "GetDeletedIncident - Service", ex.Message, ex.StackTrace, deletedIncidentListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {


                var loadList = await _SearchIncidentRepository.PageLoadData( ModuleId, (int)MenuId, (int)LoginUserId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, (int)MenuId, "SearchIncident", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> AllIncidentTabAccessRights(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {


                var loadList = await _SearchIncidentRepository.AllIncidentTabAccessRights( ModuleId, (int)MenuId, (int)LoginUserId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, (int)MenuId, "SearchIncident", "AllIncidentTabAccessRights - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentNotificationHistory(int ModuleId, int MenuId, long LoginUserId, long IncidentId)
        {
            try
            {
                var loadList = await _SearchIncidentRepository.GetIncidentNotificationHistory((int)LoginUserId, ModuleId, (int)MenuId, IncidentId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, (int)MenuId, "SearchIncident", "GetIncidentNotificationHistory - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteIncident(DeletedIncidentParams deletedIncidentParams)
        {
            try
            {

                var paginatedResponse = await _SearchIncidentRepository.DeleteIncident(deletedIncidentParams);
                if(paginatedResponse.Task == "Success")
                {
                    //Here IncidentStatus as IncidentNo
                long eventId = _eventLogService.LogEvent((long)deletedIncidentParams.HeaderFacilityId, paginatedResponse.IncidentStatus, deletedIncidentParams.ModuleId, deletedIncidentParams.MenuId, "Delete", $"Deleted {deletedIncidentParams.DeleteTypeList.Task} - {paginatedResponse.IncidentStatus}", (int)deletedIncidentParams.LoginUserId);

                    return new Result
                    {
                        Message = Message.Delete,
                        Status = Status.Success,
                        Data = paginatedResponse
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
                await _errorLogService.LogErrorAsync(deletedIncidentParams.ModuleId, deletedIncidentParams.MenuId, "Delete Incident - Service", ex.Message, ex.StackTrace, deletedIncidentParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadDataIncidentSubmitted(SubmittedByMeListParams submittedByMeListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(submittedByMeListParams.HeaderFacilityId, "", submittedByMeListParams.ModuleId, submittedByMeListParams.MenuId, "DownloadData", "Initiated Search Incident - Submitted By Me download", submittedByMeListParams.LoginUserId);



                // Fetch query results
                var records = await _SearchIncidentRepository.DownloadDataIncidentSubmitted(submittedByMeListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == submittedByMeListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from u in _context.UserMaster
                                     join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where u.UserId == submittedByMeListParams.LoginUserId
                                     select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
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
                await _errorLogService.LogErrorAsync(submittedByMeListParams.ModuleId, submittedByMeListParams.MenuId, "DownloadDataIncidentSubmitted - Service", ex.Message, ex.StackTrace, submittedByMeListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadDataAllIncident(AllIncidentListParams allIncidentListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(allIncidentListParams.HeaderFacilityId, "", allIncidentListParams.ModuleId, allIncidentListParams.MenuId, "DownloadData", "Initiated Search Incident - All Incident download", allIncidentListParams.LoginUserId);



                // Fetch query results
                var records = await _SearchIncidentRepository.DownloadDataAllIncident(allIncidentListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == allIncidentListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from u in _context.UserMaster
                                     join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where u.UserId == allIncidentListParams.LoginUserId
                                     select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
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
                await _errorLogService.LogErrorAsync(allIncidentListParams.ModuleId, allIncidentListParams.MenuId, "DownloadDataAllIncident - Service", ex.Message, ex.StackTrace, allIncidentListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadDataDeletedIncident(DeletedIncidentListParams deletedIncidentListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(deletedIncidentListParams.HeaderFacilityId, "", deletedIncidentListParams.ModuleId, deletedIncidentListParams.MenuId, "DownloadData", "Initiated Search Incident - Deleted Incident download", deletedIncidentListParams.LoginUserId);

                // Fetch query results
                var records = await _SearchIncidentRepository.DownloadDataDeletedIncident(deletedIncidentListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == deletedIncidentListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from u in _context.UserMaster
                                     join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where u.UserId == deletedIncidentListParams.LoginUserId
                                     select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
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
                await _errorLogService.LogErrorAsync(deletedIncidentListParams.ModuleId, deletedIncidentListParams.MenuId, "DownloadDataDeletedIncident - Service", ex.Message, ex.StackTrace, deletedIncidentListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetDeletedIncidentLogById(DeletedIncidentLogViewParams deletedIncidentLogViewParams)
        {
            try
            {

                var paginatedResponse = await _SearchIncidentRepository.GetDeletedIncidentLogById(deletedIncidentLogViewParams);              
                if (paginatedResponse == null)
                {
                    return new Result
                    {
                        Message = Message.Failure,
                        Status = Status.Failure,
                        Data = null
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
                await _errorLogService.LogErrorAsync(deletedIncidentLogViewParams.ModuleId, deletedIncidentLogViewParams.MenuId, "GetDeletedIncidentLogById - Service", ex.Message, ex.StackTrace, deletedIncidentLogViewParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> SendReminderMail(SendReminderMailParams sendReminderMailParams)
        {
            try
            {

                var paginatedResponse = await _SearchIncidentRepository.SendReminderMail(sendReminderMailParams);
                if (paginatedResponse == null)
                {
                    return new Result
                    {
                        Message = Message.Failure,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                else
                {
                    return new Result
                    {
                        Message = Message.MailSendSuccess,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }

            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(sendReminderMailParams.ModuleId, sendReminderMailParams.MenuId, "SendReminderMail - Service", ex.Message, ex.StackTrace, sendReminderMailParams.LoginUserId);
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
