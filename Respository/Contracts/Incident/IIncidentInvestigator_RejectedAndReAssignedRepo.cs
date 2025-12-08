using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentInvestigator_RejectedAndReAssignedRepo
    {
        public Task<List<IncidentInvestigator_RejectedAndReAssigned>> GetRejectedHistory(long IncidentApprovalId);
        public Task<List<IncidentInvestigator_RejectedAndReAssigned>> GetReAssignInvestigatorHistory(long IncidentApprovalId);
        public Task<List<ReplaceHistory>> GetReplaceHistory(long IncidentApprovalId);
    }
}
