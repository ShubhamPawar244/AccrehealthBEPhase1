using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentDetailRepo
    {
        Task<List<object>> GetPageLoadIncidentDetail(int ModuleId, int MenuId, long LoginUserId, long SubCategoryId);
        Task<PaginatedResponse<object>> GetAllIncidentDetail(IncidentDetailParams incidentDetailParams);
        public Task<List<IM_IncidentDetail>> CreateIncidentDetail(IM_IncidentDetail incidentDetail);
        public Task<object> GetIncidentDetailById(int IncidentDetailId, long LoginUserId, int moduleId, int menuId);
        public Task<IM_IncidentDetail> UpdateIncidentDetail(IM_IncidentDetail incidentDetail);
        public Task<IM_IncidentDetail> DeleteIncidentDetail(int IncidentDetailId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<object>> DownloadData(IncidentDetailParams incidentDetailParams);
    }
}
