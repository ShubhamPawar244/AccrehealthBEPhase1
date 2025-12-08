using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentClosure_ReoccurrenceLogRepo
    {
        public Task<List<IncidentClosure_ReoccurrenceLog>> GetReoccurrenceLog(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId);
    }
}
