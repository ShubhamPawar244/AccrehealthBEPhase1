using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentRCA_QARepo
    {
        public Task<List<RCAQuestionAnswers>> GetRCAQuestionAnswerList(long RCAId, int ModuleId, int MenuId, long LoginUserId);
        public Task<List<RCAQuestionAnswers>> GetRCASavedQuestionAnswerList(long RCAId, int ModuleId, int MenuId, long LoginUserId);
    }
}
