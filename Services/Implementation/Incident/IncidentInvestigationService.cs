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
    public class IncidentInvestigationService : IIncidentInvestigationService
    {
        private readonly IIncidentInvestigationRepo _IncidentInvestigationRepository;
        private readonly IMainCategoryRepo _mainCategoryRepository;
        private readonly IMainCategoryQuestionsRepo _mainCategoryQuestionsRepository;
        private readonly ISubCategoryRepo _subCategoryRepository;
        private readonly ISubCategoryQuestionsRepo _subCategoryQuestionsRepository;
        private readonly IIncidentDetailRepo _incidentDetailRepository;
        private readonly IIncidentDetailQuestionsRepo _incidentDetailQuestionsRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public IncidentInvestigationService(AppDbContext context, IIncidentInvestigationRepo IncidentInvestigationRepository, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _IncidentInvestigationRepository = IncidentInvestigationRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        public async Task<Result> CreateReassignOpinion(ReassignSave reassignSave)
        {
            try
            {
                long eventId = _eventLogService.LogEvent(0, "", reassignSave.ModuleId, reassignSave.MenuId, "Create", $"Created OpinionNo: {reassignSave.OpinionNo}", reassignSave.LoginUserId);

                var createdTab = await _IncidentInvestigationRepository.CreateReAssigntOpinion(reassignSave);
                // var UserId = facility.LoginUserId;


                //_context.Entry(facility).State = EntityState.Added;
                // _context.AddAuditLogs(eventId, UserId);
                //await _context.SaveChangesAsync();

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = reassignSave
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reassignSave.ModuleId, reassignSave.MenuId, "Reassign", "Create Reassign", ex.Message, reassignSave.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateRequestOpinion(IncidentOpinion incidentopinion)
        {
            try
            {
                long eventId = _eventLogService.LogEvent(0, "", incidentopinion.ModuleId, incidentopinion.MenuId, "Create", $"Created OpinionNo: {incidentopinion.OpinionNo}", incidentopinion.LoginUserId);

                // Check for existing facility by code
                var existingOpinion = await _context.IncidentOpinion.Where(x => x.IsDelete == false && x.IncidentId == incidentopinion.IncidentId && x.RequestedUserId == incidentopinion.LoginUserId).FirstOrDefaultAsync();

                if (existingOpinion != null)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Failure,
                        Data = existingOpinion.OpinionNo
                    };
                }


                var createdTab = await _IncidentInvestigationRepository.CreateRequestOpinion(incidentopinion);
                // var UserId = facility.LoginUserId;


                //_context.Entry(facility).State = EntityState.Added;
                // _context.AddAuditLogs(eventId, UserId);
                //await _context.SaveChangesAsync();

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = incidentopinion
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentopinion.ModuleId, incidentopinion.MenuId, "Tab", "Create TabName", ex.Message, incidentopinion.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadDataInvestigationComplete(IncidentInvestigationListParams incidentInvestigationListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentInvestigationListParams.HeaderFacilityId, "", incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "DownloadData", "Investigation records download", incidentInvestigationListParams.LoginUserId);



                // Fetch query results
                var records = await _IncidentInvestigationRepository.DownloadDataInvestigationComplete(incidentInvestigationListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentInvestigationListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from u in _context.UserMaster
                                     join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where u.UserId == incidentInvestigationListParams.LoginUserId
                                     select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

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
                await _errorLogService.LogErrorAsync(incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, incidentInvestigationListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadFullPage(IncidentInvestigationListParams incidentInvestigationListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentInvestigationListParams.HeaderFacilityId, "", incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "DownloadData", "Investigation records download", incidentInvestigationListParams.LoginUserId);



                // Fetch query results
                var Pagerecords = await _IncidentInvestigationRepository.DownloadFullPageRecords(incidentInvestigationListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentInvestigationListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from u in _context.UserMaster
                                     join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where u.UserId == incidentInvestigationListParams.LoginUserId
                                     select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();

                if (Pagerecords.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    if (downloadType.Equals("PDF", StringComparison.OrdinalIgnoreCase))
                    {
                        var pdfFile = PDFDownload.GeneratePdfFile(Pagerecords, logo, MenuName, Company.Company, Company.UserName);
                        fileBytes = pdfFile.FileContents;
                        mimeType = PDFDownload.PdfMimeType;
                        fileExtension = "pdf";
                    }
                    else // Default to Excel
                    {
                        var excelFile = ExcelDownload.GenerateExcelFile(Pagerecords);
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
                await _errorLogService.LogErrorAsync(incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, incidentInvestigationListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadDataInvestigationPending(IncidentInvestigationListParams incidentInvestigationListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentInvestigationListParams.HeaderFacilityId, "", incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "DownloadData", "Investigation records download", incidentInvestigationListParams.LoginUserId);



                // Fetch query results
                var records = await _IncidentInvestigationRepository.DownloadDataInvestigationPending(incidentInvestigationListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentInvestigationListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from u in _context.UserMaster
                                     join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where u.UserId == incidentInvestigationListParams.LoginUserId
                                     select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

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
                await _errorLogService.LogErrorAsync(incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "DownloadData - Investigation", ex.Message, ex.StackTrace, incidentInvestigationListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadDataInvestigationReject(IncidentInvestigationListParams incidentInvestigationListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentInvestigationListParams.HeaderFacilityId, "", incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "DownloadData", "Initiated Staff records download", incidentInvestigationListParams.LoginUserId);



                // Fetch query results
                var records = await _IncidentInvestigationRepository.DownloadDataInvestigationReject(incidentInvestigationListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentInvestigationListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from u in _context.UserMaster
                                     join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where u.UserId == incidentInvestigationListParams.LoginUserId
                                     select new { u.UserId, u.UserName, Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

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
                await _errorLogService.LogErrorAsync(incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "DownloadData - Investigation", ex.Message, ex.StackTrace, incidentInvestigationListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentApprovalPendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {
                var recordList = await _IncidentInvestigationRepository.GetIncidentApprovalById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);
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

        public async Task<Result> GetIncidentInvestigationCompleted(IncidentInvestigationListParams incidentInvestigationListParams)
        {
            try
            {

                await _eventLogService.LogEventAsync(incidentInvestigationListParams.HeaderFacilityId, "", incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "GetIncidentInvestigationPending", "Viewed the Get Incident Investigation", incidentInvestigationListParams.LoginUserId);


                var paginatedResponse = await _IncidentInvestigationRepository.GetIncidentInvestigationcomplete(incidentInvestigationListParams);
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
                await _errorLogService.LogErrorAsync(incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "GetIncidentInvestigationPending - Service", ex.Message, ex.StackTrace, incidentInvestigationListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }

        }

        public async Task<Result> GetIncidentInvestigationDetailsPendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId,bool IsDeletedIncident)
        {
            try
            {
                var recordList = await _IncidentInvestigationRepository.GetIncidentInvestigationpendingById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);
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

        public async Task<Result> GetIncidentInvestigationPending(IncidentInvestigationListParams incidentInvestigationListParams)
        {
            try
            {

                await _eventLogService.LogEventAsync(incidentInvestigationListParams.HeaderFacilityId, "", incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "GetIncidentInvestigationPending", "Viewed the Get Incident Investigation", incidentInvestigationListParams.LoginUserId);


                var paginatedResponse = await _IncidentInvestigationRepository.GetIncidentInvestigation(incidentInvestigationListParams);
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
                await _errorLogService.LogErrorAsync(incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "GetIncidentInvestigationPending - Service", ex.Message, ex.StackTrace, incidentInvestigationListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentInvestigationPendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId,bool IsDeletedIncident)
        {
            try
            {
                var recordList = await _IncidentInvestigationRepository.GetIncidentDetailspendingById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);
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

        public async Task<Result> GetIncidentInvestigationRejected(IncidentInvestigationListParams incidentInvestigationListParams)
        {
            try
            {

                await _eventLogService.LogEventAsync(incidentInvestigationListParams.HeaderFacilityId, "", incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "GetIncidentInvestigationPending", "Viewed the Get Incident Investigation", incidentInvestigationListParams.LoginUserId);


                var paginatedResponse = await _IncidentInvestigationRepository.GetIncidentInvestigationreject(incidentInvestigationListParams);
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
                await _errorLogService.LogErrorAsync(incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "GetIncidentInvestigationPending - Service", ex.Message, ex.StackTrace, incidentInvestigationListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetOpinionInvestigationById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {
                var recordList = await _IncidentInvestigationRepository.GetOpinionInvestigationById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get Incident By Incident No", $"Searched for Incident No -  {recordList.IncidentNo} ", (int)LoginUserId);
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

        public async Task<Result> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {


                var loadList = await _IncidentInvestigationRepository.PageLoadData( ModuleId, (int)MenuId, (int)LoginUserId, HeaderFacilityId);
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
                await _errorLogService.LogErrorAsync(ModuleId, (int)MenuId, "IncidentInvestigation", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> UpdateIncidentInvestigation(InvestigationUpdate investigationUpdate, List<IFormFile> attachments)
        {
            try
            {

                var createdRecord = await _IncidentInvestigationRepository.UpdateIncidentInvestigation(investigationUpdate);
                //Attachment checking to store
                if (attachments != null)
                {
                    var incidentInvestigationId = createdRecord.IncidentInvestigationId;
                    var incidentId = createdRecord.IncidentId;
                    var savedAttachments = new List<InvestigationAttachment>();
                    var folderPath = Path.Combine("Attachments", "Incident", "IncidentInvestigation");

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
                        var attachment = new InvestigationAttachment
                        {
                            IncidentInvestigationId = incidentInvestigationId,
                            IncidentId = incidentId,
                            OriginalFileName = originalFileName,
                            AutogenFileName = savedFileName,
                            AutogenFilePath = savedPath,
                            FilePath = orgFilePath,
                            IsDelete = false
                        };
                        savedAttachments.Add(attachment);
                    }
                    // Save attachment metadata in the database
                    var result = await _IncidentInvestigationRepository.SaveAttachmentsAsync(savedAttachments, investigationUpdate.incidentInvestigationMaster.LoginUserId, investigationUpdate.incidentInvestigationMaster.ModuleId, investigationUpdate.incidentInvestigationMaster.MenuId);
                }

                long eventId = _eventLogService.LogEvent(
    investigationUpdate.incidentInvestigationMaster.FacilityId, // Assuming FacilityId is long
    createdRecord.IncidentId.ToString(), // Convert IncidentId to string
    investigationUpdate.incidentInvestigationMaster.ModuleId,
    investigationUpdate.incidentInvestigationMaster.MenuId,
    "Update",
    $"Updated Report Incident: {createdRecord.IncidentNo}", // This automatically calls ToString() for string interpolation
    investigationUpdate.incidentInvestigationMaster.LoginUserId
);

                return new Result
                {
                    Status = Status.Success,
                    Message = Message.Update,
                    Data = new { createdRecord.IncidentId }
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(investigationUpdate.incidentInvestigationMaster.ModuleId, investigationUpdate.incidentInvestigationMaster.MenuId, "Update Brief Incident - Service", "Update Brief Incident", ex.Message, investigationUpdate.incidentInvestigationMaster.LoginUserId);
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


        public async Task<Result> CreateInvestigationEvent(InvestigationEventSequence investigationEventSequence)
        {
            try
            {
                long eventId = _eventLogService.LogEvent(0, "", investigationEventSequence.ModuleId, investigationEventSequence.MenuId, "Create", $"Created Event: {investigationEventSequence.Activity}", investigationEventSequence.LoginUserId);

                // Check for existing facility by code
                var existingTab = await _context.InvestigationEventSequence.Where(x => x.IsDelete == false && x.EventSequenceId == investigationEventSequence.EventSequenceId).FirstOrDefaultAsync();

                if (existingTab != null)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Failure,
                        Data = existingTab.Activity
                    };
                }


                var createdTab = await _IncidentInvestigationRepository.CreateInvestigationEvent(investigationEventSequence);
                // var UserId = facility.LoginUserId;


                //_context.Entry(facility).State = EntityState.Added;
                // _context.AddAuditLogs(eventId, UserId);
                //await _context.SaveChangesAsync();

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = investigationEventSequence
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(investigationEventSequence.ModuleId, investigationEventSequence.MenuId, "Event", "Create Event", ex.Message, investigationEventSequence.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteInvestigationEvent(int EventSequenceId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
             .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existingEvent = await (from um in _context.InvestigationEventSequence
                   .Where(u => u.EventSequenceId == EventSequenceId)
                   .DefaultIfEmpty()
                                       select um).FirstOrDefaultAsync();
            // var existingFacility = await _facilityRepository.DeleteFacility(facilityId, LoginUserId,moduleId,menuId);
            if (existingEvent == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = EventSequenceId.ToString()

                };
            }

            try
            {
                var originalValues = _context.Entry(existingEvent).OriginalValues.Clone();

                existingEvent.IsDelete = true;
                await _IncidentInvestigationRepository.DeleteInvestigationEvent(EventSequenceId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(EventSequenceId, "", moduleId, MenuId, "Delete", $"Deleted Tab - {existingEvent.Activity}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = EventSequenceId.ToString()

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Tab", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetAllEventSequence(EventSequenceListParams eventSequenceListParams)
        {
            try
            {


                var paginatedResponse = await _IncidentInvestigationRepository.GetAllEventSequence(eventSequenceListParams);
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
                    await _eventLogService.LogEventAsync(eventSequenceListParams.HeaderFacility, "", eventSequenceListParams.ModuleId, eventSequenceListParams.MenuId, "Get All EventSequence", "Searched for All EventSequence", eventSequenceListParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(eventSequenceListParams.ModuleId, eventSequenceListParams.MenuId, "GetAllEventSequence", ex.Message, ex.StackTrace, eventSequenceListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetEventSequenceById(int IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            var existingEventSequence = (from a in _context.IncidentInvestigationMaster
                                         join b in _context.InvestigationEventSequence
                                         on a.IncidentInvestigationId equals b.IncidentInvestigationId
                                         where a.IncidentId == IncidentId
                                         select new InvestigationEventSequence
                                         {
                                             EventSequenceId = b.EventSequenceId,
                                             EventDate = b.EventDate,
                                             Activity = b.Activity
                                         }).ToList();
            if (existingEventSequence == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            try
            {
                var EventSequence = await _IncidentInvestigationRepository.GetEventSequencebyID(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get EventSequence By Id", $"Searched for EventSequence", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = EventSequence
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "EventSequence", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetAllEventSequenceOrderBy(EventSequenceListParams eventSequenceListParams)
        {
            try
            {


                var paginatedResponse = await _IncidentInvestigationRepository.GetAllEventSequenceOrderBy(eventSequenceListParams);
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
                    await _eventLogService.LogEventAsync(eventSequenceListParams.HeaderFacility, "", eventSequenceListParams.ModuleId, eventSequenceListParams.MenuId, "Get All EventSequence", "Searched for All EventSequence", eventSequenceListParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(eventSequenceListParams.ModuleId, eventSequenceListParams.MenuId, "GetAllEventSequenceOrderBy", ex.Message, ex.StackTrace, eventSequenceListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateRejectInvestigation(IncidentInvestigationMaster incidentInvestigationMaster)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingTab = await _context.IncidentInvestigationMaster.FindAsync(incidentInvestigationMaster.IncidentInvestigationId);
                //long eventId = _eventLogService.LogEvent(0, "",facility.ModuleId, facility.MenuId, "Update", $"Update facility Button Clicked for {facility.FacilityName}", facility.LoginUserId);

                // Call the repository to update the facility and capture the modified entity
                var updatedTab = await _IncidentInvestigationRepository.UpdateRejectInvestigation(incidentInvestigationMaster);
                if (updatedTab == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                var olduserdata = existingTab.Clone();
                // _context.AddAuditLogs(eventId, facility.LoginUserId, updatedFacility,facility);
                //await _context.SaveChangesAsync(); // Save the audit logs

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(incidentInvestigationMaster.IncidentInvestigationId, "", incidentInvestigationMaster.ModuleId, incidentInvestigationMaster.MenuId, "Update", $"Updated facility for {incidentInvestigationMaster.IncidentInvestigationId}", incidentInvestigationMaster.LoginUserId);
                _context.AddAuditLogs(eventId, incidentInvestigationMaster.IncidentInvestigationId, "", incidentInvestigationMaster.ModuleId, incidentInvestigationMaster.MenuId, incidentInvestigationMaster.LoginUserId, olduserdata, incidentInvestigationMaster);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = incidentInvestigationMaster
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationMaster.ModuleId, incidentInvestigationMaster.MenuId, "UpdateInvestigation - Service",
                    ex.Message, ex.StackTrace, incidentInvestigationMaster.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateIncidentInvestigation(InvestigationUpdate investigationUpdate, List<IFormFile> attachments)
        {
            try
            {


                var createdRecord = await _IncidentInvestigationRepository.CreateIncidentInvestigation(investigationUpdate);
                //Attachment checking to store
                if (attachments != null)
                {
                    var incidentId = createdRecord.IncidentId;
                    var IncidentInvestigationId = createdRecord.IncidentInvestigationId;
                    var savedAttachments = new List<InvestigationAttachment>();
                    var folderPath = Path.Combine("Attachments", "Incident", "IncidentInvestigation");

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
                        var attachment = new InvestigationAttachment
                        {
                            IncidentInvestigationId= IncidentInvestigationId,
                            IncidentId = incidentId,
                            OriginalFileName = originalFileName,
                            AutogenFileName = savedFileName,
                            AutogenFilePath = savedPath,
                            FilePath = orgFilePath,
                            IsDelete = false
                        };
                        savedAttachments.Add(attachment);
                    }
                    // Save attachment metadata in the database
                    var result = await _IncidentInvestigationRepository.SaveAttachmentsAsync(savedAttachments, investigationUpdate.incidentInvestigationMaster.LoginUserId, investigationUpdate.incidentInvestigationMaster.ModuleId, investigationUpdate.incidentInvestigationMaster.MenuId);
                }

                long eventId = _eventLogService.LogEvent(investigationUpdate.incidentInvestigationMaster.FacilityId, createdRecord.IncidentNo, investigationUpdate.incidentInvestigationMaster.ModuleId, investigationUpdate.incidentInvestigationMaster.MenuId, "Create", $"Created Report Incident: {createdRecord.IncidentNo}", investigationUpdate.incidentInvestigationMaster.LoginUserId);

                return new Result
                {
                    Status = Status.Success,
                    Message = Message.Add,
                    Data = new { createdRecord.IncidentNo }
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(investigationUpdate.incidentInvestigationMaster.ModuleId, investigationUpdate.incidentInvestigationMaster.MenuId, "Create Incident Investigation - Service", "Create Incident Investigation", ex.Message, investigationUpdate.incidentInvestigationMaster.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "NoIncidentNumber")
                {
                    msg = Message.NoIncidentNumber;
                    status = Status.Success;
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

        public async Task<Result> GetIncidentInvestigationDetailsCompletedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {
                var recordList = await _IncidentInvestigationRepository.GetIncidentInvestigationcompletedById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get Incident By Incident No", $"Searched for Incident No -  {recordList.incidentInvestigationMaster.IncidentNumber} ", (int)LoginUserId);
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

        public async Task<Result> GetIncidentApprovalCompletedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {
                var recordList = await _IncidentInvestigationRepository.GetIncidentApprovalCompletedById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);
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

        public async Task<Result> GetIncidentInvestigationDetailsRejectedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId,bool IsDeletedIncident)
        {
            try
            {
                var recordList = await _IncidentInvestigationRepository.GetIncidentInvestigationrejectedById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get Incident By Incident No", $"Searched for Incident No -  {recordList.incidentInvestigationMaster.IncidentNo} ", (int)LoginUserId);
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

        public async Task<Result> GetIncidentApprovalRejectedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {
                var recordList = await _IncidentInvestigationRepository.GetIncidentApprovalrejectedById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);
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

        public async Task<Result> GetMainCategoryFormBuilderById(MainCategoryQuestionsParams mainCategoryQuestionsParams)
        {
            try
            {
                string menuName = await(from um in _context.Menu
                .Where(u => u.MenuId == mainCategoryQuestionsParams.MenuId)
                                        select um.MenuName).FirstOrDefaultAsync();

                var formBuilderList = await _mainCategoryQuestionsRepository.GetFormBuilderDatabyID(mainCategoryQuestionsParams);

                await _eventLogService.LogEventAsync(mainCategoryQuestionsParams.HeaderFacilityId, "", mainCategoryQuestionsParams.PageModuleId, mainCategoryQuestionsParams.PageMenuId, "Get Main Category Form Builder By Id", $"Searched for Main Category Form Builder - {menuName} ", mainCategoryQuestionsParams.LoginUserId);

                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = formBuilderList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mainCategoryQuestionsParams.PageModuleId, mainCategoryQuestionsParams.PageMenuId, "Form Builder", "Get Form Builder By Id - Service", ex.Message, mainCategoryQuestionsParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetSubCategoryFormBuilderById(SubCategoryQuestionsParams subCategoryQuestionsParams)
        {
            try
            {
                string menuName = await(from um in _context.Menu
                .Where(u => u.MenuId == subCategoryQuestionsParams.MenuId)
                                        select um.MenuName).FirstOrDefaultAsync();

                var formBuilderList = await _subCategoryQuestionsRepository.GetFormBuilderDatabyID(subCategoryQuestionsParams);

                await _eventLogService.LogEventAsync(subCategoryQuestionsParams.HeaderFacilityId, "", subCategoryQuestionsParams.PageModuleId, subCategoryQuestionsParams.PageMenuId, "Get Sub Category Form Builder By Id", $"Searched for Main Category Form Builder - {menuName} ", subCategoryQuestionsParams.LoginUserId);

                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = formBuilderList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(subCategoryQuestionsParams.PageModuleId, subCategoryQuestionsParams.PageMenuId, "Form Builder", "Get Sub Category Form Builder By Id - Service", ex.Message, subCategoryQuestionsParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentDetailFormBuilderById(IncidentDetailQuestionsParams incidentDetailQuestionsParams)
        {
            try
            {
                string menuName = await(from um in _context.Menu
                .Where(u => u.MenuId == incidentDetailQuestionsParams.MenuId)
                                        select um.MenuName).FirstOrDefaultAsync();

                var formBuilderList = await _incidentDetailQuestionsRepository.GetFormBuilderDatabyID(incidentDetailQuestionsParams);

                await _eventLogService.LogEventAsync(incidentDetailQuestionsParams.HeaderFacilityId, "", incidentDetailQuestionsParams.PageModuleId, incidentDetailQuestionsParams.PageMenuId, "Get Incident Detail Form Builder By Id", $"Searched for Main Category Form Builder - {menuName} ", incidentDetailQuestionsParams.LoginUserId);

                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = formBuilderList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentDetailQuestionsParams.PageModuleId, incidentDetailQuestionsParams.PageMenuId, "Form Builder", "Get Incident Detail Form Builder By Id - Service", ex.Message, incidentDetailQuestionsParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentInvestigationRejectionById(long IncidentId, long LoginUserId, int ModuleId, int MenuId,bool IsDeletedIncident)
        {
            try
            {
                var recordList = await _IncidentInvestigationRepository.GetincidentInvestigationRejectionHistoryById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                var incidentNo = recordList.FirstOrDefault()?.IncidentNo;
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get Incident By Incident No", $"Searched for Incident No -  {incidentNo} ", (int)LoginUserId);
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
    }
}
