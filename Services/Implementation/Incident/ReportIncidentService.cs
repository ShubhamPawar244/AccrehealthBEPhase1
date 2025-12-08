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
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using WebAPI.Services.Implementation.Common;

namespace WebAPI.Services.Implementation.Incident
{
    public class ReportIncidentService : IReportIncidentService
    {
        private readonly IReportIncidentRepo _reportIncidentRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public ReportIncidentService(AppDbContext context, IReportIncidentRepo reportIncidentRepository, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _reportIncidentRepository = reportIncidentRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        public async Task<Result> BriefPageLoadData()
        {
            try
            {


                var loadList = await _reportIncidentRepository.BriefPageLoadData();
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
                await _errorLogService.LogErrorAsync(1, 1, "Brief Incident", "PageLoadData - Service", ex.Message, 2);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> BriefLoadDesignation(int DepartmentId)
        {
            try
            {


                var loadList = await _reportIncidentRepository.BriefLoadDesignation(DepartmentId);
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
                await _errorLogService.LogErrorAsync(1, 1, "Brief Incident", "BriefLoadDesignation - Service", ex.Message, 2);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> BriefLoadStaff(int FacilityId)
        {
            try
            {


                var loadList = await _reportIncidentRepository.BriefLoadStaff(FacilityId);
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
                await _errorLogService.LogErrorAsync(1, 1, "Brief Incident", "BriefLoadStaff - Service", ex.Message, 2);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> CreateBriefIncident(BriefIncidentSave briefIncidentSave, List<IFormFile> attachments)
        {
            try
            {


                var createdRole = await _reportIncidentRepository.CreateBriefIncident(briefIncidentSave);
                //Attachment checking to store
                if (attachments != null)
                {
                    var incidentId = briefIncidentSave.reportIncident.IncidentId;
                    var savedAttachments = new List<ReportIncidentAttachment>();
                    var folderPath = Path.Combine("Attachments", "Incident", "BriefIncident");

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
                        var attachment = new ReportIncidentAttachment
                        {
                            IncidentId = incidentId,
                            OriginalFileName = originalFileName,
                            AutogenFileName = savedFileName,
                            AutogenFilePath = savedPath,
                            OriginalFilePath = orgFilePath,
                            IsDelete = false
                        };
                        savedAttachments.Add(attachment);
                    }
                    // Save attachment metadata in the database
                    var result = await _reportIncidentRepository.SaveAttachmentsAsync(savedAttachments, briefIncidentSave.reportIncident.LoginUserId, briefIncidentSave.reportIncident.ModuleId, briefIncidentSave.reportIncident.MenuId);
                }

                long eventId = _eventLogService.LogEvent(1, briefIncidentSave.reportIncident.IncidentNo, briefIncidentSave.reportIncident.ModuleId, briefIncidentSave.reportIncident.MenuId, "Create", $"Created Brief Incident: {briefIncidentSave.reportIncident.IncidentNo}", briefIncidentSave.reportIncident.LoginUserId);

                return new Result
                {
                    Status = Status.Success,
                    Message = Message.Add,
                    Data = new { briefIncidentSave.reportIncident.IncidentNo}
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(briefIncidentSave.reportIncident.ModuleId, briefIncidentSave.reportIncident.MenuId, "Create Brief Incident - Service", "Create Brief Incident", ex.Message, briefIncidentSave.reportIncident.LoginUserId);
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

        public async Task<Result> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {


                var loadList = await _reportIncidentRepository.PageLoadData( ModuleId, (int)MenuId, (int)LoginUserId, HeaderFacilityId);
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
                await _errorLogService.LogErrorAsync(ModuleId, (int)MenuId, "ReportIncident", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetSavedIncidents(ReportIncidentListParams reportIncidentListParams)
        {
            try
            {

                await _eventLogService.LogEventAsync(reportIncidentListParams.HeaderFacility, "", reportIncidentListParams.ModuleId, reportIncidentListParams.MenuId, "Get Saved Incidents", "Viewed the Report Incident Screen", reportIncidentListParams.LoginUserId);


                var paginatedResponse = await _reportIncidentRepository.GetSavedIncidents(reportIncidentListParams);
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
                await _errorLogService.LogErrorAsync(reportIncidentListParams.ModuleId, reportIncidentListParams.MenuId, "GetSavedIncident - Service", ex.Message, ex.StackTrace, reportIncidentListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateReportIncident(ReportIncidentSave reportIncidentSave, List<IFormFile> attachments)
        {
            try
            {


                var createdRecord = await _reportIncidentRepository.CreateReportIncident(reportIncidentSave);
                //Attachment checking to store
                if (attachments != null)
                {
                    var incidentId = createdRecord.IncidentId;
                    var savedAttachments = new List<ReportIncidentAttachment>();
                    var folderPath = Path.Combine("Attachments", "Incident", "ReportIncident");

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
                        var attachment = new ReportIncidentAttachment
                        {
                            IncidentId = incidentId,
                            OriginalFileName = originalFileName,
                            AutogenFileName = savedFileName,
                            AutogenFilePath = savedPath,
                            OriginalFilePath = orgFilePath,
                            IsDelete = false
                        };
                        savedAttachments.Add(attachment);
                    }
                    // Save attachment metadata in the database
                    var result = await _reportIncidentRepository.SaveAttachmentsAsync(savedAttachments, reportIncidentSave.reportIncident.LoginUserId, reportIncidentSave.reportIncident.ModuleId, reportIncidentSave.reportIncident.MenuId);
                }

                long eventId = _eventLogService.LogEvent(reportIncidentSave.reportIncident.FacilityId??0, createdRecord.IncidentNo, reportIncidentSave.reportIncident.ModuleId, reportIncidentSave.reportIncident.MenuId, "Create", $"Created Report Incident: {createdRecord.IncidentNo}", reportIncidentSave.reportIncident.LoginUserId);

                return new Result
                {
                    Status = Status.Success,
                    Message = Message.Add,
                    Data = new { createdRecord.IncidentNo }
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reportIncidentSave.reportIncident.ModuleId, reportIncidentSave.reportIncident.MenuId, "Create Brief Incident - Service", "Create Brief Incident", ex.Message, reportIncidentSave.reportIncident.LoginUserId);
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

        public async Task<Result> GetIncidentById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {
                var recordList = await _reportIncidentRepository.GetIncidentById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);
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

        public async Task<Result> UpdateReportIncident(ReportIncidentSave reportIncidentSave, List<IFormFile> attachments)
        {
            try
            {

                var createdRecord = await _reportIncidentRepository.UpdateReportIncident(reportIncidentSave);
                //Attachment checking to store
                if (attachments != null)
                {
                    var incidentId = createdRecord.IncidentId;
                    var savedAttachments = new List<ReportIncidentAttachment>();
                    var folderPath = Path.Combine("Attachments", "Incident", "ReportIncident");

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
                        var attachment = new ReportIncidentAttachment
                        {
                            IncidentId = incidentId,
                            OriginalFileName = originalFileName,
                            AutogenFileName = savedFileName,
                            AutogenFilePath = savedPath,
                            OriginalFilePath = orgFilePath,
                            IsDelete = false
                        };
                        savedAttachments.Add(attachment);
                    }
                    // Save attachment metadata in the database
                    var result = await _reportIncidentRepository.SaveAttachmentsAsync(savedAttachments, reportIncidentSave.reportIncident.LoginUserId, reportIncidentSave.reportIncident.ModuleId, reportIncidentSave.reportIncident.MenuId);
                }

                long eventId = _eventLogService.LogEvent(reportIncidentSave.reportIncident.FacilityId ?? 0, createdRecord.IncidentNo, reportIncidentSave.reportIncident.ModuleId, reportIncidentSave.reportIncident.MenuId, "Update", $"Updated Report Incident: {createdRecord.IncidentNo}", reportIncidentSave.reportIncident.LoginUserId);

                return new Result
                {
                    Status = Status.Success,
                    Message = Message.Update,
                    Data = new { createdRecord.IncidentNo }
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reportIncidentSave.reportIncident.ModuleId, reportIncidentSave.reportIncident.MenuId, "Update Brief Incident - Service", "Update Brief Incident", ex.Message, reportIncidentSave.reportIncident.LoginUserId);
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

        //public async Task<Result> UpdateApplicationRole(MM_ApplicationRole mM_ApplicationRole)
        //{
        //    using var transaction = await _context.Database.BeginTransactionAsync();
        //    try
        //    {
        //        // Step 1: Fetch existing Application Role
        //        var existingRole = await _context.ApplicationRole.FindAsync(mM_ApplicationRole.RoleId);
        //        if (existingRole == null)
        //        {
        //            return new Result
        //            {
        //                Message = Message.NoRecord,
        //                Status = Status.Failure,
        //                Data = null
        //            };
        //        }

        //        // Step 2: Log the update event
        //        long eventId = _eventLogService.LogEvent(2, "",mM_ApplicationRole.ModuleId, mM_ApplicationRole.MenuId, "Update", $"Updated Application Role for {mM_ApplicationRole.ApplicationRole}", mM_ApplicationRole.LoginUserId);

        //        // Step 3: Delegate the update to the repository
        //        var result = await _applicationRoleRepository.UpdateApplicationRole(mM_ApplicationRole);

        //        //_context.Entry(existingRole).CurrentValues.SetValues(mM_ApplicationRole);
        //        //_context.Entry(existingRole).State = EntityState.Modified;

        //        // Step 4: Capture audit logs only once the repository updates are done
        //        //_context.AddAuditLogs(eventId, mM_ApplicationRole.LoginUserId);
        //        await _context.SaveChangesAsync();

        //        // Step 5: Commit transaction
        //        await transaction.CommitAsync();

        //        return new Result
        //        {
        //            Status = Status.Success,
        //            Message = Message.Update,
        //            Data = new { mM_ApplicationRole.RoleId, mM_ApplicationRole.ApplicationRole }
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        // Rollback transaction in case of an error
        //        await transaction.RollbackAsync();

        //        // Log the error
        //        await _errorLogService.LogErrorAsync(mM_ApplicationRole.ModuleId, mM_ApplicationRole.MenuId, "UpdateApplicationRole - Service", ex.Message, ex.StackTrace, mM_ApplicationRole.LoginUserId);

        //        return new Result
        //        {
        //            Message = Message.Failure,
        //            Status = Status.Failure,
        //            Data = null
        //        };
        //    }
        //}

        public async Task<Result> DiscardIncident(long IncidentId, long LoginUserId, int MenuId)
        {
            //var existingReportIncident = await _context.ReportIncident
            //                                    .FirstOrDefaultAsync(i => i.IncidentId == IncidentId);

            //if (existingReportIncident == null)
            //{
            //    return new Result
            //    {
            //        Message = Message.NoRecord,
            //        Status = Status.Failure,
            //        Data = null
            //    };
            //}

            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            try
            {

                var result = await _reportIncidentRepository.DiscardIncident(IncidentId, LoginUserId, moduleId, MenuId);

                // Step 3: Log the delete event
                long eventId = _eventLogService.LogEvent(1,result.IncidentNo, moduleId, MenuId, "Discard", $"Discarded Report Incident - {result.IncidentNo}", (int)LoginUserId);

                // Step 4: Return success result
                return new Result
                {
                    Status = Status.Success,
                    Message = Message.Delete,
                    Data = new { result.IncidentNo }
                };
            }
            catch (Exception ex)
            {
                // Log the error
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DiscardIncident - Service", ex.Message, ex.StackTrace, (int)LoginUserId);

                // Return failure result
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
