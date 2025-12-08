using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models.Incident;
using System.Collections.Generic;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentRCAQuestionsRepo : IIncidentRCAQuestionsRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public IncidentRCAQuestionsRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<RCAQuestions>> GetRCAQuestions(int ModuleId, int MenuId, long FaciltiyId, long LoginUserId)
        {
            try
            {
                var rcaQuestions = _context.IncidentRCAQuestions
                    .Where(x => x.FacilityId == FaciltiyId && x.IsDelete == false).OrderBy(x => x.OrderSequence)
                    .Select(x => new RCAQuestions
                    {
                        RCAQuestionstId = x.RCAQuestionstId,
                        Questions = x.Questions,
                        QuestionsContent = x.QuestionsContent
                    }
                    ).ToList();

                return rcaQuestions;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetRCAQuestions - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
    }
}
