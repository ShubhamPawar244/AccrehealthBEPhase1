using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using APIResult = WebAPI.Models.Common.Result;
using WebAPI.Models.MainMaster;
using WebAPI.Models.Common;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace WebAPI.Services.Contracts.MainMaster
{
    public interface ICompanyService
    {


        Task<APIResult> GetAllCompany(CompanyListParams companyListParams);
        Task<APIResult> GetAllCompanySearch(CompanyListParams companyListParams);
        Task<APIResult> CreateCompany(Company company);
        Task<APIResult> UpdateCompany(Company company);
        Task<APIResult> DeleteCompany(long companyId, long LoginUserId, int MenuId);
        Task<APIResult> GetCompanyById(long companyId, long LoginUserId);
        Task<APIResult> GetLicenseDetailById(long companyId, long LoginUserId, int ModuleId, int MenuId);
        Task<APIResult> LicenseUpdate(Company company);

    }
}
