using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.MainMaster;
using static WebAPI.Models.AuditModule.Category;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.AuditModule

{
    public interface ICategoryService
    {
        //main category 
        Task<IList<MainCategory>> GetAllCategory();
        Task<MainCategory> GetCategoryById(int id);
        Task<APIResult> CreateMainCategory(MainCategory category);
        Task<APIResult> UpdateMainCategory(MainCategory category);
        Task<APIResult> DeleteMainCatgory(long companyId, long LoginUserId, int MenuId);

        //sub categor
        Task<IList<SubCategory>> GetAllSubCategory();
        Task<SubCategory> GetSubCategoryById(int id);
        Task<APIResult> CreateSubCategory(SubCategory subcategory);
        Task<APIResult> UpdateSubCategory(SubCategory subCategory);
        Task<APIResult> DeleteSubCategory(long categoryId, long loginUserId, int menuId);
    }
}
