using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentApproval_ReAssignedOpinionLogRepo
    {
        public Task<List<IncidentApproval_ReAssignedOpinionLog>> GetReAssignedOpinionHistory(long IncidentApprovalId);
    }
}
