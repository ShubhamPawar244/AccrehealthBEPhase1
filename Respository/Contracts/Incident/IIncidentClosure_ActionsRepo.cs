using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentClosure_ActionsRepo
    {
        public Task<List<Actions>> GetActionsList(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId);
    }
}
