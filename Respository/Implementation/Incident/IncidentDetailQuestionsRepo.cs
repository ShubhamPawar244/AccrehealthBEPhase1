using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using System.Linq;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentDetailQuestionsRepo : IIncidentDetailQuestionsRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public IncidentDetailQuestionsRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<IncidentDetailMetaData>> GetFormBuilderDatabyID(IncidentDetailQuestionsParams incidentDetailQuestionsParams)
        {
            List<IncidentDetailMetaData> metaData = new List<IncidentDetailMetaData>();
            try
            {
                var formData = await _context.IncidentDetailQuestions.Where(u => u.IncidentDetailId == incidentDetailQuestionsParams.IncidentDetailId
                && u.MenuId == incidentDetailQuestionsParams.MenuId
                && u.FacilityId == incidentDetailQuestionsParams.FacilityId
                && u.IsDelete == false).Select(x => x.FormBuilder).FirstOrDefaultAsync();

                if (formData != null && formData != "")
                {
                    metaData = JsonConvert.DeserializeObject<List<IncidentDetailMetaData>>(formData);
                }
                else
                {
                    formData = await _context.CategoryStaticFormBuilder.Select(x => x.FormBuilder).FirstOrDefaultAsync();

                    if (formData != null && formData != "")
                    {
                        metaData = JsonConvert.DeserializeObject<List<IncidentDetailMetaData>>(formData);
                    }
                }

                return metaData;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentDetailQuestionsParams.PageModuleId, incidentDetailQuestionsParams.PageMenuId, "GetFormBuilderDatabyID - Repository", ex.Message, ex.StackTrace, incidentDetailQuestionsParams.LoginUserId);
                throw;
            }
        }

        public async Task<IncidentDetailQuestions> SaveFormBuilder(IncidentDetailFormBuilder formBuilder)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existFormBuilder = await IsFormBuilderDataExists(formBuilder);

                IncidentDetailQuestions formBuilderData = new IncidentDetailQuestions();

                if (existFormBuilder == null)
                {
                    formBuilderData.MenuId = formBuilder.MenuId; formBuilderData.FormBuilder = JsonConvert.SerializeObject(formBuilder.FormData);
                    formBuilderData.FacilityId = formBuilder.FacilityId; formBuilderData.IncidentDetailId = formBuilder.IncidentDetailId;
                    formBuilderData.CreatedDate = DateTime.Now; formBuilderData.CreatedBy = formBuilder.LoginUserId; formBuilderData.ModifiedDate = null; formBuilderData.ModifiedBy = null;
                    _context.IncidentDetailQuestions.Add(formBuilderData);
                }
                else
                {
                    existFormBuilder.FormBuilder = JsonConvert.SerializeObject(formBuilder.FormData);
                    existFormBuilder.ModifiedDate = DateTime.Now; existFormBuilder.ModifiedBy = formBuilder.LoginUserId;
                    _context.IncidentDetailQuestions.Update(existFormBuilder);
                    formBuilderData = existFormBuilder;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return formBuilderData;
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();
                await _errorLogService.LogErrorAsync(formBuilder.PageModuleId, formBuilder.PageMenuId, "SaveFormBuilder - Repository", ex.Message, ex.StackTrace, formBuilder.LoginUserId);
                return null;
            }

        }

        public async Task<IncidentDetailQuestions> IsFormBuilderDataExists(IncidentDetailFormBuilder incidentDetailFormBuilder)
        {
            try
            {
                return await _context.IncidentDetailQuestions.Where(u => u.IncidentDetailId == incidentDetailFormBuilder.IncidentDetailId
                && u.MenuId == incidentDetailFormBuilder.MenuId
                && u.FacilityId == incidentDetailFormBuilder.FacilityId
                && u.IsDelete == false).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentDetailFormBuilder.PageModuleId, incidentDetailFormBuilder.PageMenuId, "IsFormBuilderDataExists - Repository", ex.Message, ex.StackTrace, incidentDetailFormBuilder.LoginUserId);
                throw;
            }
        }

        public async Task<List<IncidentDetailMetaData>> GetFormBuilderData(IncidentDetailQuestionsParams incidentDetailQuestionsParams)
        {
            List<IncidentDetailMetaData> metaData = new List<IncidentDetailMetaData>();
            try
            {
                var formData = await _context.IncidentDetailQuestions.Where(u => u.IncidentDetailId == 0
                && u.MenuId == incidentDetailQuestionsParams.MenuId
                && u.FacilityId == incidentDetailQuestionsParams.FacilityId
                && u.IsDelete == false).Select(x => x.FormBuilder).FirstOrDefaultAsync();

                if (incidentDetailQuestionsParams.IncidentDetailId > 0)
                    formData += await _context.IncidentDetailQuestions.Where(u => u.IncidentDetailId == incidentDetailQuestionsParams.IncidentDetailId
                                        && u.MenuId == incidentDetailQuestionsParams.MenuId
                                        && u.FacilityId == incidentDetailQuestionsParams.FacilityId
                                        && u.IsDelete == false).Select(x => x.FormBuilder).FirstOrDefaultAsync();

                if (formData != null && formData != "")
                {
                    formData = formData.Replace("],[", ",");
                    metaData = JsonConvert.DeserializeObject<List<IncidentDetailMetaData>>(formData);
                }

                return metaData;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentDetailQuestionsParams.PageModuleId, incidentDetailQuestionsParams.PageMenuId, "GetFormBuilderDatabyID - Repository", ex.Message, ex.StackTrace, incidentDetailQuestionsParams.LoginUserId);
                throw;
            }
        }
    }
}
