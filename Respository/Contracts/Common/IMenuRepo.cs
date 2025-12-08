using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;

namespace WebAPI.Respository.Contracts.Common
{
    public interface IMenuRepo
    {
        public Task<PaginatedResponse<object>> GetAllMenuList(int ModuleId);
        public Task<List<Menu>> UpdateMenuList(List<Menu> menu);
        public Task<PaginatedResponse<object>> GetQuestionsMenuList(int ModuleId, int MenuId, long LoginUserId);
    }
}
