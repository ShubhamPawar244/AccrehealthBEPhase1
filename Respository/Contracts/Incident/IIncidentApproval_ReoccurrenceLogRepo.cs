using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentApproval_ReoccurrenceLogRepo
    {
        public Task<List<IncidentApproval_ReoccurrenceLog>> GetReoccurenceList(long IncidentApprovalId);
    }
}
