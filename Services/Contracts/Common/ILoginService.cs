using System.Threading.Tasks;
using WebAPI.Models.Common;

namespace WebAPI.Services.Contracts.Common
{
    public interface ILoginService
    {
        public Task<UserAuthResult> AuthenticateUser(string EmailId, string ADUserLogonName, string EmployeeId, string password, string Provider, string IpAddress);
        public Task<UserDetail> getUserDetail(string EmployeeId);

        public Task<UserDetailReset> getResetPasswordUserDetail(string EmployeeId);
        public Task<Result> getAllMenu(string EmployeeId, long FacilityId);
        public Task<object> getFacilityRBAC(string EmployeeId);
        public Task<Result> getLicenseDetail(string CompanyCode);
        public Task<Result> getADDetail();
        public Task<Result> getAzureDetails(string CompanyCode);
        public Task<Result> ForgotPasswordMailTrigger(string EmployeeId);
        public Task<Result> StaffAccessLock(string EmployeeId);
        public Task<Result> TriggerOTPMail(UserMailOTP userMailOTP);
        Task<Result> ResetPasswordAsync(ResetPasswordModel model);
        public Task LogAsync(string ipAddress, string macAddress, string systemName);
    }
}
