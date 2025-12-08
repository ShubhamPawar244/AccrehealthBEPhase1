using System.Threading.Tasks;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentRCA_DefaultContentRepo
    {
        public Task<string> GetRCADefaultContent(int ModuleId, int MenuId, long FaciltiyId, long LoginUserId, string ContentType);
    }
}
