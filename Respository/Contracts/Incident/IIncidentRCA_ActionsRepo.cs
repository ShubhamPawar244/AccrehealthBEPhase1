using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentRCA_ActionsRepo
    {
        public Task<List<RCAActions>> GetRCAActionsList(long RCAId, int ModuleId, int MenuId, long LoginUserId);
    }
}
