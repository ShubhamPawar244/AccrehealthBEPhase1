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
    public class MainCategoryQuestionsRepo : IMainCategoryQuestionsRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public MainCategoryQuestionsRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<MainCategoryMetaData>> GetFormBuilderDatabyID(MainCategoryQuestionsParams mainCategoryQuestionsParams)
        {
            List<MainCategoryMetaData> metaData = new List<MainCategoryMetaData>();
            try
            {
                var formData = await _context.MainCategoryQuestions.Where(u => u.MainCategoryId == mainCategoryQuestionsParams.MainCategoryId
                && u.MenuId == mainCategoryQuestionsParams.MenuId
                && u.FacilityId == mainCategoryQuestionsParams.FacilityId
                && u.IsDelete == false).Select(x => x.FormBuilder).FirstOrDefaultAsync();

                if (formData != null && formData != "")
                {
                    metaData = JsonConvert.DeserializeObject<List<MainCategoryMetaData>>(formData);
                }
                else
                {
                    formData = await _context.CategoryStaticFormBuilder.Select(x => x.FormBuilder).FirstOrDefaultAsync();

                    if (formData != null && formData != "")
                    {
                        metaData = JsonConvert.DeserializeObject<List<MainCategoryMetaData>>(formData);
                    }
                }

                return metaData;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mainCategoryQuestionsParams.PageModuleId, mainCategoryQuestionsParams.PageMenuId, "GetFormBuilderDatabyID - Repository", ex.Message, ex.StackTrace, mainCategoryQuestionsParams.LoginUserId);
                throw;
            }
        }

        public async Task<MainCategoryQuestions> SaveFormBuilder(MainCategoryFormBuilder formBuilder)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existFormBuilder = await IsFormBuilderDataExists(formBuilder);

                MainCategoryQuestions formBuilderData = new MainCategoryQuestions();

                if (existFormBuilder == null)
                {
                    formBuilderData.MenuId = formBuilder.MenuId; formBuilderData.FormBuilder = JsonConvert.SerializeObject(formBuilder.FormData);
                    formBuilderData.FacilityId = formBuilder.FacilityId; formBuilderData.MainCategoryId = formBuilder.MainCategoryId;
                    formBuilderData.CreatedDate = DateTime.Now; formBuilderData.CreatedBy = formBuilder.LoginUserId; formBuilderData.ModifiedDate = null; formBuilderData.ModifiedBy = null;
                    _context.MainCategoryQuestions.Add(formBuilderData);
                }
                else
                {
                    existFormBuilder.FormBuilder = JsonConvert.SerializeObject(formBuilder.FormData);
                    existFormBuilder.ModifiedDate = DateTime.Now; existFormBuilder.ModifiedBy = formBuilder.LoginUserId;
                    _context.MainCategoryQuestions.Update(existFormBuilder);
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

        public async Task<MainCategoryQuestions> IsFormBuilderDataExists(MainCategoryFormBuilder mainCategoryFormBuilder)
        {
            try
            {
                return await _context.MainCategoryQuestions.Where(u => u.MainCategoryId == mainCategoryFormBuilder.MainCategoryId
                && u.MenuId == mainCategoryFormBuilder.MenuId
                && u.FacilityId == mainCategoryFormBuilder.FacilityId
                && u.IsDelete == false).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mainCategoryFormBuilder.PageModuleId, mainCategoryFormBuilder.PageMenuId, "IsFormBuilderDataExists - Repository", ex.Message, ex.StackTrace, mainCategoryFormBuilder.LoginUserId);
                throw;
            }
        }

        public async Task<List<MainCategoryMetaData>> GetFormBuilderData(MainCategoryQuestionsParams mainCategoryQuestionsParams)
        {
            List<MainCategoryMetaData> metaData = new List<MainCategoryMetaData>();
            try
            {
                var formData = await _context.MainCategoryQuestions.Where(u => u.MainCategoryId == 0
                && u.MenuId == mainCategoryQuestionsParams.MenuId
                && u.FacilityId == mainCategoryQuestionsParams.FacilityId
                && u.IsDelete == false).Select(x => x.FormBuilder).FirstOrDefaultAsync();

                if (mainCategoryQuestionsParams.MainCategoryId > 0)
                    formData += await _context.MainCategoryQuestions.Where(u => u.MainCategoryId == mainCategoryQuestionsParams.MainCategoryId
                    && u.MenuId == mainCategoryQuestionsParams.MenuId
                    && u.FacilityId == mainCategoryQuestionsParams.FacilityId
                    && u.IsDelete == false).Select(x => x.FormBuilder).FirstOrDefaultAsync();

                if (formData != null && formData != "")
                {
                    formData = formData.Replace("],[", ",");
                    metaData = JsonConvert.DeserializeObject<List<MainCategoryMetaData>>(formData);
                }

                return metaData;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mainCategoryQuestionsParams.PageModuleId, mainCategoryQuestionsParams.PageMenuId, "GetFormBuilderData - Repository", ex.Message, ex.StackTrace, mainCategoryQuestionsParams.LoginUserId);
                throw;
            }
        }
    }
}
