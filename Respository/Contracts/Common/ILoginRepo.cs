using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;

namespace WebAPI.Respository.Contracts.Common
{
    public interface ILoginRepo
    {
        Task<UserAuthResult> AuthenticateUser(string EmailId, string ADUserLogonName, string EmployeeID, string Password, string Provider, string IPAddress);
        Task<UserDetail> getUserDetail(string EmployeeId);
        Task<UserDetailReset> getResetPasswordUserDetail(string EmployeeId);
        Task<IEnumerable<UserMenu>> getAllMenu(string EmployeeId, long FacilityId);
        Task<object> getFacilityRBAC(string EmployeeId);
        Task<UserCompany> getLicenseDetail(string CompanyCode);
        Task<object> getADDetail();
        Task<object> getAzureDetails(string CompanyCode);
        Task<object> StaffAccessLock(string EmployeeId);
        Task<string> TriggerOTPMail(UserMailOTP userMailOTP);
        Task<bool> UpdatePasswordAsync(string employeeId, string encryptedPassword);
        public Task LogAsync(string ipAddress, string macAddress, string systemName);
    }
}
