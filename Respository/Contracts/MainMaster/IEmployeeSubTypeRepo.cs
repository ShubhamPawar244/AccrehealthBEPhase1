using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;

namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IEmployeeSubTypeRepo
    {
        public Task<List<MM_EmployeeSubType>> CreateEmployeeSubType(MM_EmployeeSubType employeeSubType);
        public Task<MM_EmployeeSubType> UpdateEmployeeSubType(MM_EmployeeSubType employeeSubType);
        public Task<MM_EmployeeSubType> DeleteEmployeeSubType(int id, long LoginUserId, int moduleId, int MenuId);
        public Task<bool> IsEmployeeSubTypeExists(MM_EmployeeSubType employeeSubType);
        public Task<MM_EmployeeSubType> GetEmployeeSubTypebyID(int Id, long LoginUserId, int ModuleId, int MenuId);
        public Task<PaginatedResponse<MM_EmployeeSubType>> GetAllEmployeeSubTypes(EmployeeSubTypeListParams employeeSubTypeListParams);
        public Task<PaginatedResponse<MM_EmployeeSubType>> GetAllEmployeeSubTypesSearch(EmployeeSubTypeListParams employeeSubTypeListParams);
    }
}
