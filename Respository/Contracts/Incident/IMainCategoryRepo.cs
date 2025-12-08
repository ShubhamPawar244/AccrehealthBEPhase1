using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IMainCategoryRepo
    {
        Task<List<object>> GetPageLoadMainCategory(int ModuleId, int MenuId, long LoginUserId, long AffectedCategoryId, long HeaderFacilityId);
        Task<PaginatedResponse<object>> GetAllMainCategory(MainCategoryParams mainCategoryParams);
        public Task<List<IM_MainCategory>> CreateMainCategory(IM_MainCategory mainCategory);
        public Task<object> GetMainCategoryById(int MainCategoryId, long LoginUserId, int moduleId, int menuId);
        public Task<IM_MainCategory> UpdateMainCategory(IM_MainCategory mainCategory);
        public Task<IM_MainCategory> DeleteMainCategory(int MainCategoryId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<object>> DownloadData(MainCategoryParams mainCategoryParams);
    }
}
