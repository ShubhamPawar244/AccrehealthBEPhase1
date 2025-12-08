using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentApproval_RequestedLogRepo
    {
        public Task<List<IncidentApproval_RequestedLog>> GetRequestedHistory(long IncidentId);
    }
}
