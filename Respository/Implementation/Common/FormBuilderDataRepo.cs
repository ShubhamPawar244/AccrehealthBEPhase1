using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Services.Contracts.Common;

namespace WebAPI.Respository.Implementation.Common
{
    public class FormBuilderDataRepo : IFormBuilderDataRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public FormBuilderDataRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<FormBuilderData> SaveFormBuilder(FormBuilder formBuilder)
        {
            try
            {
                var existFormBuilder = await IsFormBuilderDataExists(formBuilder);

                
                FormBuilderData formBuilderData = new FormBuilderData();

                

                if (existFormBuilder == null)
                {
                    formBuilderData.MenuId = formBuilder.MenuId; formBuilderData.Tabs = formBuilder.Tabs; formBuilderData.FormData = JsonConvert.SerializeObject(formBuilder.FormData);
                    formBuilderData.CreatedDate = DateTime.Now; formBuilderData.CreatedBy = formBuilder.LoginUserId; formBuilderData.ModifiedDate = null; formBuilderData.ModifiedBy = null;
                    _context.FormBuilderData.Add(formBuilderData);
                }
                else
                {
                    existFormBuilder.FormData = JsonConvert.SerializeObject(formBuilder.FormData);
                    existFormBuilder.ModifiedDate = DateTime.Now; existFormBuilder.ModifiedBy = formBuilder.LoginUserId;
                    _context.FormBuilderData.Update(existFormBuilder);
                    formBuilderData = existFormBuilder;
                }
                
                await _context.SaveChangesAsync();
                return formBuilderData;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(formBuilder.ModuleId, formBuilder.MenuId, "SaveFormBuilder - Repository", ex.Message, ex.StackTrace, formBuilder.LoginUserId);
                return null;
            }

        }

        public async Task<List<MetaData>> GetFormBuilderDatabyID(int MenuId, long LoginUserId, int ModuleId, int? Tabs)
        {
            List<MetaData> metaData = new List<MetaData>();
            try
            {
                var query = _context.FormBuilderData
                    .Where(u => u.MenuId == MenuId && u.IsDelete == false);

                // Apply conditionally filtering on Tabs if it's greater than 0
                if (Tabs.HasValue && Tabs > 0)
                {
                    query = query.Where(u => u.Tabs == Tabs);
                }

                var formData = await query.Select(x => x.FormData).FirstOrDefaultAsync();

                if (formData != null && formData != "")
                    metaData = JsonConvert.DeserializeObject<List<MetaData>>(formData);

                return metaData;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetFormBuilderDatabyID - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<FormBuilderData> IsFormBuilderDataExists(FormBuilder formBuilder)
        {
            try
            {
                var query = _context.FormBuilderData
                    .Where(e => e.MenuId == formBuilder.MenuId && e.IsDelete == false);

                // Conditionally filter by Tabs if it has a value greater than 0
                if (formBuilder.Tabs.HasValue && formBuilder.Tabs > 0)
                {
                    query = query.Where(e => e.Tabs == formBuilder.Tabs);
                }

                return await query.FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(formBuilder.ModuleId, formBuilder.MenuId, "IsFormBuilderDataExists - Repository", ex.Message, ex.StackTrace, (int)formBuilder.LoginUserId);
                throw;
            }
        }
    }
}
