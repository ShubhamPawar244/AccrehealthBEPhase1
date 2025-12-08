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
    public class IncidentOpinionService:IIncidentOpinionService
    {
        private readonly IIncidentOpinionRepo _IncidentOpinionRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public IncidentOpinionService(AppDbContext context, IIncidentOpinionRepo IncidentOpinionRepository, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _IncidentOpinionRepository = IncidentOpinionRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        public async Task<Result> DownloadDataIncidentOpinionComplete(IncidentOpinionListParams incidentOpinionListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentOpinionListParams.HeaderFacilityId, "", incidentOpinionListParams.ModuleId, incidentOpinionListParams.MenuId, "DownloadData", "Initiated Staff records download", incidentOpinionListParams.LoginUserId);



                // Fetch query results
                var records = await _IncidentOpinionRepository.DownloadDataIncidentOpinionComplete(incidentOpinionListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentOpinionListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await(from u in _context.UserMaster
                                    join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                    join c in _context.Company on f.CompanyId equals c.CompanyId
                                    where u.UserId == incidentOpinionListParams.LoginUserId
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
                await _errorLogService.LogErrorAsync(incidentOpinionListParams.ModuleId, incidentOpinionListParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, incidentOpinionListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadDataIncidentOpinionPending(IncidentOpinionListParams incidentOpinionListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentOpinionListParams.HeaderFacilityId, "", incidentOpinionListParams.ModuleId, incidentOpinionListParams.MenuId, "DownloadData", "Initiated Staff records download", incidentOpinionListParams.LoginUserId);



                // Fetch query results
                var records = await _IncidentOpinionRepository.DownloadDataIncidentOpinionPending(incidentOpinionListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentOpinionListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await(from u in _context.UserMaster
                                    join f in _context.Facility on u.DefaultFacilityId equals f.FacilityId
                                    join c in _context.Company on f.CompanyId equals c.CompanyId
                                    where u.UserId == incidentOpinionListParams.LoginUserId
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
                await _errorLogService.LogErrorAsync(incidentOpinionListParams.ModuleId, incidentOpinionListParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, incidentOpinionListParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentApprovalPendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _IncidentOpinionRepository.GetIncidentApprovalById(IncidentId, LoginUserId, ModuleId, MenuId);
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

        public async Task<Result> GetIncidentOpinionComplete(IncidentOpinionListParams incidentOpinionListParams)
        {
            try
            {

                await _eventLogService.LogEventAsync(incidentOpinionListParams.HeaderFacilityId, "", incidentOpinionListParams.ModuleId, incidentOpinionListParams.MenuId, "GetIncidentInvestigationPending", "Viewed the Get Incident Investigation", incidentOpinionListParams.LoginUserId);


                var paginatedResponse = await _IncidentOpinionRepository.GetIncidentOpinionComplete(incidentOpinionListParams);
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
                await _errorLogService.LogErrorAsync(incidentOpinionListParams.ModuleId, incidentOpinionListParams.MenuId, "GetIncidentOpinionComplete - Service", ex.Message, ex.StackTrace, incidentOpinionListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentOpinionCompletedById(long OpinionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _IncidentOpinionRepository.GetIncidentOpinionCompletedById(OpinionId, LoginUserId, ModuleId, MenuId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get Incident By Opinion No", $"Searched for Opinion No -  {recordList.OpinionNo} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Incident By OpinionNo", $"Search By Id - {OpinionId}", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentOpinionDetailsPendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _IncidentOpinionRepository.GetIncidentOpinionpendingById(IncidentId, LoginUserId, ModuleId, MenuId);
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

        public async Task<Result> GetIncidentOpinionPending(IncidentOpinionListParams incidentOpinionListParams)
        {
            try
            {

                await _eventLogService.LogEventAsync(incidentOpinionListParams.HeaderFacilityId, "", incidentOpinionListParams.ModuleId, incidentOpinionListParams.MenuId, "GetIncidentInvestigationPending", "Viewed the Get Incident Investigation", incidentOpinionListParams.LoginUserId);


                var paginatedResponse = await _IncidentOpinionRepository.GetIncidentOpinionPending(incidentOpinionListParams);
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
                await _errorLogService.LogErrorAsync(incidentOpinionListParams.ModuleId, incidentOpinionListParams.MenuId, "GetIncidentOpinionPending - Service", ex.Message, ex.StackTrace, incidentOpinionListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentOpinionPendingtabById(long OpinionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var recordList = await _IncidentOpinionRepository.GetIncidentOpinionPendingtabById(OpinionId, LoginUserId, ModuleId, MenuId);
                if (recordList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                await _eventLogService.LogEventAsync(0, "", ModuleId, MenuId, "Get Incident By Opinion No", $"Searched for Opinion No -  {recordList.OpinionNo} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = recordList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Incident By OpinionNo", $"Search By Id - {OpinionId}", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> PageLoadOpinionData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {


                var loadList = await _IncidentOpinionRepository.PageLoadOpinionData( ModuleId, (int)MenuId, (int)LoginUserId, HeaderFacilityId);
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

        public async Task<Result> UpdateOpinionPending(IncidentOpinion incidentOpinion)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingTab = await _context.IncidentOpinion.FindAsync(incidentOpinion.OpinionId);
                //long eventId = _eventLogService.LogEvent(0, "",facility.ModuleId, facility.MenuId, "Update", $"Update facility Button Clicked for {facility.FacilityName}", facility.LoginUserId);

                // Call the repository to update the facility and capture the modified entity
                var updatedTab = await _IncidentOpinionRepository.UpdateOpinionPending(incidentOpinion);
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
                long eventId = _eventLogService.LogEvent(incidentOpinion.OpinionId, "", incidentOpinion.ModuleId, incidentOpinion.MenuId, "Update", $"Updated facility for {incidentOpinion.OpinionNo}", incidentOpinion.LoginUserId);
                _context.AddAuditLogs(eventId, incidentOpinion.OpinionId, "", incidentOpinion.ModuleId, incidentOpinion.MenuId, incidentOpinion.LoginUserId, olduserdata, incidentOpinion);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = incidentOpinion
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentOpinion.ModuleId, incidentOpinion.MenuId, "UpdateTab - Service",
                    ex.Message, ex.StackTrace, incidentOpinion.LoginUserId);

                await transaction.RollbackAsync();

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
