using System.Linq;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq.Expressions;
using WebAPI.Models.Incident;
using WebAPI.Respository.Implementation.Incident;
using WebAPI.Helpers.Common;
using WebAPI.Models.MainMaster;

namespace WebAPI.Services.Implementation.Incident
{
    public class IncidentSubMasterService : IIncidentSubMasterService
    {
        private readonly IIncidentSubMasterRepo _incidentSubMasterRepo;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public IncidentSubMasterService(IIncidentSubMasterRepo incidentSubMasterRepo, AppDbContext context, IEventLogService eventLogService, IErrorLogService errorLogService)
        {
            _incidentSubMasterRepo = incidentSubMasterRepo;
            _context = context;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        public async Task<Result> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            int moduleId = await (from um in _context.Menu
                      .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            try
            {

                var Incident = await _incidentSubMasterRepo.PageLoadData(LoginUserId, moduleId, (int)MenuId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = Incident
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, (int)MenuId, "IncidentSubMaster", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        #region Reference Number
        public async Task<Result> GetAllIncidentReferenceNumber(IncidentRefNoParams incidentSubMasterParams)
        {
            try
            {
                var paginatedResponse = await _incidentSubMasterRepo.GetAllIncidentReferenceNumber(incidentSubMasterParams);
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
                    await _eventLogService.LogEventAsync(incidentSubMasterParams.HeaderFacility, "", incidentSubMasterParams.ModuleId, incidentSubMasterParams.MenuId, "Get All Incident Sub Master", "Searched for All Incident Sub Master", incidentSubMasterParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(incidentSubMasterParams.ModuleId, incidentSubMasterParams.MenuId, "GetAllIncidentReferenceNumber", ex.Message, ex.StackTrace, incidentSubMasterParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> CreateIncidentReferenceNumber(IM_IncidentReferenceNo incidentReferenceNo)
        {
            try
            {
                if (string.IsNullOrEmpty(incidentReferenceNo.FacilityIds))
                {
                    return new Result
                    {
                        Message = Message.FacilityNull,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Check for existing records and create new ones for each facility
                var createdRecords = await _incidentSubMasterRepo.CreateIncidentReferenceNumber(incidentReferenceNo);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.IRNExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(created.FacilityId, "", created.ModuleId, created.MenuId, "Create", $"Created Incident Reference Number: {created.IncidentReferenceNo}", created.LoginUserId);
                }

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = createdRecords
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentReferenceNo.ModuleId, incidentReferenceNo.MenuId, "CreateIncidentReferenceNo", "IncidentReferenceNo", ex.Message, incidentReferenceNo.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "FacilityNull")
                {
                    msg = Message.FacilityNull;
                    status = Status.Success;
                }
                else if (msg == "FacilityInvalid")
                {
                    msg = Message.FacilityInvalid;
                    status = Status.Success;
                }
                else if (msg == "Exist")
                {
                    msg = Message.IRNExist;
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


        public async Task<Result> GetIncidentReferenceNumberById(int IncidentReferenceId, long LoginUserId, int MenuId)
        {

            var existing = await (from ca in _context.IncidentReferenceNo
           .Where(u => u.IncidentReferenceId == IncidentReferenceId).DefaultIfEmpty()
                                    select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from ca in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                  select (int)ca.ModuleId).FirstOrDefaultAsync();

            try
            {
           //     string CategoryAffected = await (from ca in _context.CategoryAffected
           //.Where(u => u.CategoryAffectedId == CategoryAffectedId)
           //                                      select ca.CategoryAffected).FirstOrDefaultAsync();


                var CA = await _incidentSubMasterRepo.GetIncidentReferenceNumberById(IncidentReferenceId, LoginUserId, moduleId, MenuId);
                //await _eventLogService.LogEventAsync(existingCA.FacilityId, "", moduleId, MenuId, "Get Category Affected By Id", $"Searched for Category Affected {CategoryAffected} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "IncidentReferenceNumber", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateIncidentReferenceNumber(IM_IncidentReferenceNo incidentReferenceNo)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await _context.IncidentReferenceNo.FindAsync(incidentReferenceNo.IncidentReferenceId);
                var oldcadata = existing.Clone();

                var updated = await _incidentSubMasterRepo.UpdateIncidentReferenceNumber(incidentReferenceNo);
                if (updated == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(incidentReferenceNo.FacilityId, "", incidentReferenceNo.ModuleId, incidentReferenceNo.MenuId, "Update", $"Updated Incident Reference Number for {incidentReferenceNo.IncidentReferenceNo}", incidentReferenceNo.LoginUserId);
                _context.AddAuditLogs(eventId, incidentReferenceNo.FacilityId, "", incidentReferenceNo.ModuleId, incidentReferenceNo.MenuId, incidentReferenceNo.LoginUserId, oldcadata, incidentReferenceNo);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = incidentReferenceNo
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentReferenceNo.ModuleId, incidentReferenceNo.MenuId, "UpdateIncidentReferenceNo - Service",
                    ex.Message, ex.StackTrace, incidentReferenceNo.LoginUserId);

                await transaction.RollbackAsync();


                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "Exist")
                {
                    msg = Message.IRNExist;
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

        public async Task<Result> DeleteIncidentReferenceNumber(int IncidentReferenceId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existing = await (from ca in _context.IncidentReferenceNo
                   .Where(u => u.IncidentReferenceId == IncidentReferenceId)
                   .DefaultIfEmpty()
                                    select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = IncidentReferenceId

                };
            }

            try
            {
                //existingCA.IsDelete = true;
                await _incidentSubMasterRepo.DeleteIncidentReferenceNumber(IncidentReferenceId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(existing.FacilityId, "", moduleId, MenuId, "Delete", $"Deleted Incident Reference No - {existing.IncidentReferenceNo}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = existing.IncidentReferenceNo

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Incident Reference Number", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion

        #region Incident Type
        public async Task<Result> GetAllIncidentType(IncidentTypeParams incidentTypeParams)
        {
            try
            {
                var paginatedResponse = await _incidentSubMasterRepo.GetAllIncidentType(incidentTypeParams);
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
                    await _eventLogService.LogEventAsync(incidentTypeParams.HeaderFacility, "", incidentTypeParams.ModuleId, incidentTypeParams.MenuId, "Get All Incident Type", "Searched for Incident Type", incidentTypeParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(incidentTypeParams.ModuleId, incidentTypeParams.MenuId, "GetAllIncidentType", ex.Message, ex.StackTrace, incidentTypeParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentTypeById(int IncidentTypeId, long LoginUserId, int MenuId)
        {

            var existing = await (from ca in _context.IncidentType
           .Where(u => u.IncidentTypeId == IncidentTypeId).DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from ca in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                  select (int)ca.ModuleId).FirstOrDefaultAsync();

            try
            {
                //     string CategoryAffected = await (from ca in _context.CategoryAffected
                //.Where(u => u.CategoryAffectedId == CategoryAffectedId)
                //                                      select ca.CategoryAffected).FirstOrDefaultAsync();


                var CA = await _incidentSubMasterRepo.GetIncidentTypeById(IncidentTypeId, LoginUserId, moduleId, MenuId);
                //await _eventLogService.LogEventAsync(existingCA.FacilityId, "", moduleId, MenuId, "Get Category Affected By Id", $"Searched for Category Affected {CategoryAffected} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "IncidentTypeById", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateIncidentType(IncidentType incidentType)
        {
            try
            {
                if (string.IsNullOrEmpty(incidentType.FacilityIds))
                {
                    return new Result
                    {
                        Message = Message.FacilityNull,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Check for existing records and create new ones for each facility
                var createdRecords = await _incidentSubMasterRepo.CreateIncidentType(incidentType);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.IRNExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(created.FacilityId, "", created.ModuleId, created.MenuId, "Create", $"Created Incident Type: {created.IncidentTypeName}", created.LoginUserId);
                }

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = createdRecords
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentType.ModuleId, incidentType.MenuId, "CreateIncidentType", "IncidentType", ex.Message, incidentType.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "FacilityNull")
                {
                    msg = Message.FacilityNull;
                    status = Status.Success;
                }
                else if (msg == "FacilityInvalid")
                {
                    msg = Message.FacilityInvalid;
                    status = Status.Success;
                }
                else if (msg == "Exist")
                {
                    msg = Message.INTExist;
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

        public async Task<Result> UpdateIncidentType(IncidentType incidentType)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await _context.IncidentType.FindAsync(incidentType.IncidentTypeId);
                var oldcadata = existing.Clone();

                var updated = await _incidentSubMasterRepo.UpdateIncidentType(incidentType);
                if (updated == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(incidentType.FacilityId, "", incidentType.ModuleId, incidentType.MenuId, "Update", $"Updated Incident Type for {incidentType.IncidentTypeName}", incidentType.LoginUserId);
                _context.AddAuditLogs(eventId, incidentType.FacilityId, "", incidentType.ModuleId, incidentType.MenuId, incidentType.LoginUserId, oldcadata, incidentType);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = incidentType
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentType.ModuleId, incidentType.MenuId, "UpdateIncidentType - Service",
                    ex.Message, ex.StackTrace, incidentType.LoginUserId);

                await transaction.RollbackAsync();


                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "Exist")
                {
                    msg = Message.INTExist;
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

        public async Task<Result> DeleteIncidentType(int IncidentTypeId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existing = await (from ca in _context.IncidentType
                   .Where(u => u.IncidentTypeId == IncidentTypeId)
                   .DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = IncidentTypeId

                };
            }

            try
            {
                //existingCA.IsDelete = true;
                await _incidentSubMasterRepo.DeleteIncidentType(IncidentTypeId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(existing.FacilityId, "", moduleId, MenuId, "Delete", $"Deleted Incident Type - {existing.IncidentTypeId}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = existing.IncidentTypeName

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Incident Type", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> ReorderIncidentType(List<IncidentType> incidentTypes)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                //var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);
                //var oldcadata = existingCA.Clone();
                var reorderedData = await _incidentSubMasterRepo.ReorderIncidentType(incidentTypes);
                if (reorderedData == null || !reorderedData.Any())
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                //long eventId = _eventLogService.LogEvent(categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, "Update", $"Updated category affected for {categoryAffected.CategoryAffected}", categoryAffected.LoginUserId);
                //_context.AddAuditLogs(eventId, categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, categoryAffected.LoginUserId, oldcadata, categoryAffected);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = incidentTypes
                };
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Service",
                //    ex.Message, ex.StackTrace, categoryAffected.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadData(IncidentTypeParams incidentTypeParams, string downloadType = "pdf")
        {
            try
            {
                var records = await _incidentSubMasterRepo.DownloadData(incidentTypeParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentTypeParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == incidentTypeParams.HeaderFacility
                                     select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == incidentTypeParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    if (downloadType.Equals("PDF", StringComparison.OrdinalIgnoreCase))
                    {
                        var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company, UserName);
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
                    await _eventLogService.LogEventAsync(incidentTypeParams.HeaderFacility, "", incidentTypeParams.ModuleId, incidentTypeParams.MenuId, "DownloadData", $"Incident Type List Downloaded as {downloadType}", incidentTypeParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(incidentTypeParams.ModuleId, incidentTypeParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, incidentTypeParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        #endregion

        #region Harm Level
        public async Task<Result> GetAllHarmLevel(HarmLevelParams harmLevelParams)
        {
            try
            {
                var paginatedResponse = await _incidentSubMasterRepo.GetAllHarmLevel(harmLevelParams);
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
                    await _eventLogService.LogEventAsync(harmLevelParams.HeaderFacility, "", harmLevelParams.ModuleId, harmLevelParams.MenuId, "Get All Harm Level", "Searched for Harm Level", harmLevelParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(harmLevelParams.ModuleId, harmLevelParams.MenuId, "GetAllHarmLevel", ex.Message, ex.StackTrace, harmLevelParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentHarmLevelById(int IncidentHarmLevelId, long LoginUserId, int MenuId)
        {

            var existing = await (from ca in _context.IncidentHarmLevel
           .Where(u => u.IncidentHarmLevelId == IncidentHarmLevelId).DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from ca in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                  select (int)ca.ModuleId).FirstOrDefaultAsync();

            try
            {

                var CA = await _incidentSubMasterRepo.GetIncidentHarmLevelById(IncidentHarmLevelId, LoginUserId, moduleId, MenuId);
                //await _eventLogService.LogEventAsync(existingCA.FacilityId, "", moduleId, MenuId, "Get Category Affected By Id", $"Searched for Category Affected {CategoryAffected} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "GetIncidentHarmLevelId", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateIncidentHarmLevel(IM_IncidentHarmLevel incidentHarmLevel)
        {
            try
            {
                if (string.IsNullOrEmpty(incidentHarmLevel.FacilityIds))
                {
                    return new Result
                    {
                        Message = Message.FacilityNull,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Check for existing records and create new ones for each facility
                var createdRecords = await _incidentSubMasterRepo.CreateIncidentHarmLevel(incidentHarmLevel);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.IHLExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(created.FacilityId, "", created.ModuleId, created.MenuId, "Create", $"Created Harm Level: {created.IncidentHarmLevel}", created.LoginUserId);
                }

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = createdRecords
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentHarmLevel.ModuleId, incidentHarmLevel.MenuId, "CreateIncidentHarmLevel", "IncidentHarmLevel", ex.Message, incidentHarmLevel.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "FacilityNull")
                {
                    msg = Message.FacilityNull;
                    status = Status.Success;
                }
                else if (msg == "FacilityInvalid")
                {
                    msg = Message.FacilityInvalid;
                    status = Status.Success;
                }
                else if (msg == "Exist")
                {
                    msg = Message.IHLExist;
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

        public async Task<Result> UpdateIncidentHarmLevel(IM_IncidentHarmLevel incidentHarmLevel)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await _context.IncidentHarmLevel.FindAsync(incidentHarmLevel.IncidentHarmLevelId);
                var oldcadata = existing.Clone();

                var updated = await _incidentSubMasterRepo.UpdateIncidentHarmLevel(incidentHarmLevel);
                if (updated == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(incidentHarmLevel.FacilityId, "", incidentHarmLevel.ModuleId, incidentHarmLevel.MenuId, "Update", $"Updated Incident Harm Level for {incidentHarmLevel.IncidentHarmLevel}", incidentHarmLevel.LoginUserId);
                _context.AddAuditLogs(eventId, incidentHarmLevel.FacilityId, "", incidentHarmLevel.ModuleId, incidentHarmLevel.MenuId, incidentHarmLevel.LoginUserId, oldcadata, incidentHarmLevel);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = incidentHarmLevel
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentHarmLevel.ModuleId, incidentHarmLevel.MenuId, "UpdateIncidentHarmLevel - Service",
                    ex.Message, ex.StackTrace, incidentHarmLevel.LoginUserId);

                await transaction.RollbackAsync();


                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "Exist")
                {
                    msg = Message.IHLExist;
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

        public async Task<Result> DeleteIncidentHarmLevel(int IncidentHarmLevelId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existing = await (from ca in _context.IncidentHarmLevel
                   .Where(u => u.IncidentHarmLevelId == IncidentHarmLevelId)
                   .DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = IncidentHarmLevelId

                };
            }

            try
            {
                //existingCA.IsDelete = true;
                await _incidentSubMasterRepo.DeleteIncidentHarmLevel(IncidentHarmLevelId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(existing.FacilityId, "", moduleId, MenuId, "Delete", $"Deleted Incident Harm Level - {existing.IncidentHarmLevelId}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = existing.IncidentHarmLevel

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Incident Harm Level", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> ReorderIncidentHarmLevel(List<IM_IncidentHarmLevel> incidentHarmLevels)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                //var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);
                //var oldcadata = existingCA.Clone();
                var reorderedData = await _incidentSubMasterRepo.ReorderIncidentHarmLevel(incidentHarmLevels);
                if (reorderedData == null || !reorderedData.Any())
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                //long eventId = _eventLogService.LogEvent(categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, "Update", $"Updated category affected for {categoryAffected.CategoryAffected}", categoryAffected.LoginUserId);
                //_context.AddAuditLogs(eventId, categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, categoryAffected.LoginUserId, oldcadata, categoryAffected);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = incidentHarmLevels
                };
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Service",
                //    ex.Message, ex.StackTrace, categoryAffected.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> HarmLevelDownloadData(HarmLevelParams harmLevelParams, string downloadType = "pdf")
        {
            try
            {
                var records = await _incidentSubMasterRepo.HarmLevelDownloadData(harmLevelParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == harmLevelParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == harmLevelParams.HeaderFacility
                                     select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == harmLevelParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    if (downloadType.Equals("PDF", StringComparison.OrdinalIgnoreCase))
                    {
                        var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company, UserName);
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
                    await _eventLogService.LogEventAsync(harmLevelParams.HeaderFacility, "", harmLevelParams.ModuleId, harmLevelParams.MenuId, "DownloadData", $"Incident Harm Level List Downloaded as {downloadType}", harmLevelParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(harmLevelParams.ModuleId, harmLevelParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, harmLevelParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        #endregion

        #region Medication Harm Level
        public async Task<Result> GetAllMedicationHarmLevel(MedicationHarmLevelParams harmLevelParams)
        {
            try
            {
                var paginatedResponse = await _incidentSubMasterRepo.GetAllMedicationHarmLevel(harmLevelParams);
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
                    await _eventLogService.LogEventAsync(harmLevelParams.HeaderFacility, "", harmLevelParams.ModuleId, harmLevelParams.MenuId, "GetAllMedicationHarmLevel", "Searched for List", harmLevelParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(harmLevelParams.ModuleId, harmLevelParams.MenuId, "GetAllMedicationHarmLevel", ex.Message, ex.StackTrace, harmLevelParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentMedicationHarmLevelById(int IncidentMedicationHarmId, long LoginUserId, int MenuId)
        {

            var existing = await (from ca in _context.IncidentMedicationHarmLevel
           .Where(u => u.IncidentMedicationHarmId == IncidentMedicationHarmId).DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from ca in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                  select (int)ca.ModuleId).FirstOrDefaultAsync();

            try
            {

                var CA = await _incidentSubMasterRepo.GetIncidentMedicationHarmLevelById(IncidentMedicationHarmId, LoginUserId, moduleId, MenuId);
                //await _eventLogService.LogEventAsync(existingCA.FacilityId, "", moduleId, MenuId, "Get Category Affected By Id", $"Searched for Category Affected {CategoryAffected} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "GetIncidentMedicationHarmLevelById", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateIncidentMedicationHarmLevel(IM_IncidentMedicationHarmLevel incidentMedicationHarmLevel)
        {
            try
            {
                if (string.IsNullOrEmpty(incidentMedicationHarmLevel.FacilityIds))
                {
                    return new Result
                    {
                        Message = Message.FacilityNull,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Check for existing records and create new ones for each facility
                var createdRecords = await _incidentSubMasterRepo.CreateIncidentMedicationHarmLevel(incidentMedicationHarmLevel);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.IMHLExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(created.FacilityId, "", created.ModuleId, created.MenuId, "Create", $"Created Medication Harm Level: {created.IncidentMedicationHarmLevel}", created.LoginUserId);
                }

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = createdRecords
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentMedicationHarmLevel.ModuleId, incidentMedicationHarmLevel.MenuId, "CreateIncidentMedicationHarmLevel", "IncidentMedicationHarmLevel", ex.Message, incidentMedicationHarmLevel.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "FacilityNull")
                {
                    msg = Message.FacilityNull;
                    status = Status.Success;
                }
                else if (msg == "FacilityInvalid")
                {
                    msg = Message.FacilityInvalid;
                    status = Status.Success;
                }
                else if (msg == "Exist")
                {
                    msg = Message.IMHLExist;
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

        public async Task<Result> UpdateIncidentMedicationHarmLevel(IM_IncidentMedicationHarmLevel incidentMedicationHarmLevel)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await _context.IncidentMedicationHarmLevel.FindAsync(incidentMedicationHarmLevel.IncidentMedicationHarmId);
                var oldcadata = existing.Clone();

                var updated = await _incidentSubMasterRepo.UpdateIncidentMedicationHarmLevel(incidentMedicationHarmLevel);
                if (updated == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(incidentMedicationHarmLevel.FacilityId, "", incidentMedicationHarmLevel.ModuleId, incidentMedicationHarmLevel.MenuId, "Update", $"Updated Incident Medication Harm Level for {incidentMedicationHarmLevel.IncidentMedicationHarmLevel}", incidentMedicationHarmLevel.LoginUserId);
                _context.AddAuditLogs(eventId, incidentMedicationHarmLevel.FacilityId, "", incidentMedicationHarmLevel.ModuleId, incidentMedicationHarmLevel.MenuId, incidentMedicationHarmLevel.LoginUserId, oldcadata, incidentMedicationHarmLevel);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = incidentMedicationHarmLevel
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentMedicationHarmLevel.ModuleId, incidentMedicationHarmLevel.MenuId, "UpdateIncidentMedicationHarmLevel - Service",
                    ex.Message, ex.StackTrace, incidentMedicationHarmLevel.LoginUserId);

                await transaction.RollbackAsync();


                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "Exist")
                {
                    msg = Message.IMHLExist;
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

        public async Task<Result> DeleteIncidentMedicationHarmLevel(int IncidentMedicationHarmId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existing = await (from ca in _context.IncidentMedicationHarmLevel
                   .Where(u => u.IncidentMedicationHarmId == IncidentMedicationHarmId)
                   .DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = IncidentMedicationHarmId

                };
            }

            try
            {
                //existingCA.IsDelete = true;
                await _incidentSubMasterRepo.DeleteIncidentMedicationHarmLevel(IncidentMedicationHarmId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(existing.FacilityId, "", moduleId, MenuId, "Delete", $"Deleted Incident Medication Harm Level - {existing.IncidentMedicationHarmId}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = existing.IncidentMedicationHarmLevel

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Incident Medication Harm Level", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> ReorderIncidentMedicationHarmLevel(List<IM_IncidentMedicationHarmLevel> incidentMedicationHarmLevels)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                //var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);
                //var oldcadata = existingCA.Clone();
                var reorderedData = await _incidentSubMasterRepo.ReorderIncidentMedicationHarmLevel(incidentMedicationHarmLevels);
                if (reorderedData == null || !reorderedData.Any())
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                //long eventId = _eventLogService.LogEvent(categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, "Update", $"Updated category affected for {categoryAffected.CategoryAffected}", categoryAffected.LoginUserId);
                //_context.AddAuditLogs(eventId, categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, categoryAffected.LoginUserId, oldcadata, categoryAffected);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = incidentMedicationHarmLevels
                };
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Service",
                //    ex.Message, ex.StackTrace, categoryAffected.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> MedicationHarmlevelDownloadData(MedicationHarmLevelParams medicationHarmLevelParams, string downloadType = "pdf")
        {
            try
            {
                var records = await _incidentSubMasterRepo.MedicationHarmlevelDownloadData(medicationHarmLevelParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == medicationHarmLevelParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == medicationHarmLevelParams.HeaderFacility
                                     select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == medicationHarmLevelParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    if (downloadType.Equals("PDF", StringComparison.OrdinalIgnoreCase))
                    {
                        var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company, UserName);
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
                    await _eventLogService.LogEventAsync(medicationHarmLevelParams.HeaderFacility, "", medicationHarmLevelParams.ModuleId, medicationHarmLevelParams.MenuId, "DownloadData", $"Medication Incident Harm Level List Downloaded as {downloadType}", medicationHarmLevelParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(medicationHarmLevelParams.ModuleId, medicationHarmLevelParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, medicationHarmLevelParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        #endregion

        #region Contributing Main Factor
        public async Task<Result> GetAllContributingMainFactor(MainFactorParams mainFactorParams)
        {
            try
            {
                var paginatedResponse = await _incidentSubMasterRepo.GetAllContributingMainFactor(mainFactorParams);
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
                    await _eventLogService.LogEventAsync(mainFactorParams.HeaderFacility, "", mainFactorParams.ModuleId, mainFactorParams.MenuId, "GetAllContributingMainFactor", "Searched for All Data", mainFactorParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(mainFactorParams.ModuleId, mainFactorParams.MenuId, "GetAllContributingMainFactor", ex.Message, ex.StackTrace, mainFactorParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> GetAllMainFactor(MainFactorParams mainFactorParams)
        {
            try
            {
                var paginatedResponse = await _incidentSubMasterRepo.GetAllMainFactor(mainFactorParams);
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
                    await _eventLogService.LogEventAsync(mainFactorParams.HeaderFacility, "", mainFactorParams.ModuleId, mainFactorParams.MenuId, "GetAllMainFactor", "Searched for All Data", mainFactorParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(mainFactorParams.ModuleId, mainFactorParams.MenuId, "GetAllContributingMainFactor", ex.Message, ex.StackTrace, mainFactorParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> GetContributingMainFactorById(int MainFactorId, long LoginUserId, int MenuId)
        {

            var existing = await (from ca in _context.ContributingFactor
           .Where(u => u.MainFactorId == MainFactorId).DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from ca in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                  select (int)ca.ModuleId).FirstOrDefaultAsync();

            try
            {
               
                var CA = await _incidentSubMasterRepo.GetContributingMainFactorById(MainFactorId, LoginUserId, moduleId, MenuId);
                //await _eventLogService.LogEventAsync(existingCA.FacilityId, "", moduleId, MenuId, "Get Category Affected By Id", $"Searched for Category Affected {CategoryAffected} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "GetContributingMainFactorById", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateContributingMainFactor(IM_ContributingFactor contributingFactor)
        {
            try
            {
                if (string.IsNullOrEmpty(contributingFactor.FacilityIds))
                {
                    return new Result
                    {
                        Message = Message.FacilityNull,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Check for existing records and create new ones for each facility
                var createdRecords = await _incidentSubMasterRepo.CreateContributingMainFactor(contributingFactor);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.CMFExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(created.FacilityId, "", created.ModuleId, created.MenuId, "CreateContributingMainFactor", $"Created : {created.ContributingFactor}", created.LoginUserId);
                }

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = createdRecords
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(contributingFactor.ModuleId, contributingFactor.MenuId, "CreateContributingMainFactor", "Main Factor", ex.Message, contributingFactor.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "FacilityNull")
                {
                    msg = Message.FacilityNull;
                    status = Status.Success;
                }
                else if (msg == "FacilityInvalid")
                {
                    msg = Message.FacilityInvalid;
                    status = Status.Success;
                }
                else if (msg == "Exist")
                {
                    msg = Message.CMFExist;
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

        public async Task<Result> UpdateContributingMainFactor(IM_ContributingFactor contributingFactor)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await _context.ContributingFactor.FindAsync(contributingFactor.MainFactorId);
                var olddata = existing.Clone();

                var updated = await _incidentSubMasterRepo.UpdateContributingMainFactor(contributingFactor);
                if (updated == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(contributingFactor.FacilityId, "", contributingFactor.ModuleId, contributingFactor.MenuId, "UpdateContributingMainFactor", $"Updated for {contributingFactor.ContributingFactor}", contributingFactor.LoginUserId);
                _context.AddAuditLogs(eventId, contributingFactor.FacilityId, "", contributingFactor.ModuleId, contributingFactor.MenuId, contributingFactor.LoginUserId, olddata, contributingFactor);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = contributingFactor
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(contributingFactor.ModuleId, contributingFactor.MenuId, "UpdateContributingMainFactor - Service",
                    ex.Message, ex.StackTrace, contributingFactor.LoginUserId);

                await transaction.RollbackAsync();


                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "Exist")
                {
                    msg = Message.CMFExist;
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

        public async Task<Result> DeleteContributingMainFactor(int MainFactorId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existing = await (from ca in _context.ContributingFactor
                   .Where(u => u.MainFactorId == MainFactorId)
                   .DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = MainFactorId

                };
            }

            try
            {
                //existingCA.IsDelete = true;
                await _incidentSubMasterRepo.DeleteContributingMainFactor(MainFactorId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(existing.FacilityId, "", moduleId, MenuId, "DeleteContributingMainFactor", $"Deleted - {existing.ContributingFactor}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = existing.ContributingFactor

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "ContributingMainFactor", "DeleteContributingMainFactor", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> MainFactorDownloadData(MainFactorParams mainFactorParams, string downloadType = "pdf")
        {
            try
            {
                var records = await _incidentSubMasterRepo.MainFactorDownloadData(mainFactorParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == mainFactorParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == mainFactorParams.HeaderFacility
                                     select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == mainFactorParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    if (downloadType.Equals("PDF", StringComparison.OrdinalIgnoreCase))
                    {
                        var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company, UserName);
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
                    await _eventLogService.LogEventAsync(mainFactorParams.HeaderFacility, "", mainFactorParams.ModuleId, mainFactorParams.MenuId, "MainFactorDownloadData", $"List Downloaded as {downloadType}", mainFactorParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(mainFactorParams.ModuleId, mainFactorParams.MenuId, "MainFactorDownloadData - Service", ex.Message, ex.StackTrace, mainFactorParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> ReorderContributingMainFactor(List<IM_ContributingFactor> contributingFactors)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                //var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);
                //var oldcadata = existingCA.Clone();
                var reorderedData = await _incidentSubMasterRepo.ReorderContributingMainFactor(contributingFactors);
                if (reorderedData == null || !reorderedData.Any())
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                //long eventId = _eventLogService.LogEvent(categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, "Update", $"Updated category affected for {categoryAffected.CategoryAffected}", categoryAffected.LoginUserId);
                //_context.AddAuditLogs(eventId, categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, categoryAffected.LoginUserId, oldcadata, categoryAffected);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = contributingFactors
                };
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Service",
                //    ex.Message, ex.StackTrace, categoryAffected.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        #endregion

        #region Contributing Sub Factor
        public async Task<Result> GetAllContributingSubFactor(SubFactorParams subFactorParams)
        {
            try
            {
                var paginatedResponse = await _incidentSubMasterRepo.GetAllContributingSubFactor(subFactorParams);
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
                    await _eventLogService.LogEventAsync(subFactorParams.HeaderFacility, "", subFactorParams.ModuleId, subFactorParams.MenuId, "GetAllContributingSubFactor", "Searched for All Data", subFactorParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(subFactorParams.ModuleId, subFactorParams.MenuId, "GetAllContributingSubFactor", ex.Message, ex.StackTrace, subFactorParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetContributingSubFactorById(int SubFactorId, long LoginUserId, int MenuId)
        {

            var existing = await (from ca in _context.ContributingSubFactor
           .Where(u => u.SubFactorId == SubFactorId).DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from ca in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                  select (int)ca.ModuleId).FirstOrDefaultAsync();

            try
            {

                var CA = await _incidentSubMasterRepo.GetContributingSubFactorById(SubFactorId, LoginUserId, moduleId, MenuId);
                //await _eventLogService.LogEventAsync(existingCA.FacilityId, "", moduleId, MenuId, "Get Category Affected By Id", $"Searched for Category Affected {CategoryAffected} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "GetContributingSubFactorById", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateContributingSubFactor(IM_ContributingSubFactor contributingSubFactor)
        {
            try
            {
                if (string.IsNullOrEmpty(contributingSubFactor.FacilityIds))
                {
                    return new Result
                    {
                        Message = Message.FacilityNull,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Check for existing records and create new ones for each facility
                var createdRecords = await _incidentSubMasterRepo.CreateContributingSubFactor(contributingSubFactor);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.CSFExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(created.FacilityId, "", created.ModuleId, created.MenuId, "CreateContributingSubFactor", $"Created : {created.ContributingSubFactor}", created.LoginUserId);
                }

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = createdRecords
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(contributingSubFactor.ModuleId, contributingSubFactor.MenuId, "CreateContributingSubFactor", "Sub Factor", ex.Message, contributingSubFactor.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "FacilityNull")
                {
                    msg = Message.FacilityNull;
                    status = Status.Success;
                }
                else if (msg == "FacilityInvalid")
                {
                    msg = Message.FacilityInvalid;
                    status = Status.Success;
                }
                else if (msg == "Exist")
                {
                    msg = Message.CSFExist;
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

        public async Task<Result> UpdateContributingSubFactor(IM_ContributingSubFactor contributingSubFactor)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await _context.ContributingSubFactor.FindAsync(contributingSubFactor.SubFactorId);
                var olddata = existing.Clone();

                var updated = await _incidentSubMasterRepo.UpdateContributingSubFactor(contributingSubFactor);
                if (updated == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(contributingSubFactor.FacilityId, "", contributingSubFactor.ModuleId, contributingSubFactor.MenuId, "UpdateContributingSubFactor", $"Updated for {contributingSubFactor.ContributingSubFactor}", contributingSubFactor.LoginUserId);
                _context.AddAuditLogs(eventId, contributingSubFactor.FacilityId, "", contributingSubFactor.ModuleId, contributingSubFactor.MenuId, contributingSubFactor.LoginUserId, olddata, contributingSubFactor);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = contributingSubFactor
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(contributingSubFactor.ModuleId, contributingSubFactor.MenuId, "UpdateContributingSubFactor - Service",
                    ex.Message, ex.StackTrace, contributingSubFactor.LoginUserId);

                await transaction.RollbackAsync();


                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "Exist")
                {
                    msg = Message.CSFExist;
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

        public async Task<Result> DeleteContributingSubFactor(int SubFactorId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existing = await (from ca in _context.ContributingSubFactor
                   .Where(u => u.SubFactorId == SubFactorId)
                   .DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = SubFactorId

                };
            }

            try
            {
                //existingCA.IsDelete = true;
                await _incidentSubMasterRepo.DeleteContributingSubFactor(SubFactorId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(existing.FacilityId, "", moduleId, MenuId, "DeleteContributingSubFactor", $"Deleted - {existing.ContributingSubFactor}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = existing.ContributingSubFactor

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "ContributingSubFactor", "DeleteContributingSubFactor", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> SubFactorDownloadData(SubFactorParams subFactorParams, string downloadType = "pdf")
        {
            try
            {
                var records = await _incidentSubMasterRepo.SubFactorDownloadData(subFactorParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == subFactorParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == subFactorParams.HeaderFacility
                                     select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == subFactorParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    if (downloadType.Equals("PDF", StringComparison.OrdinalIgnoreCase))
                    {
                        var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company, UserName);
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
                    await _eventLogService.LogEventAsync(subFactorParams.HeaderFacility, "", subFactorParams.ModuleId, subFactorParams.MenuId, "SubFactorDownloadData", $"List Downloaded as {downloadType}", subFactorParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(subFactorParams.ModuleId, subFactorParams.MenuId, "SubFactorDownloadData - Service", ex.Message, ex.StackTrace, subFactorParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> ReorderContributingSubFactor(List<IM_ContributingSubFactor> contributingSubFactors)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                //var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);
                //var oldcadata = existingCA.Clone();
                var reorderedData = await _incidentSubMasterRepo.ReorderContributingSubFactor(contributingSubFactors);
                if (reorderedData == null || !reorderedData.Any())
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                //long eventId = _eventLogService.LogEvent(categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, "Update", $"Updated category affected for {categoryAffected.CategoryAffected}", categoryAffected.LoginUserId);
                //_context.AddAuditLogs(eventId, categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, categoryAffected.LoginUserId, oldcadata, categoryAffected);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = contributingSubFactors
                };
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Service",
                //    ex.Message, ex.StackTrace, categoryAffected.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        #endregion

        #region Level of Staff Negligence
        public async Task<Result> GetAllStaffNegligence(StaffNegligenceParams staffNegligenceParams)
        {
            try
            {
                var paginatedResponse = await _incidentSubMasterRepo.GetAllStaffNegligence(staffNegligenceParams);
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
                    await _eventLogService.LogEventAsync(staffNegligenceParams.HeaderFacility, "", staffNegligenceParams.ModuleId, staffNegligenceParams.MenuId, "GetAllStaffNegligence", "Searched for List", staffNegligenceParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(staffNegligenceParams.ModuleId, staffNegligenceParams.MenuId, "GetAllStaffNegligence", ex.Message, ex.StackTrace, staffNegligenceParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetStaffNegligenceById(int StaffNegligenceId, long LoginUserId, int MenuId)
        {

            var existing = await (from ca in _context.StaffNegligence
           .Where(u => u.StaffNegligenceId == StaffNegligenceId).DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from ca in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                  select (int)ca.ModuleId).FirstOrDefaultAsync();

            try
            {

                var CA = await _incidentSubMasterRepo.GetStaffNegligenceById(StaffNegligenceId, LoginUserId, moduleId, MenuId);
                //await _eventLogService.LogEventAsync(existingCA.FacilityId, "", moduleId, MenuId, "Get Category Affected By Id", $"Searched for Category Affected {CategoryAffected} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "GetStaffNegligenceById", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateStaffNegligence(StaffNegligence staffNegligence)
        {
            try
            {
                if (string.IsNullOrEmpty(staffNegligence.FacilityIds))
                {
                    return new Result
                    {
                        Message = Message.FacilityNull,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Check for existing records and create new ones for each facility
                var createdRecords = await _incidentSubMasterRepo.CreateStaffNegligence(staffNegligence);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.ISNLExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(created.FacilityId, "", created.ModuleId, created.MenuId, "Create", $"Created Staff Negligence: {created.StaffNegligenceLevel}", created.LoginUserId);
                }

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = createdRecords
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffNegligence.ModuleId, staffNegligence.MenuId, "CreateStaffNegligence", "StaffNegligenceLevel", ex.Message, staffNegligence.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "FacilityNull")
                {
                    msg = Message.FacilityNull;
                    status = Status.Success;
                }
                else if (msg == "FacilityInvalid")
                {
                    msg = Message.FacilityInvalid;
                    status = Status.Success;
                }
                else if (msg == "Exist")
                {
                    msg = Message.ISNLExist;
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

        public async Task<Result> UpdateStaffNegligence(StaffNegligence staffNegligence)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await _context.StaffNegligence.FindAsync(staffNegligence.StaffNegligenceId);
                var oldcadata = existing.Clone();

                var updated = await _incidentSubMasterRepo.UpdateStaffNegligence(staffNegligence);
                if (updated == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(staffNegligence.FacilityId, "", staffNegligence.ModuleId, staffNegligence.MenuId, "Update", $"Updated Incident Medication Harm Level for {staffNegligence.StaffNegligenceLevel}", staffNegligence.LoginUserId);
                _context.AddAuditLogs(eventId, staffNegligence.FacilityId, "", staffNegligence.ModuleId, staffNegligence.MenuId, staffNegligence.LoginUserId, oldcadata, staffNegligence);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = staffNegligence
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffNegligence.ModuleId, staffNegligence.MenuId, "UpdateStaffNegligenceLevel - Service",
                    ex.Message, ex.StackTrace, staffNegligence.LoginUserId);

                await transaction.RollbackAsync();


                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "Exist")
                {
                    msg = Message.ISNLExist;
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

        public async Task<Result> DeleteStaffNegligence(int StaffNegligenceId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existing = await (from ca in _context.StaffNegligence
                   .Where(u => u.StaffNegligenceId == StaffNegligenceId)
                   .DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = StaffNegligenceId

                };
            }

            try
            {
                //existingCA.IsDelete = true;
                await _incidentSubMasterRepo.DeleteStaffNegligence(StaffNegligenceId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(existing.FacilityId, "", moduleId, MenuId, "Delete", $"Deleted Staff Negligence Level - {existing.StaffNegligenceLevel}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = existing.StaffNegligenceLevel

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Incident Staff Negligence Level", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> ReorderStaffNegligence(List<StaffNegligence> staffNegligences)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                //var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);
                //var oldcadata = existingCA.Clone();
                var reorderedData = await _incidentSubMasterRepo.ReorderStaffNegligence(staffNegligences);
                if (reorderedData == null || !reorderedData.Any())
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                //long eventId = _eventLogService.LogEvent(categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, "Update", $"Updated category affected for {categoryAffected.CategoryAffected}", categoryAffected.LoginUserId);
                //_context.AddAuditLogs(eventId, categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, categoryAffected.LoginUserId, oldcadata, categoryAffected);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = staffNegligences
                };
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Service",
                //    ex.Message, ex.StackTrace, categoryAffected.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> StaffNegligenceDownloadData(StaffNegligenceParams staffNegligenceParams, string downloadType = "pdf")
        {
            try
            {
                var records = await _incidentSubMasterRepo.StaffNegligenceDownloadData(staffNegligenceParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == staffNegligenceParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == staffNegligenceParams.HeaderFacility
                                     select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == staffNegligenceParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    if (downloadType.Equals("PDF", StringComparison.OrdinalIgnoreCase))
                    {
                        var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company, UserName);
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
                    await _eventLogService.LogEventAsync(staffNegligenceParams.HeaderFacility, "", staffNegligenceParams.ModuleId, staffNegligenceParams.MenuId, "DownloadData", $"Staff Negligence List Downloaded as {downloadType}", staffNegligenceParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(staffNegligenceParams.ModuleId, staffNegligenceParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, staffNegligenceParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        #endregion

        #region Report To External Body
        public async Task<Result> GetAllReportToExternalBody(ReportToExternalBodyParams reportToExternalBodyParams)
        {
            try
            {
                var paginatedResponse = await _incidentSubMasterRepo.GetAllReportToExternalBody(reportToExternalBodyParams);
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
                    await _eventLogService.LogEventAsync(reportToExternalBodyParams.HeaderFacility, "", reportToExternalBodyParams.ModuleId, reportToExternalBodyParams.MenuId, "GetAllReportToExternalBody", "Searched for List", reportToExternalBodyParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(reportToExternalBodyParams.ModuleId, reportToExternalBodyParams.MenuId, "GetAllStaffNegligence", ex.Message, ex.StackTrace, reportToExternalBodyParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetReportToExternalBodyById(int ExternalBodyId, long LoginUserId, int MenuId)
        {

            var existing = await (from ca in _context.ReportToExternalBody
           .Where(u => u.ExternalBodyId == ExternalBodyId).DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from ca in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                  select (int)ca.ModuleId).FirstOrDefaultAsync();

            try
            {

                var CA = await _incidentSubMasterRepo.GetReportToExternalBodyById(ExternalBodyId, LoginUserId, moduleId, MenuId);
                //await _eventLogService.LogEventAsync(existingCA.FacilityId, "", moduleId, MenuId, "Get Category Affected By Id", $"Searched for Category Affected {CategoryAffected} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "GetReportToExternalBodyById", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateReportToExternalBody(ReportToExternalBody reportToExternalBody)
        {
            try
            {
                if (string.IsNullOrEmpty(reportToExternalBody.FacilityIds))
                {
                    return new Result
                    {
                        Message = Message.FacilityNull,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Check for existing records and create new ones for each facility
                var createdRecords = await _incidentSubMasterRepo.CreateReportToExternalBody(reportToExternalBody);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.IEBExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(created.FacilityId, "", created.ModuleId, created.MenuId, "CreateReportToExternalBody", $"Created : {created.ExternalBodyId}", created.LoginUserId);
                }

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = createdRecords
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reportToExternalBody.ModuleId, reportToExternalBody.MenuId, "CreateReportToExternalBody", "ReportToExternalBody", ex.Message, reportToExternalBody.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "FacilityNull")
                {
                    msg = Message.FacilityNull;
                    status = Status.Success;
                }
                else if (msg == "FacilityInvalid")
                {
                    msg = Message.FacilityInvalid;
                    status = Status.Success;
                }
                else if (msg == "Exist")
                {
                    msg = Message.IEBExist;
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

        public async Task<Result> UpdateReportToExternalBody(ReportToExternalBody reportToExternalBody)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await _context.ReportToExternalBody.FindAsync(reportToExternalBody.ExternalBodyId);
                var oldcadata = existing.Clone();

                var updated = await _incidentSubMasterRepo.UpdateReportToExternalBody(reportToExternalBody);
                if (updated == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(reportToExternalBody.FacilityId, "", reportToExternalBody.ModuleId, reportToExternalBody.MenuId, "Update", $"Updated External Body for {reportToExternalBody.ExternalBody}", reportToExternalBody.LoginUserId);
                _context.AddAuditLogs(eventId, reportToExternalBody.FacilityId, "", reportToExternalBody.ModuleId, reportToExternalBody.MenuId, reportToExternalBody.LoginUserId, oldcadata, reportToExternalBody);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = reportToExternalBody
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reportToExternalBody.ModuleId, reportToExternalBody.MenuId, "UpdateReportToExternalBody - Service",
                    ex.Message, ex.StackTrace, reportToExternalBody.LoginUserId);

                await transaction.RollbackAsync();


                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "Exist")
                {
                    msg = Message.IEBExist;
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

        public async Task<Result> DeleteReportToExternalBody(int ExternalBodyId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existing = await (from ca in _context.ReportToExternalBody
                   .Where(u => u.ExternalBodyId == ExternalBodyId)
                   .DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = ExternalBodyId

                };
            }

            try
            {
                //existingCA.IsDelete = true;
                await _incidentSubMasterRepo.DeleteReportToExternalBody(ExternalBodyId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(existing.FacilityId, "", moduleId, MenuId, "Delete", $"Deleted External Body - {existing.ExternalBody}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = existing.ExternalBody

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Incident External Body", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> ReorderReportToExternalBody(List<ReportToExternalBody> reportToExternalBody)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                //var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);
                //var oldcadata = existingCA.Clone();
                var reorderedData = await _incidentSubMasterRepo.ReorderReportToExternalBody(reportToExternalBody);
                if (reorderedData == null || !reorderedData.Any())
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                //long eventId = _eventLogService.LogEvent(categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, "Update", $"Updated category affected for {categoryAffected.CategoryAffected}", categoryAffected.LoginUserId);
                //_context.AddAuditLogs(eventId, categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, categoryAffected.LoginUserId, oldcadata, categoryAffected);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = reportToExternalBody
                };
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Service",
                //    ex.Message, ex.StackTrace, categoryAffected.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        #endregion

        #region Common Setup Sub Master
        public async Task<Result> GetCommonSetupSubMaster(CommonSetupParams commonSetupParams)
        {
            try
            {
                var paginatedResponse = await _incidentSubMasterRepo.GetCommonSetupSubMaster(commonSetupParams);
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
                    await _eventLogService.LogEventAsync(commonSetupParams.HeaderFacility, "", commonSetupParams.ModuleId, commonSetupParams.MenuId, "GetCommonSetupSubMaster", "Searched for List", commonSetupParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(commonSetupParams.ModuleId, commonSetupParams.MenuId, "GetCommonSetupSubMaster", ex.Message, ex.StackTrace, commonSetupParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> SubmitCommonSetupSubMaster(CommonSetupSubMaster commonSetupSubMaster)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await _context.CommonSetupSubMaster.FindAsync(commonSetupSubMaster.CommonSetupId);
                var oldcadata = existing.Clone();

                var updated = await _incidentSubMasterRepo.SubmitCommonSetupSubMaster(commonSetupSubMaster);
                if (updated == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(commonSetupSubMaster.HeaderFacilityId, "", commonSetupSubMaster.ModuleId, commonSetupSubMaster.MenuId, "Update", $"Updated Common Setup Sub Master", commonSetupSubMaster.LoginUserId);
                _context.AddAuditLogs(eventId, commonSetupSubMaster.HeaderFacilityId, "", commonSetupSubMaster.ModuleId, commonSetupSubMaster.MenuId, commonSetupSubMaster.LoginUserId, oldcadata, commonSetupSubMaster);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = commonSetupSubMaster
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(commonSetupSubMaster.ModuleId, commonSetupSubMaster.MenuId, "UpdateReportToExternalBody - Service",
                    ex.Message, ex.StackTrace, commonSetupSubMaster.LoginUserId);

                await transaction.RollbackAsync();


                var msg = ex.Message;
                var status = Status.Failure;
                return new Result
                {
                    Message = msg,
                    Status = status,
                    Data = null
                };
            }
        }
        #endregion

        #region JAWDA Incident Level
        public async Task<Result> GetAllJAWDAIncidentLevel(JAWDAParams jAWDAParams)
        {
            try
            {
                var paginatedResponse = await _incidentSubMasterRepo.GetAllJAWDAIncidentLevel(jAWDAParams);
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
                    await _eventLogService.LogEventAsync(jAWDAParams.HeaderFacility, "", jAWDAParams.ModuleId, jAWDAParams.MenuId, "GetAllJAWDAIncidentLevel", "Searched for List", jAWDAParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(jAWDAParams.ModuleId, jAWDAParams.MenuId, "GetAllJAWDAIncidentLevel", ex.Message, ex.StackTrace, jAWDAParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetJAWDAIncidentLevelById(int JAWDALevelId, long LoginUserId, int MenuId)
        {

            var existing = await (from ca in _context.JAWDAIncidentLevel
           .Where(u => u.JAWDALevelId == JAWDALevelId).DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from ca in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                  select (int)ca.ModuleId).FirstOrDefaultAsync();

            try
            {

                var CA = await _incidentSubMasterRepo.GetJAWDAIncidentLevelById(JAWDALevelId, LoginUserId, moduleId, MenuId);
                //await _eventLogService.LogEventAsync(existingCA.FacilityId, "", moduleId, MenuId, "Get Category Affected By Id", $"Searched for Category Affected {CategoryAffected} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "GetJAWDAIncidentLevelById", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateJAWDAIncidentLevel(JAWDAIncidentLevel jAWDAIncidentLevel)
        {
            try
            {
                if (string.IsNullOrEmpty(jAWDAIncidentLevel.FacilityIds))
                {
                    return new Result
                    {
                        Message = Message.FacilityNull,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Check for existing records and create new ones for each facility
                var createdRecords = await _incidentSubMasterRepo.CreateJAWDAIncidentLevel(jAWDAIncidentLevel);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.IJLExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(created.FacilityId, "", created.ModuleId, created.MenuId, "CreateJAWDAIncidentLevel", $"Created : {created.JAWDALevel}", created.LoginUserId);
                }

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = createdRecords
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(jAWDAIncidentLevel.ModuleId, jAWDAIncidentLevel.MenuId, "CreateJAWDAIncidentLevel", "JAWDAIncidentLevel", ex.Message, jAWDAIncidentLevel.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "FacilityNull")
                {
                    msg = Message.FacilityNull;
                    status = Status.Success;
                }
                else if (msg == "FacilityInvalid")
                {
                    msg = Message.FacilityInvalid;
                    status = Status.Success;
                }
                else if (msg == "Exist")
                {
                    msg = Message.IJLExist;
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

        public async Task<Result> UpdateJAWDAIncidentLevel(JAWDAIncidentLevel jAWDAIncidentLevel)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await _context.JAWDAIncidentLevel.FindAsync(jAWDAIncidentLevel.JAWDALevelId);
                var oldcadata = existing.Clone();

                var updated = await _incidentSubMasterRepo.UpdateJAWDAIncidentLevel(jAWDAIncidentLevel);
                if (updated == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(jAWDAIncidentLevel.FacilityId, "", jAWDAIncidentLevel.ModuleId, jAWDAIncidentLevel.MenuId, "Update", $"Updated JAWDAIncidentLevel for {jAWDAIncidentLevel.JAWDALevel}", jAWDAIncidentLevel.LoginUserId);
                _context.AddAuditLogs(eventId, jAWDAIncidentLevel.FacilityId, "", jAWDAIncidentLevel.ModuleId, jAWDAIncidentLevel.MenuId, jAWDAIncidentLevel.LoginUserId, oldcadata, jAWDAIncidentLevel);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = jAWDAIncidentLevel
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(jAWDAIncidentLevel.ModuleId, jAWDAIncidentLevel.MenuId, "UpdateJAWDAIncidentLevel - Service",
                    ex.Message, ex.StackTrace, jAWDAIncidentLevel.LoginUserId);

                await transaction.RollbackAsync();


                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "Exist")
                {
                    msg = Message.IJLExist;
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

        public async Task<Result> DeleteJAWDAIncidentLevel(int JAWDALevelId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existing = await (from ca in _context.JAWDAIncidentLevel
                   .Where(u => u.JAWDALevelId == JAWDALevelId)
                   .DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = JAWDALevelId

                };
            }

            try
            {
                //existingCA.IsDelete = true;
                await _incidentSubMasterRepo.DeleteJAWDAIncidentLevel(JAWDALevelId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(existing.FacilityId, "", moduleId, MenuId, "Delete", $"Deleteed JAWDAIncidentLevel - {existing.JAWDALevel}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = existing.JAWDALevel

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Incident External Body", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> ReorderJAWDAIncidentLevel(List<JAWDAIncidentLevel> jAWDAIncidentLevels)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                //var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);
                //var oldcadata = existingCA.Clone();
                var reorderedData = await _incidentSubMasterRepo.ReorderJAWDAIncidentLevel(jAWDAIncidentLevels);
                if (reorderedData == null || !reorderedData.Any())
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                //long eventId = _eventLogService.LogEvent(categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, "Update", $"Updated category affected for {categoryAffected.CategoryAffected}", categoryAffected.LoginUserId);
                //_context.AddAuditLogs(eventId, categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, categoryAffected.LoginUserId, oldcadata, categoryAffected);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = jAWDAIncidentLevels
                };
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Service",
                //    ex.Message, ex.StackTrace, categoryAffected.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion

        #region  Clinical Non Clinical
        public async Task<Result> GetClinicalNonClinicalDefinition(CNCParams cNCParams)
        {
            try
            {
                var paginatedResponse = await _incidentSubMasterRepo.GetClinicalNonClinicalDefinition(cNCParams);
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
                    await _eventLogService.LogEventAsync(cNCParams.HeaderFacility, "", cNCParams.ModuleId, cNCParams.MenuId, "GetClinicalNonClinicalDefinition", "Searched for List", cNCParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(cNCParams.ModuleId, cNCParams.MenuId, "GetClinicalNonClinicalDefinition", ex.Message, ex.StackTrace, cNCParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> SubmitClinicalNonClinicalDefinition(IM_ClinicalNonClinicalDefinition clinicalNonClinicalDefinition)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await _context.ClinicalNonClinicalDefinition.FindAsync(clinicalNonClinicalDefinition.DefinitionId);
                var oldcadata = existing.Clone();

                var updated = await _incidentSubMasterRepo.SubmitClinicalNonClinicalDefinition(clinicalNonClinicalDefinition);
                if (updated == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(clinicalNonClinicalDefinition.FacilityId, "", clinicalNonClinicalDefinition.ModuleId, clinicalNonClinicalDefinition.MenuId, "Submit", $"Submitted Clinical and non clinical", clinicalNonClinicalDefinition.LoginUserId);
                _context.AddAuditLogs(eventId, clinicalNonClinicalDefinition.FacilityId, "", clinicalNonClinicalDefinition.ModuleId, clinicalNonClinicalDefinition.MenuId, clinicalNonClinicalDefinition.LoginUserId, oldcadata, clinicalNonClinicalDefinition);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = clinicalNonClinicalDefinition
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(clinicalNonClinicalDefinition.ModuleId, clinicalNonClinicalDefinition.MenuId, "SubmitClinicalNonClinicalDefinition - Service",
                    ex.Message, ex.StackTrace, clinicalNonClinicalDefinition.LoginUserId);

                await transaction.RollbackAsync();


                var msg = ex.Message;
                var status = Status.Failure;
                return new Result
                {
                    Message = msg,
                    Status = status,
                    Data = null
                };
            }
        }
        #endregion

        #region  Report Customize
        public async Task<Result> GetReportCustomize(CommonValuesParams commonValuesParams)
        {
            try
            {
                var paginatedResponse = await _incidentSubMasterRepo.GetReportCustomize(commonValuesParams);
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
                    await _eventLogService.LogEventAsync(commonValuesParams.HeaderFacility, "", commonValuesParams.ModuleId, commonValuesParams.MenuId, "GetReportCustomize", "Searched for List", commonValuesParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(commonValuesParams.ModuleId, commonValuesParams.MenuId, "GetReportCustomize", ex.Message, ex.StackTrace, commonValuesParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

       public async Task<Result> SubmitReportCustomize(string listGroupKey, List<CommonListOfValues> commonListOfValues)
{
    using var transaction = await _context.Database.BeginTransactionAsync();

    try
    {
        var updatedRecords = await _incidentSubMasterRepo.SubmitReportCustomize(listGroupKey, commonListOfValues, (int)commonListOfValues.First().LoginUserId, commonListOfValues.First().ModuleId, commonListOfValues.First().MenuId);

        if (updatedRecords == null || !updatedRecords.Any())
        {
            return new Result
            {
                Message = Message.NoRecord,
                Status = Status.Failure,
                Data = null
            };
        }

        await transaction.CommitAsync();

        

        return new Result
        {
            Message = Message.Update,
            Status = Status.Success,
            Data = updatedRecords
        };
    }
    catch (Exception ex)
    {
        await transaction.RollbackAsync();

        // Log error
        await _errorLogService.LogErrorAsync(commonListOfValues.First().ModuleId,commonListOfValues.First().MenuId, 
            "SubmitReportCustomize - Service", 
            ex.Message, 
            ex.StackTrace, 
            commonListOfValues.First().LoginUserId
        );

        return new Result
        {
            Message = ex.Message,
            Status = Status.Failure,
            Data = null
        };
    }
}

        #endregion

        #region Sentinel
        public async Task<Result> GetAllSentinelEvent(SentinelEventParams sentinelEventParams)
        {
            try
            {
                var paginatedResponse = await _incidentSubMasterRepo.GetAllSentinelEvent(sentinelEventParams);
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
                    await _eventLogService.LogEventAsync(sentinelEventParams.HeaderFacility, "", sentinelEventParams.ModuleId, sentinelEventParams.MenuId, "GetAllSentinelEvent", "Searched for List", sentinelEventParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(sentinelEventParams.ModuleId, sentinelEventParams.MenuId, "GetAllSentinelEvent", ex.Message, ex.StackTrace, sentinelEventParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion

        #region Incident RCA Questions
        public async Task<Result> GetAllIncidentRCAQuestions(IncidentRCAQuestionsParams incidentRCAQuestionsParams)
        {
            try
            {
                var paginatedResponse = await _incidentSubMasterRepo.GetAllIncidentRCAQuestions(incidentRCAQuestionsParams);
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
                    await _eventLogService.LogEventAsync(incidentRCAQuestionsParams.HeaderFacility, "", incidentRCAQuestionsParams.ModuleId, incidentRCAQuestionsParams.MenuId, "GetAllIncidentRCAQuestions", "Searched for List", incidentRCAQuestionsParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(incidentRCAQuestionsParams.ModuleId, incidentRCAQuestionsParams.MenuId, "GetAllIncidentRCAQuestions", ex.Message, ex.StackTrace, incidentRCAQuestionsParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentRCAQuestionById(int RCAQuestionstId, long LoginUserId, int MenuId)
        {

            var existing = await (from ca in _context.IncidentRCAQuestions
           .Where(u => u.RCAQuestionstId == RCAQuestionstId).DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from ca in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                  select (int)ca.ModuleId).FirstOrDefaultAsync();

            try
            {

                var CA = await _incidentSubMasterRepo.GetIncidentRCAQuestionById(RCAQuestionstId, LoginUserId, moduleId, MenuId);
                //await _eventLogService.LogEventAsync(existingCA.FacilityId, "", moduleId, MenuId, "Get Category Affected By Id", $"Searched for Category Affected {CategoryAffected} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "GetIncidentRCAQuestionById", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateIncidentRCAQuestion(IncidentRCAQuestions incidentRCAQuestions)
        {
            try
            {

                // Check for existing records and create new ones for each facility
                var createdRecords = await _incidentSubMasterRepo.CreateIncidentRCAQuestion(incidentRCAQuestions);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.IJLExist,
                        Status = Status.Success,
                        Data = null
                    };
                }
                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(2, "", created.ModuleId, created.MenuId, "CreateIncidentRCAQuestion", $"Created : {created.Questions}", created.LoginUserId);
                }

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = createdRecords
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentRCAQuestions.ModuleId, incidentRCAQuestions.MenuId, "CreateIncidentRCAQuestions", "IncidentRCAQuestions", ex.Message, incidentRCAQuestions.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "FacilityNull")
                {
                    msg = Message.FacilityNull;
                    status = Status.Success;
                }
                else if (msg == "FacilityInvalid")
                {
                    msg = Message.FacilityInvalid;
                    status = Status.Success;
                }
                else if (msg == "Exist")
                {
                    msg = Message.RCAQExist;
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

        public async Task<Result> UpdateIncidentRCAQuestion(IncidentRCAQuestions incidentRCAQuestions)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await _context.IncidentRCAQuestions.FindAsync(incidentRCAQuestions.RCAQuestionstId);
                var oldcadata = existing.Clone();

                var updated = await _incidentSubMasterRepo.UpdateIncidentRCAQuestion(incidentRCAQuestions);
                if (updated == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(2, "", incidentRCAQuestions.ModuleId, incidentRCAQuestions.MenuId, "Update", $"Updated Incident RCA Questions for {incidentRCAQuestions.Questions}", incidentRCAQuestions.LoginUserId);
                _context.AddAuditLogs(eventId, 2, "", incidentRCAQuestions.ModuleId, incidentRCAQuestions.MenuId, incidentRCAQuestions.LoginUserId, oldcadata, incidentRCAQuestions);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = incidentRCAQuestions
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentRCAQuestions.ModuleId, incidentRCAQuestions.MenuId, "UpdateIncidentRCAQuestion - Service",
                    ex.Message, ex.StackTrace, incidentRCAQuestions.LoginUserId);

                await transaction.RollbackAsync();


                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "Exist")
                {
                    msg = Message.RCAQExist;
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

        public async Task<Result> DeleteIncidentRCAQuestion(int RCAQuestionstId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existing = await (from ca in _context.IncidentRCAQuestions
                   .Where(u => u.RCAQuestionstId == RCAQuestionstId)
                   .DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = RCAQuestionstId

                };
            }

            try
            {
                //existingCA.IsDelete = true;
                await _incidentSubMasterRepo.DeleteIncidentRCAQuestion(RCAQuestionstId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(2, "", moduleId, MenuId, "Delete", $"Deleteed Incident RCA Question - {existing.Questions}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = existing.Questions

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Incident RCA Question", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> ReorderIncidentRCAQuestion(List<IncidentRCAQuestions> incidentRCAQuestions)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                //var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);
                //var oldcadata = existingCA.Clone();
                var reorderedData = await _incidentSubMasterRepo.ReorderIncidentRCAQuestion(incidentRCAQuestions);
                if (reorderedData == null || !reorderedData.Any())
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                //long eventId = _eventLogService.LogEvent(categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, "Update", $"Updated category affected for {categoryAffected.CategoryAffected}", categoryAffected.LoginUserId);
                //_context.AddAuditLogs(eventId, categoryAffected.FacilityId, "", categoryAffected.ModuleId, categoryAffected.MenuId, categoryAffected.LoginUserId, oldcadata, categoryAffected);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = incidentRCAQuestions
                };
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Service",
                //    ex.Message, ex.StackTrace, categoryAffected.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion

        #region  incident Search data access
        public async Task<Result> SubmitIncidentSearchDataAccess(List<IncidentSearchDataAccess> incidentSearchDataAccesses)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var updatedRecords = await _incidentSubMasterRepo.SubmitIncidentSearchDataAccess(incidentSearchDataAccesses, (int)incidentSearchDataAccesses.First().LoginUserId, incidentSearchDataAccesses.First().ModuleId, incidentSearchDataAccesses.First().MenuId);

                if (updatedRecords == null || !updatedRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }

                await transaction.CommitAsync();



                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = updatedRecords
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                // Log error
                await _errorLogService.LogErrorAsync(incidentSearchDataAccesses.First().ModuleId, incidentSearchDataAccesses.First().MenuId,
                    "SubmitIncidentSearchDataAccesses - Service",
                    ex.Message,
                    ex.StackTrace,
                    incidentSearchDataAccesses.First().LoginUserId
                );

                return new Result
                {
                    Message = ex.Message,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion
        #region  incident Closure TAT
        public async Task<Result> SubmitIncidentClosureTAT(List<IncidentClosureTAT> incidentClosureTAT)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var updatedRecords = await _incidentSubMasterRepo.SubmitIncidentClosureTAT(incidentClosureTAT, (int)incidentClosureTAT.First().LoginUserId, incidentClosureTAT.First().ModuleId, incidentClosureTAT.First().PageMenuId);

                if (updatedRecords == null || !updatedRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }

                await transaction.CommitAsync();



                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = updatedRecords
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                // Log error
                await _errorLogService.LogErrorAsync(incidentClosureTAT.First().ModuleId, incidentClosureTAT.First().PageMenuId,
                    "SubmitIncidentClosureTAT - Service",
                    ex.Message,
                    ex.StackTrace,
                    incidentClosureTAT.First().LoginUserId
                );

                return new Result
                {
                    Message = ex.Message,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion

    }
}
