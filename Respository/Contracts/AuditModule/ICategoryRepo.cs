using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using static WebAPI.Models.AuditModule.Category;

namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface ICategoryRepo
    {
        Task<IList<MainCategory>> GetAllCategory();
        Task<IList<SubCategory>> GetAllSubCategory();
        Task<MainCategory> GetCategoryById(int categoryId);
        public Task<MainCategory> CreateMainCategory(MainCategory company);
        public Task<MainCategory> UpdateMainCategory(MainCategory company);
        public Task<MainCategory> DeleteMainCatgory(long CategoryId, long LoginUserId, int moduleId, int MenuId);
        Task<SubCategory> GetSubCategoryById(int categoryId);
        public Task<SubCategory> CreateSubCategory(SubCategory company);
        public Task<SubCategory> UpdateSubCategory(SubCategory company);
        public Task<SubCategory> DeleteSubCatgory(long CategoryId, long LoginUserId, int moduleId, int MenuId);




    }






}
