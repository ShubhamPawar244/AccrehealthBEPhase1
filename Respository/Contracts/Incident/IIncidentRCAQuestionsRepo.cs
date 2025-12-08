using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentRCAQuestionsRepo
    {
        public Task<List<RCAQuestions>> GetRCAQuestions(int ModuleId, int MenuId, long FaciltiyId, long LoginUserId);
    }
}
