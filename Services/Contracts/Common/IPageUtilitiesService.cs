using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.Common
{
    public interface IPageUtilitiesService
    {
        #region Module List
        public Task<APIResult> GetAllModuleList(ModuleListParams moduleListParams);
        public Task<APIResult> UpdateModuleList(List<ModuleList> moduleList);
        #endregion

        #region Menu List
        public Task<APIResult> GetAllMenuList(MenuListParams menuListParams);
        public Task<APIResult> UpdateMenuList(List<Menu> menuList);
        #endregion

        #region Field Access List
        public Task<APIResult> GetAllFieldAccessList(PageUtilityListParams pageUtilityListParams);
        public Task<APIResult> UpdateFieldAccessList(List<PageUtility> fieldAccessList);
        public Task<APIResult> GetAllSubPageList(int ModuleId, int MenuId, long LoginUserId);
        #endregion

        #region Field Utilities 
        public Task<APIResult> GetFieldlabelByName(LabelResourceListParams labelResourceListParams);
        public Task<APIResult> GetFieldlabelList(LabelResourceListParams labelResourceListParams);
        public Task<APIResult> UpdateFieldLabel(LabelResource labelResource);
        #endregion
    }
}
