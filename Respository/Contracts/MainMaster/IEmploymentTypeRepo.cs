using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IEmploymentTypeRepo
    {
        public Task<List<MM_EmploymentType>> CreateEmploymentType(MM_EmploymentType employmentType);
        public Task<MM_EmploymentType> UpdateEmploymentType(MM_EmploymentType employmentType);
        public Task<MM_EmploymentType> DeleteEmploymentType(int id, long LoginUserId, int moduleId, int MenuId);
        public Task<bool> IsEmploymentTypeExists(MM_EmploymentType employmentType);
        public Task<MM_EmploymentType> GetEmploymentTypebyID(int Id, long LoginUserId, int ModuleId, int MenuId);
        public Task<PaginatedResponse<MM_EmploymentType>> GetAllEmploymentTypes(EmploymentTypeListParams employmentTypeListParams);
        public Task<PaginatedResponse<MM_EmploymentType>> GetAllEmploymentTypesSearch(EmploymentTypeListParams employmentTypeListParams);
    }
}
