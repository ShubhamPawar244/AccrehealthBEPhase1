using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;

namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface ICompanyRepo
    {
        Task<PaginatedResponse<Company>> GetAllCompany(CompanyListParams companyListParams);
        Task<PaginatedResponse<Company>> GetAllCompanySearch(CompanyListParams companyListParams);

        public Task<Company> GetCompanybyId(long CompanyId, long LoginUserId, int moduleId, int menuId);

        public Task<Company> CreateCompany(Company company);

        public Task<Company> UpdateCompany(Company company);

        public Task<Company> DeleteCompany(long CompanyId, long LoginUserId, int moduleId, int MenuId);
        Task<object> GetLicenseDetailById(long companyId, long LoginUserId, int ModuleId, int MenuId);
        public Task<Company> LicenseUpdate(Company company);

        public Task<List<Company>> GetAllCompanyList();
    }
}
