using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentApproval_AdditionalNotifyStaffRepo
    {
        public Task<List<IncidentApproval_AdditionalNotifyStaff>> GetAdditionalNotifiedStaffs(long IncidentApprovalId);
    }
}
