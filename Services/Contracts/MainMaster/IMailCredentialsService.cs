using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using WebAPI.Models.MainMaster;
using APIResult = WebAPI.Models.Common.Result;
namespace WebAPI.Services.Contracts.MainMaster
{
    public interface IMailCredentialsService
    {
        Task<APIResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> SubmitMailCredentials(MM_MailCredentials mailCredentials);
    }
}
