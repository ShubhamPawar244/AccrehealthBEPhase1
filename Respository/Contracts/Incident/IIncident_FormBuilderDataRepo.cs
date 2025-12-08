using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncident_FormBuilderDataRepo
    {
        public Task<ReportIncidentFormData> GetReportIncidentFormData(int ModuleId, int MenuId, long LoginUserId, long IncidentId);
    }
}
