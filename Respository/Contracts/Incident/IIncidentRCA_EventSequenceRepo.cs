

using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentRCA_EventSequenceRepo
    {
        public Task<List<IncidentRCA_EventSequence>> GetEventSequenceList(long RCAId, int ModuleId, int MenuId, long LoginUserId);
    }
}
