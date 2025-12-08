using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentDashboardRepo
    {
        #region Count
        Task<object> PageLoadActionData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        Task<object> GenerateIncidentDashBoardFilterReport(IncidentDashboardReportParams IncidentDashboardReportParams);
        Task<PaginatedResponse<Dictionary<string, object>>> GetIncidentDetails(IncidentDashboardReportParams IncidentDashboardReportParams);
        #endregion
    }
}
