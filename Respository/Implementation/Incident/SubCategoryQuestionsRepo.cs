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
    public class SubCategoryQuestionsRepo : ISubCategoryQuestionsRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public SubCategoryQuestionsRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<SubCategoryMetaData>> GetFormBuilderDatabyID(SubCategoryQuestionsParams subCategoryQuestionsParams)
        {
            List<SubCategoryMetaData> metaData = new List<SubCategoryMetaData>();
            try
            {
                var formData = await _context.SubCategoryQuestions.Where(u => u.SubCategoryId == subCategoryQuestionsParams.SubCategoryId
                && u.MenuId == subCategoryQuestionsParams.MenuId
                && u.FacilityId == subCategoryQuestionsParams.FacilityId
                && u.IsDelete == false).Select(x => x.FormBuilder).FirstOrDefaultAsync();

                if (formData != null && formData != "")
                {
                    metaData = JsonConvert.DeserializeObject<List<SubCategoryMetaData>>(formData);
                }
                else
                {
                    formData = await _context.CategoryStaticFormBuilder.Select(x => x.FormBuilder).FirstOrDefaultAsync();

                    if (formData != null && formData != "")
                    {
                        metaData = JsonConvert.DeserializeObject<List<SubCategoryMetaData>>(formData);
                    }
                }

                return metaData;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(subCategoryQuestionsParams.PageModuleId, subCategoryQuestionsParams.PageMenuId, "GetFormBuilderDatabyID - Repository", ex.Message, ex.StackTrace, subCategoryQuestionsParams.LoginUserId);
                throw;
            }
        }

        public async Task<SubCategoryQuestions> SaveFormBuilder(SubCategoryFormBuilder formBuilder)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existFormBuilder = await IsFormBuilderDataExists(formBuilder);

                SubCategoryQuestions formBuilderData = new SubCategoryQuestions();

                if (existFormBuilder == null)
                {
                    formBuilderData.MenuId = formBuilder.MenuId; formBuilderData.FormBuilder = JsonConvert.SerializeObject(formBuilder.FormData);
                    formBuilderData.FacilityId = formBuilder.FacilityId; formBuilderData.SubCategoryId = formBuilder.SubCategoryId;
                    formBuilderData.CreatedDate = DateTime.Now; formBuilderData.CreatedBy = formBuilder.LoginUserId; formBuilderData.ModifiedDate = null; formBuilderData.ModifiedBy = null;
                    _context.SubCategoryQuestions.Add(formBuilderData);
                }
                else
                {
                    existFormBuilder.FormBuilder = JsonConvert.SerializeObject(formBuilder.FormData);
                    existFormBuilder.ModifiedDate = DateTime.Now; existFormBuilder.ModifiedBy = formBuilder.LoginUserId;
                    _context.SubCategoryQuestions.Update(existFormBuilder);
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

        public async Task<SubCategoryQuestions> IsFormBuilderDataExists(SubCategoryFormBuilder subCategoryFormBuilder)
        {
            try
            {
                return await _context.SubCategoryQuestions.Where(u => u.SubCategoryId == subCategoryFormBuilder.SubCategoryId
                && u.MenuId == subCategoryFormBuilder.MenuId
                && u.FacilityId == subCategoryFormBuilder.FacilityId
                && u.IsDelete == false).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(subCategoryFormBuilder.PageModuleId, subCategoryFormBuilder.PageMenuId, "IsFormBuilderDataExists - Repository", ex.Message, ex.StackTrace, subCategoryFormBuilder.LoginUserId);
                throw;
            }
        }

        public async Task<List<SubCategoryMetaData>> GetFormBuilderData(SubCategoryQuestionsParams subCategoryQuestionsParams)
        {
            List<SubCategoryMetaData> metaData = new List<SubCategoryMetaData>();
            try
            {
                var formData = await _context.SubCategoryQuestions.Where(u => u.SubCategoryId == 0
                && u.MenuId == subCategoryQuestionsParams.MenuId
                && u.FacilityId == subCategoryQuestionsParams.FacilityId
                && u.IsDelete == false).Select(x => x.FormBuilder).FirstOrDefaultAsync();

                if (subCategoryQuestionsParams.SubCategoryId > 0)
                    formData += await _context.SubCategoryQuestions.Where(u => u.SubCategoryId == subCategoryQuestionsParams.SubCategoryId
                                        && u.MenuId == subCategoryQuestionsParams.MenuId
                                        && u.FacilityId == subCategoryQuestionsParams.FacilityId
                                        && u.IsDelete == false).Select(x => x.FormBuilder).FirstOrDefaultAsync();

                if (formData != null && formData != "")
                {
                    formData = formData.Replace("],[", ",");
                    metaData = JsonConvert.DeserializeObject<List<SubCategoryMetaData>>(formData);
                }

                return metaData;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(subCategoryQuestionsParams.PageModuleId, subCategoryQuestionsParams.PageMenuId, "GetFormBuilderData - Repository", ex.Message, ex.StackTrace, subCategoryQuestionsParams.LoginUserId);
                throw;
            }
        }
    }
}
