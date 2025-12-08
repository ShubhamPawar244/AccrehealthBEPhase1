using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;

namespace WebAPI.Respository.Contracts.Common
{
    public interface IPageUtilitiesRepo
    {
        public Task<PaginatedResponse<object>> GetAllFieldAccessList(PageUtilityListParams pageUtilityListParams);
        public Task<List<PageUtility>> UpdateFieldAccessList(List<PageUtility> pageUtility);
        public Task<List<string>> GetSubPageList(int ModuleId, int MenuId);
    }
}
