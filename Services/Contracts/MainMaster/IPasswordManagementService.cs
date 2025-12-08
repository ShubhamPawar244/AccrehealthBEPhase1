using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using APIResult = WebAPI.Models.Common.Result;
namespace WebAPI.Services.Contracts.MainMaster
{
    public interface IPasswordManagementService
    {
        #region Password Policy
        Task<APIResult> GetPasswordPolicy(int LoginUserId);
        Task<APIResult> CreatePasswordPolicy(PasswordPolicy passwordPolicy);
        Task<APIResult> UpdatePasswordPolicy(PasswordPolicy passwordPolicy);
        #endregion

        #region Password Management
        Task<APIResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> UpdatePassword(PasswordMaster passwordMaster);
        Task<APIResult> GetPasswordData(int ModuleId, int MenuId, long LoginUserId, long UserId);
        Task<APIResult> StaffCredentialsMailTrigger(string UserIds, int ModuleId, int MenuId, long LoginUserId, long FacilityId);
        Task<APIResult> GetAllStaff(StaffListParams staffListParams);
        #endregion
    }
}
