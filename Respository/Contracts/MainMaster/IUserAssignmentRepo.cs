using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;

namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IUserAssignmentRepo
    {
        public Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        Task<PaginatedResponse<object>> GetAllUserAssignment(UserAssignmentListParams userAssignmentListParams);
        public Task<object> GetUserAssignmentByID(long UserId, long LoginUserId, int ModuleId, int MenuId);

        // public Task<MM_UserAssignment> CreateUserAssignment(MM_UserAssignment userAssignment);
        public Task<MM_UserAssignment> GetUserAssignmentByUserAndRoleAsync(int userId, int roleId);
        Task AddUserAssignmentAsync(MM_UserAssignment userAssignment);
        Task UpdateUserAssignmentAsync(MM_UserAssignment userAssignment);
        Task SaveChangesAsync();
        public Task<UpdateUserAssignment> UpdateUserAssignment(UpdateUserAssignment userAssignment);

        public Task<List<object>> DownloadData(UserAssignmentListParams userAssignmentListParams);
    }
}
