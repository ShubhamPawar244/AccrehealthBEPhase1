using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentClosure_NegligenceStaffRepo
    {
        public Task<List<NegligenceStaff>> GetNegligenceStaffList(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId);
    }
}
