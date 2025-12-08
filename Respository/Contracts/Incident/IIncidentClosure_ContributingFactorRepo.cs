using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentClosure_ContributingFactorRepo
    {
        public Task<List<ContributingFactor>> GetContributingFactorList(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId);
    }
}
