using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentClosure_FormBuilderDataRepo
    {
        public Task<AllQuestionMetaData> GetFormBuilderQuestions(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId);
    }
}
