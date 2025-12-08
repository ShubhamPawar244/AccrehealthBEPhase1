using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface ISubCategoryRepo
    {
        Task<List<object>> GetPageLoadSubCategory(int ModuleId, int MenuId, long LoginUserId, long MainCategoryId);
        Task<PaginatedResponse<object>> GetAllSubCategory(SubCategoryParams subCategoryParams);
        public Task<List<IM_IncidentSubCategory>> CreateSubCategory(IM_IncidentSubCategory subCategory);
        public Task<object> GetSubCategoryById(int SubCategoryId, long LoginUserId, int moduleId, int menuId);
        public Task<IM_IncidentSubCategory> UpdateSubCategory(IM_IncidentSubCategory subCategory);
        public Task<IM_IncidentSubCategory> DeleteSubCategory(int SubCategoryId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<object>> DownloadData(SubCategoryParams subCategoryParams);
    }
}
