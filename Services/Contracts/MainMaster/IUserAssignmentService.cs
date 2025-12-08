using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.MainMaster
{
    public interface IUserAssignmentService
    {
        Task<APIResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> GetAllUserAssignment(UserAssignmentListParams userAssignmentListParams);
        Task<APIResult> GetUserAssignmentById(long UserId, long LoginUserId, int MenuId);
       // Task<APIResult> CreateUserAssignment(MM_UserAssignment userAssignment);
        Task<APIResult> UpdateUserAssignment(UpdateUserAssignment userAssignment);
        Task<APIResult> DownloadData(UserAssignmentListParams userAssignmentListParams, string DownloadType);
    }

}
