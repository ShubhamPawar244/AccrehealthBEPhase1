using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using System.Linq;
using Newtonsoft.Json;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentClosure_FormBuilderDataRepo : IIncidentClosure_FormBuilderDataRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public IncidentClosure_FormBuilderDataRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<AllQuestionMetaData> GetFormBuilderQuestions(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var questions = _context.IncidentClosure_FormBuilderData.Where(F => F.IncidentClosureId == IncidentClosureId && F.IsDelete == false).FirstOrDefault();

                AllQuestionMetaData allQuestionMetaData = new AllQuestionMetaData();
                if (questions != null)
                {
                    if (questions.MainCategoryFormData != null)
                        allQuestionMetaData.mainCategoryFormData = JsonConvert.DeserializeObject<List<MetaData>>(questions.MainCategoryFormData);

                    if (questions.MainCategoryFormValue != null)
                        allQuestionMetaData.mainCategoryFormValueData = JsonConvert.DeserializeObject<List<IncidentClosureMetaData>>(questions.MainCategoryFormValue);

                    if (questions.SubCategoryFormData != null)
                        allQuestionMetaData.subCategoryFormData = JsonConvert.DeserializeObject<List<MetaData>>(questions.SubCategoryFormData);

                    if (questions.SubCategoryFormValue != null)
                        allQuestionMetaData.subCategoryFormValueData = JsonConvert.DeserializeObject<List<IncidentClosureMetaData>>(questions.SubCategoryFormValue);

                    if (questions.IncidentDetailFormData != null)
                        allQuestionMetaData.incidentDetailFormData = JsonConvert.DeserializeObject<List<MetaData>>(questions.IncidentDetailFormData);

                    if (questions.IncidentDetailFormValue != null)
                        allQuestionMetaData.incidentDetailFormValueData = JsonConvert.DeserializeObject<List<IncidentClosureMetaData>>(questions.IncidentDetailFormValue);
                }

                return allQuestionMetaData;
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetFormBuilderQuestions - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
    }
}
