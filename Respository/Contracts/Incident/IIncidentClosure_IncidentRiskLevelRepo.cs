using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentClosure_IncidentRiskLevelRepo
    {
        public Task<List<IncidentRiskLevelClosure>> GetIncidentRiskLevelClosureList(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId);
    }
}
