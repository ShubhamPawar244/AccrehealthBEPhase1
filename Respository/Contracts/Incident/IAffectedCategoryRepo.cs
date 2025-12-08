using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IAffectedCategoryRepo
    {
        public Task<List<object>> GetPageLoadFacility(int ModuleId, int MenuId, long LoginUserId);
        Task<List<object>> GetPageLoadAffectedCategory(int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId);
        Task<PaginatedResponse<object>> GetAllAffectedCategory(AffectedCategoryParams affectedCategoryParams);
        public Task<List<IM_AffectedCategory>> CreateAffectedCategory(IM_AffectedCategory affectedCategory);
        public Task<object> GetAffectedCategoryById(int AffectedCategoryId, long LoginUserId, int moduleId, int menuId);
        public Task<IM_AffectedCategory> UpdateAffectedCategory(IM_AffectedCategory affectedCategory);
        public Task<IM_AffectedCategory> DeleteAffectedCategory(int AffectedCategoryId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<object>> GetQueryExecution(AffectedCategoryParams affectedCategory);
        public Task<List<object>> DownloadData(AffectedCategoryParams affectedCategory);
    }
}
