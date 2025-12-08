using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Data;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentRCA_QARepo : IIncidentRCA_QARepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public IncidentRCA_QARepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<RCAQuestionAnswers>> GetRCAQuestionAnswerList(long RCAId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentRCAQuestions.AsQueryable();

                var resultQuery = from F in query
                                  join RQ in _context.IncidentRCA_QA on F.RCAQuestionstId equals RQ.RCAQuestionstId into rcaGroupList
                                  from RQA in rcaGroupList.DefaultIfEmpty() // Left join
                                  where F.IsDelete == false && (RQA == null || RQA.IsDelete == false) // Handle null for RQA
                                  orderby F.OrderSequence
                                  select new RCAQuestionAnswers
                                  {
                                      RCAQuestionsId = F.RCAQuestionstId,
                                      Questions = F.Questions,
                                      QuestionsContent = F.QuestionsContent,
                                      RootCause = RQA != null ? RQA.RootCause : null, // Handle null for left join
                                      RootCauseFinding = RQA != null ? RQA.RootCauseFinding : null,
                                      IsNotApplicable = RQA != null && RQA.IsNotApplicable == true, // Default to false if RQA is null
                                  };

                return await resultQuery.ToListAsync();
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetRCAQuestionAnswerList - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<List<RCAQuestionAnswers>> GetRCASavedQuestionAnswerList(long RCAId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentRCA_QA.AsQueryable();

                var resultQuery = from F in query
                                  join RQ in _context.IncidentRCAQuestions on F.RCAQuestionstId equals RQ.RCAQuestionstId
                                  where F.IsDelete == false
                                  orderby F.RCAQAId

                                  select new RCAQuestionAnswers
                                  {
                                      RCAQuestionsId = F.RCAQuestionstId,
                                      Questions = RQ.Questions,
                                      QuestionsContent = RQ.QuestionsContent,
                                      RootCause = F.RootCause,
                                      RootCauseFinding = F.RootCauseFinding,
                                      IsNotApplicable = F.IsNotApplicable,
                                  };

                return await resultQuery.ToListAsync();
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetRCASavedQuestionAnswerList - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
    }
}
