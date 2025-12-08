using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using WebAPI.Models.Incident;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace WebAPI.Services.Implementation.Incident
{
    public class RiskLevelCalculationService : IRiskLevelCalculationService
    {

        private readonly IRiskLevelCalculationRepo _riskLevelCalculationRepo;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;
        public RiskLevelCalculationService(AppDbContext context, IRiskLevelCalculationRepo riskLevelCalculationRepo, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _riskLevelCalculationRepo = riskLevelCalculationRepo;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }
        #region Category Affected
        public async Task<Result> GetAllCategoryAffected(CategoryAffectedParams categoryAffectedParams)
        {
            try
            {
                var paginatedResponse = await _riskLevelCalculationRepo.GetAllCategoryAffected(categoryAffectedParams);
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
                    await _eventLogService.LogEventAsync(categoryAffectedParams.HeaderFacility, "", categoryAffectedParams.ModuleId, categoryAffectedParams.MenuId, "Get All Category Affected", "Searched for All Category Affected", categoryAffectedParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(categoryAffectedParams.ModuleId, categoryAffectedParams.MenuId, "GetAllCategoryAffected", ex.Message, ex.StackTrace, categoryAffectedParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetCategoryAffectedById(int CategoryAffectedId, long LoginUserId, int MenuId)
        {

            var existingCA = await (from ca in _context.CategoryAffected
           .Where(u => u.CategoryAffectedId == CategoryAffectedId).DefaultIfEmpty()
                                    select ca).FirstOrDefaultAsync();
            if (existingCA == null)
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
                string CategoryAffected = await (from ca in _context.CategoryAffected
           .Where(u => u.CategoryAffectedId == CategoryAffectedId)
                                                 select ca.CategoryAffected).FirstOrDefaultAsync();


                var CA = await _riskLevelCalculationRepo.GetCategoryAffectedById(CategoryAffectedId, LoginUserId, moduleId, MenuId);
                await _eventLogService.LogEventAsync(2, "", moduleId, MenuId, "Get Category Affected By Id", $"Searched for Category Affected {CategoryAffected} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Category Affected", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> CreateCategoryAffected(IM_CategoryAffected categoryAffected)
        {
            try
            {


                var createdRecords = await _riskLevelCalculationRepo.CreateCategoryAffected(categoryAffected);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.CAExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(2, "", created.ModuleId, created.MenuId, "Create", $"Created Category Affected: {created.CategoryAffected}", created.LoginUserId);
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
                await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "CategoryAffected", "Category Affected", ex.Message, categoryAffected.LoginUserId);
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
                    msg = Message.CAExist;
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

        public async Task<Result> UpdateCategoryAffected(IM_CategoryAffected categoryAffected)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);
                var oldcadata = existingCA.Clone();

                var updatedCA = await _riskLevelCalculationRepo.UpdateCategoryAffected(categoryAffected);
                if (updatedCA == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(2, "", categoryAffected.ModuleId, categoryAffected.MenuId, "Update", $"Updated category affected for {categoryAffected.CategoryAffected}", categoryAffected.LoginUserId);
                _context.AddAuditLogs(eventId, 2, "", categoryAffected.ModuleId, categoryAffected.MenuId, categoryAffected.LoginUserId, oldcadata, categoryAffected);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = categoryAffected
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Service",
                    ex.Message, ex.StackTrace, categoryAffected.LoginUserId);

                await transaction.RollbackAsync();


                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "Exist")
                {
                    msg = Message.CAExist;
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

        public async Task<Result> DeleteCategoryAffected(int CategoryAffectedId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existingCA = await (from ca in _context.CategoryAffected
                   .Where(u => u.CategoryAffectedId == CategoryAffectedId)
                   .DefaultIfEmpty()
                                    select ca).FirstOrDefaultAsync();
            if (existingCA == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = CategoryAffectedId

                };
            }

            var isAlreadyMapped = await (from cq in _context.Consequence.Where(x => x.CategoryAffectedId == CategoryAffectedId).DefaultIfEmpty() select cq).FirstOrDefaultAsync();
            if (isAlreadyMapped != null)
            {
                return new Result
                {
                    Message = $"Selected CategoryAfftected is mapped with respective consequence {isAlreadyMapped.Consequence}. So you cannot delete this record.",
                    Status = Status.Success,
                    Data = null
                };
            }

            try
            {
                //existingCA.IsDelete = true;
                await _riskLevelCalculationRepo.DeleteCategoryAffected(CategoryAffectedId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(2, "", moduleId, MenuId, "Delete", $"Deleted Category Affected - {existingCA.CategoryAffected}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = CategoryAffectedId

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Category Affected", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> ReorderCategoryAffected(List<IM_CategoryAffected> categoryAffected)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                //var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);
                //var oldcadata = existingCA.Clone();
                var reorderedData = await _riskLevelCalculationRepo.ReorderCategoryAffected(categoryAffected);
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
                    Data = categoryAffected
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

        #region Consequence Level
        public async Task<Result> GetAllConsequenceLevel(ConsequenceLevelParams riskLevelCalculationParams)
        {
            try
            {
                var paginatedResponse = await _riskLevelCalculationRepo.GetAllConsequenceLevel(riskLevelCalculationParams);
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
                    await _eventLogService.LogEventAsync(riskLevelCalculationParams.HeaderFacility, "", riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "Get All Consequence Level", "Searched for All Consequence Level", riskLevelCalculationParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllConsequenceLevel", ex.Message, ex.StackTrace, riskLevelCalculationParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetConsequenceLevelById(int ConsequenceLevelId, long LoginUserId, int MenuId)
        {

            var existingCA = await (from ca in _context.ConsequenceLevel
           .Where(u => u.ConsequenceLevelId == ConsequenceLevelId).DefaultIfEmpty()
                                    select ca).FirstOrDefaultAsync();
            if (existingCA == null)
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
                string ConsequenceLevel = await (from ca in _context.ConsequenceLevel
           .Where(u => u.ConsequenceLevelId == ConsequenceLevelId)
                                                 select ca.ConsequenceLevel).FirstOrDefaultAsync();


                var CA = await _riskLevelCalculationRepo.GetConsequenceLevelById(ConsequenceLevelId, LoginUserId, moduleId, MenuId);
                await _eventLogService.LogEventAsync(2, "", moduleId, MenuId, "Get Consequence Level By Id", $"Searched for ConsequenceLevel {ConsequenceLevel} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Consequence Level", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> CreateConsequenceLevel(IM_ConsequenceLevel consequenceLevel)
        {
            try
            {

                var createdRecords = await _riskLevelCalculationRepo.CreateConsequenceLevel(consequenceLevel);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.CLExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(2, "", created.ModuleId, created.MenuId, "Create", $"Created Consequence Level: {created.ConsequenceLevel}", created.LoginUserId);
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
                await _errorLogService.LogErrorAsync(consequenceLevel.ModuleId, consequenceLevel.MenuId, "ConsequenceLevel", "Consequence Level", ex.Message, consequenceLevel.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "Exist")
                {
                    msg = Message.CLExist;
                    status = Status.Success;
                }
                if (msg == "ScoreExist")
                {
                    msg = Message.ScoreExist;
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

        public async Task<Result> UpdateConsequenceLevel(IM_ConsequenceLevel consequenceLevel)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingCA = await _context.ConsequenceLevel.FindAsync(consequenceLevel.ConsequenceLevelId);
                var oldcadata = existingCA.Clone();
                var updatedCA = await _riskLevelCalculationRepo.UpdateConsequenceLevel(consequenceLevel);
                if (updatedCA == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(2, "", consequenceLevel.ModuleId, consequenceLevel.MenuId, "Update", $"Updated Consequence Level for {consequenceLevel.ConsequenceLevel}", consequenceLevel.LoginUserId);
                _context.AddAuditLogs(eventId, 2, "", consequenceLevel.ModuleId, consequenceLevel.MenuId, consequenceLevel.LoginUserId, oldcadata, consequenceLevel);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = consequenceLevel
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(consequenceLevel.ModuleId, consequenceLevel.MenuId, "UpdateConsequenceLevel - Service",
                    ex.Message, ex.StackTrace, consequenceLevel.LoginUserId);

                await transaction.RollbackAsync();

                var msg = ex.Message;
                var status = Status.Failure;

                if (msg == "CLExist")
                {
                    msg = Message.CLExist;
                    status = Status.Success;
                }
                else if (msg == "ScoreExist")
                {
                    msg = Message.ScoreExist;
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

        public async Task<Result> DeleteConsequenceLevel(int ConsequenceLevelId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existing = await (from ca in _context.ConsequenceLevel
                   .Where(u => u.ConsequenceLevelId == ConsequenceLevelId)
                   .DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = ConsequenceLevelId

                };
            }

            var isAlreadyMapped = await (from cq in _context.Consequence.Where(x => x.ConsequenceLevelId == ConsequenceLevelId).DefaultIfEmpty() select cq).FirstOrDefaultAsync();
            if (isAlreadyMapped != null)
            {
                return new Result
                {
                    Message = $"Selected ConsequenceLevel is mapped with respective consequence {isAlreadyMapped.Consequence}. So you cannot delete this record.",
                    Status = Status.Success,
                    Data = null
                };
            }

            var isAlreadyMappedwithRisklevel = await (from cq in _context.IncidentRiskLevelCalculation.Where(x => x.ConsequenceLevelId == ConsequenceLevelId).DefaultIfEmpty() select cq).FirstOrDefaultAsync();
            if (isAlreadyMappedwithRisklevel != null)
            {
                return new Result
                {
                    Message = $"Selected ConsequenceLevel is mapped in Incident RiskLevel Calculation. So you cannot delete this record.",
                    Status = Status.Success,
                    Data = null
                };
            }

            try
            {
                //existingCA.IsDelete = true;
                await _riskLevelCalculationRepo.DeleteConsequenceLevel(ConsequenceLevelId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(2, "", moduleId, MenuId, "Delete", $"Deleted Consequence Level - {existing.ConsequenceLevel}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = ConsequenceLevelId

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Consequence Level", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> ReorderConsequenceLevel(List<IM_ConsequenceLevel> consequenceLevels)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                //var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);
                //var oldcadata = existingCA.Clone();
                var reorderedData = await _riskLevelCalculationRepo.ReorderConsequenceLevel(consequenceLevels);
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
                    Data = consequenceLevels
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

        #region Consequence
        public async Task<Result> GetAllConsequence(ConsequenceParams riskLevelCalculationParams)
        {
            try
            {
                var paginatedResponse = await _riskLevelCalculationRepo.GetAllConsequence(riskLevelCalculationParams);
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
                    await _eventLogService.LogEventAsync(riskLevelCalculationParams.HeaderFacility, "", riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "Get All Consequence", "Searched for All Consequence", riskLevelCalculationParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllConsequence", ex.Message, ex.StackTrace, riskLevelCalculationParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetConsequenceById(int ConsequenceId, long LoginUserId, int MenuId)
        {

            var existing = await (from a in _context.Consequence
           .Where(u => u.ConsequenceId == ConsequenceId).DefaultIfEmpty()
                                  select a).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from a in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                  select (int)a.ModuleId).FirstOrDefaultAsync();

            try
            {
                string Consequence = await (from ca in _context.Consequence
                .Where(u => u.ConsequenceId == ConsequenceId)
                                            select ca.Consequence).FirstOrDefaultAsync();


                var CA = await _riskLevelCalculationRepo.GetConsequenceById(ConsequenceId, LoginUserId, moduleId, MenuId);
                await _eventLogService.LogEventAsync(2, "", moduleId, MenuId, "Get Consequence By Id", $"Searched for Consequence {Consequence} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Consequence", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> CreateConsequence(IM_Consequence consequence)
        {
            try
            {

                var createdRecords = await _riskLevelCalculationRepo.CreateConsequence(consequence);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.ConseqExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(2, "", created.ModuleId, created.MenuId, "Create", $"Created Consequence: {created.Consequence}", created.LoginUserId);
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
                await _errorLogService.LogErrorAsync(consequence.ModuleId, consequence.MenuId, "Consequence", "Consequence", ex.Message, consequence.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "Exist")
                {
                    msg = Message.ConseqExist;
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

        public async Task<Result> UpdateConsequence(IM_Consequence consequence)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await _context.Consequence.FindAsync(consequence.ConsequenceId);
                var olddata = existing.Clone();
                var updateddata = await _riskLevelCalculationRepo.UpdateConsequence(consequence);
                if (updateddata == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(2, "", consequence.ModuleId, consequence.MenuId, "Update", $"Updated Consequence for {consequence.Consequence}", consequence.LoginUserId);
                _context.AddAuditLogs(eventId, 2, "", consequence.ModuleId, consequence.MenuId, consequence.LoginUserId, olddata, consequence);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = consequence
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(consequence.ModuleId, consequence.MenuId, "UpdateConsequence - Service",
                    ex.Message, ex.StackTrace, consequence.LoginUserId);

                await transaction.RollbackAsync();


                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "Exist")
                {
                    msg = Message.ConseqExist;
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

        public async Task<Result> DeleteConsequence(int ConsequenceId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existingCA = await (from ca in _context.Consequence
                   .Where(u => u.ConsequenceId == ConsequenceId)
                   .DefaultIfEmpty()
                                    select ca).FirstOrDefaultAsync();
            if (existingCA == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = ConsequenceId

                };
            }

            try
            {
                //existingCA.IsDelete = true;
                await _riskLevelCalculationRepo.DeleteConsequence(ConsequenceId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(2, "", moduleId, MenuId, "Delete", $"Deleted Consequence - {existingCA.Consequence}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = ConsequenceId

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Consequence", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> ReorderConsequence(List<IM_Consequence> consequences)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                //var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);
                //var oldcadata = existingCA.Clone();
                var reorderedData = await _riskLevelCalculationRepo.ReorderConsequence(consequences);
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
                    Data = consequences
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

        #region Likelihood
        public async Task<Result> GetAllLikelihood(LikelihoodParams riskLevelCalculationParams)
        {
            try
            {
                var paginatedResponse = await _riskLevelCalculationRepo.GetAllLikelihood(riskLevelCalculationParams);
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
                    await _eventLogService.LogEventAsync(riskLevelCalculationParams.HeaderFacility, "", riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "Get All Likelihood", "Searched for All Likelihood", riskLevelCalculationParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllLikelihood", ex.Message, ex.StackTrace, riskLevelCalculationParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetLikelihoodById(int LikelihoodId, long LoginUserId, int MenuId)
        {

            var existing = await (from ca in _context.Likelihood
           .Where(u => u.LikelihoodId == LikelihoodId).DefaultIfEmpty()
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
                string Likelihood = await (from ca in _context.Likelihood
           .Where(u => u.LikelihoodId == LikelihoodId)
                                           select ca.Likelihood).FirstOrDefaultAsync();


                var CA = await _riskLevelCalculationRepo.GetLikelihoodById(LikelihoodId, LoginUserId, moduleId, MenuId);
                await _eventLogService.LogEventAsync(2, "", moduleId, MenuId, "Get Likelihood By Id", $"Searched for Likelihood {Likelihood} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Likelihood", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateLikelihood(IM_Likelihood likelihood)
        {
            try
            {
                //if (string.IsNullOrEmpty(likelihood.FacilityIds))
                //{
                //    return new Result
                //    {
                //        Message = Message.FacilityNull,
                //        Status = Status.Success,
                //        Data = null
                //    };
                //}

                //// Check for existing records and create new ones for each facility
                var createdRecords = await _riskLevelCalculationRepo.CreateLikelihood(likelihood);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.LHExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(2, "", created.ModuleId, created.MenuId, "Create", $"Created Likelihood: {created.Likelihood}", created.LoginUserId);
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
                await _errorLogService.LogErrorAsync(likelihood.ModuleId, likelihood.MenuId, "likelihood", "likelihood", ex.Message, likelihood.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "Exist")
                {
                    msg = Message.LHExist;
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

        public async Task<Result> UpdateLikelihood(IM_Likelihood likelihood)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await _context.Likelihood.FindAsync(likelihood.LikelihoodId);
                var olddata = existing.Clone();
                var updated = await _riskLevelCalculationRepo.UpdateLikelihood(likelihood);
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
                long eventId = _eventLogService.LogEvent(2, "", likelihood.ModuleId, likelihood.MenuId, "Update", $"Updated likelihood for {likelihood.Likelihood}", likelihood.LoginUserId);
                _context.AddAuditLogs(eventId, 2, "", likelihood.ModuleId, likelihood.MenuId, likelihood.LoginUserId, olddata, likelihood);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = likelihood
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(likelihood.ModuleId, likelihood.MenuId, "UpdateLikelihood - Service",
                    ex.Message, ex.StackTrace, likelihood.LoginUserId);

                await transaction.RollbackAsync();

                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "ScoreExist")
                {
                    msg = Message.ScoreExist;
                    status = Status.Success;
                }
                else if (msg == "LHExist")
                {
                    msg = Message.LHExist;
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

        public async Task<Result> DeleteLikelihood(int LikelihoodId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existing = await (from ca in _context.Likelihood
                   .Where(u => u.LikelihoodId == LikelihoodId)
                   .DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = LikelihoodId

                };
            }

            var isAlreadyMapped = await (from cq in _context.IncidentRiskLevelCalculation.Where(x => x.LikelihoodId == LikelihoodId).DefaultIfEmpty() select cq).FirstOrDefaultAsync();
            if (isAlreadyMapped != null)
            {
                return new Result
                {
                    Message = $"Selected Likelihood is mapped in Incident RiskLevel Calculation. So you cannot delete this record.",
                    Status = Status.Success,
                    Data = null
                };
            }

            try
            {
                //existingCA.IsDelete = true;
                await _riskLevelCalculationRepo.DeleteLikelihood(LikelihoodId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(2, "", moduleId, MenuId, "Delete", $"Deleted Likelihood - {existing.Likelihood}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = existing.Likelihood

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Likelihood", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> ReorderLikelihood(List<IM_Likelihood> likelihoods)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                //var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);
                //var oldcadata = existingCA.Clone();
                var reorderedData = await _riskLevelCalculationRepo.ReorderLikelihood(likelihoods);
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
                    Data = likelihoods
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

        #region Incident Risk Level
        public async Task<Result> GetAllIncidentRiskLevel(IncidentRiskLevelParams riskLevelCalculationParams)
        {
            try
            {
                var paginatedResponse = await _riskLevelCalculationRepo.GetAllIncidentRiskLevel(riskLevelCalculationParams);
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
                    await _eventLogService.LogEventAsync(riskLevelCalculationParams.HeaderFacility, "", riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllIncidentRiskLevel", "Searched for All Incident Risk Level", riskLevelCalculationParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllIncidentRiskLevel", ex.Message, ex.StackTrace, riskLevelCalculationParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentRiskLevelById(int IncidentRiskLevelId, long LoginUserId, int MenuId)
        {

            var existing = await (from ca in _context.IncidentRiskLevel
           .Where(u => u.IncidentRiskLevelId == IncidentRiskLevelId).DefaultIfEmpty()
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
                string IncidentRiskLevel = await (from ca in _context.IncidentRiskLevel
           .Where(u => u.IncidentRiskLevelId == IncidentRiskLevelId)
                                                  select ca.IncidentRiskLevel).FirstOrDefaultAsync();


                var CA = await _riskLevelCalculationRepo.GetIncidentRiskLevelById(IncidentRiskLevelId, LoginUserId, moduleId, MenuId);
                await _eventLogService.LogEventAsync(2, "", moduleId, MenuId, "Get IncidentRiskLevel By Id", $"Searched for IncidentRiskLevel {IncidentRiskLevel} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "IncidentRiskLevel", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateIncidentRiskLevel(IM_IncidentRiskLevel incidentRiskLevel)
        {
            try
            {

                var createdRecords = await _riskLevelCalculationRepo.CreateIncidentRiskLevel(incidentRiskLevel);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.IRLExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(2, "", created.ModuleId, created.MenuId, "Create", $"Created Incident Risk Level: {created.IncidentRiskLevel}", created.LoginUserId);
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
                await _errorLogService.LogErrorAsync(incidentRiskLevel.ModuleId, incidentRiskLevel.MenuId, "incidentRiskLevel", "incidentRiskLevel", ex.Message, incidentRiskLevel.LoginUserId);
                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "Exist")
                {
                    msg = Message.IRLExist;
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

        public async Task<Result> UpdateIncidentRiskLevel(IM_IncidentRiskLevel incidentRiskLevel)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await _context.IncidentRiskLevel.FindAsync(incidentRiskLevel.IncidentRiskLevelId);
                var olddata = existing.Clone();
                var updated = await _riskLevelCalculationRepo.UpdateIncidentRiskLevel(incidentRiskLevel);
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
                long eventId = _eventLogService.LogEvent(2, "", incidentRiskLevel.ModuleId, incidentRiskLevel.MenuId, "Update", $"Updated incidentRiskLevel for {incidentRiskLevel.IncidentRiskLevel}", incidentRiskLevel.LoginUserId);
                _context.AddAuditLogs(eventId, 2, "", incidentRiskLevel.ModuleId, incidentRiskLevel.MenuId, incidentRiskLevel.LoginUserId, olddata, incidentRiskLevel);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = incidentRiskLevel
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentRiskLevel.ModuleId, incidentRiskLevel.MenuId, "UpdateLikelihood - Service",
                    ex.Message, ex.StackTrace, incidentRiskLevel.LoginUserId);

                await transaction.RollbackAsync();

                var msg = ex.Message;
                var status = Status.Failure;
                if (msg == "ScoreExist")
                {
                    msg = Message.ScoreExist;
                    status = Status.Success;
                }
                else if (msg == "Exist")
                {
                    msg = Message.IRLExist;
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

        public async Task<Result> DeleteIncidentRiskLevel(int IncidentRiskLevelId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existing = await (from ca in _context.IncidentRiskLevel
                   .Where(u => u.IncidentRiskLevelId == IncidentRiskLevelId)
                   .DefaultIfEmpty()
                                  select ca).FirstOrDefaultAsync();
            if (existing == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = IncidentRiskLevelId

                };
            }

            var isAlreadyMapped = await (from cq in _context.IncidentRiskLevelCalculation.Where(x => x.IncidentRiskLevelId == IncidentRiskLevelId).DefaultIfEmpty() select cq).FirstOrDefaultAsync();
            if (isAlreadyMapped != null)
            {
                return new Result
                {
                    Message = $"Selected IncidentRiskLevel is mapped in Incident RiskLevel Calculation. So you cannot delete this record.",
                    Status = Status.Success,
                    Data = null
                };
            }

            try
            {
                //existingCA.IsDelete = true;
                await _riskLevelCalculationRepo.DeleteIncidentRiskLevel(IncidentRiskLevelId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(2, "", moduleId, MenuId, "Delete", $"Deleted IncidentRiskLevel - {existing.IncidentRiskLevel}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = existing.IncidentRiskLevel

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "IncidentRiskLevel", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> ReorderIncidentRiskLevel(List<IM_IncidentRiskLevel> incidentRiskLevels)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                //var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);
                //var oldcadata = existingCA.Clone();
                var reorderedData = await _riskLevelCalculationRepo.ReorderIncidentRiskLevel(incidentRiskLevels);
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
                    Data = incidentRiskLevels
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

        #region Incident Risk Level Calculation
        public async Task<Result> GetAllIncidentRiskLevelCalculation(IncidentRiskLevelCalculationParams riskLevelCalculationParams)
        {
            try
            {

                var paginatedResponse = await _riskLevelCalculationRepo.GetAllIncidentRiskLevelCalculation(riskLevelCalculationParams);
                if (paginatedResponse == null)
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
                    await _eventLogService.LogEventAsync(riskLevelCalculationParams.HeaderFacility, "", riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllIncidentRiskLevelCalculation", "Searched for All Incident Risk Level Calculation", riskLevelCalculationParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllIncidentRiskLevelCalculation", ex.Message, ex.StackTrace, riskLevelCalculationParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> SaveIncidentRiskLevelCalculation(IncidentRiskLevelCalculationParams incidentRiskLevelCalculationParams)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {

                try
                {
                    if (incidentRiskLevelCalculationParams.IncidentRiskLevelCalculations == null || !incidentRiskLevelCalculationParams.IncidentRiskLevelCalculations.Any())
                    {
                        return new Result
                        {
                            Message = Message.NoRecord,
                            Status = Status.Success,
                            Data = null
                        };
                    }

                    // **Validation: Check if any record has IncidentRiskLevelId == 0**
                    var invalidRiskData = incidentRiskLevelCalculationParams.IncidentRiskLevelCalculations
                        .FirstOrDefault(x => x.IncidentRiskLevelId == 0);

                    if (invalidRiskData != null)
                    {
                        return new Result
                        {
                            Message = $"Select Incident Risk Level Calculation for Consequence Level: {invalidRiskData.ConsequenceLevel} and Likelihood: {invalidRiskData.Likelihood}.",
                            Status = Status.Success,
                            Data = null
                        };
                    }


                    foreach (var riskData in incidentRiskLevelCalculationParams.IncidentRiskLevelCalculations)
                    {
                        if (riskData.RiskCalculationId > 0)
                        {
                            var existingRLC = await _context.IncidentRiskLevelCalculation
                                             .FirstOrDefaultAsync(irlc => irlc.RiskCalculationId == riskData.RiskCalculationId &&
                                                irlc.FacilityId == incidentRiskLevelCalculationParams.HeaderFacility);

                            if (existingRLC != null)
                            {
                                var oldRLCdata = existingRLC.Clone();
                                long eventId = _eventLogService.LogEvent(2, "", incidentRiskLevelCalculationParams.ModuleId, incidentRiskLevelCalculationParams.MenuId, "Save/Update", $"Risk Calculation affected values {incidentRiskLevelCalculationParams.IncidentRiskLevelCalculations}", incidentRiskLevelCalculationParams.LoginUserId);
                                _context.AddAuditLogs(eventId, 2, "", incidentRiskLevelCalculationParams.ModuleId, incidentRiskLevelCalculationParams.MenuId, incidentRiskLevelCalculationParams.LoginUserId, oldRLCdata, riskData);
                            }
                        }

                    }

                    var updatedRLC = await _riskLevelCalculationRepo.SaveIncidentRiskLevelCalculation(incidentRiskLevelCalculationParams);
                    var updatedcadata = updatedRLC.Where(x => x.FacilityId == incidentRiskLevelCalculationParams.HeaderFacility);
                    if (updatedRLC == null)
                    {
                        return new Result
                        {
                            Message = Message.NoRecord,
                            Status = Status.Success,
                            Data = null
                        };
                    }
                    await transaction.CommitAsync();
                    return new Result
                    {
                        Message = Message.Update,
                        Status = Status.Success,
                        Data = updatedRLC
                    };
                }
                catch (Exception ex)
                {
                    await _errorLogService.LogErrorAsync(incidentRiskLevelCalculationParams.ModuleId, incidentRiskLevelCalculationParams.MenuId, "SaveIncidentRiskLevelCalculation - Service",
                        ex.Message, ex.StackTrace, incidentRiskLevelCalculationParams.LoginUserId);
                    await transaction.RollbackAsync();
                    var msg = ex.Message;
                    var status = Status.Failure;
                    if (msg == "Exist")
                    {
                        msg = Message.CAExist;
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
        }

        #endregion

    }
}
