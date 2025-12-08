using System.Threading.Tasks;
using WebAPI.Models.MainMaster;

namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IMailCredentialsRepo
    {
        public Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        public Task<MM_MailCredentials> SubmitMailCredentials(MM_MailCredentials mailCredentials);
        public Task<MM_MailCredentials> GetMailCredentials(long FacilityId, int ModuleId);
    }
}
