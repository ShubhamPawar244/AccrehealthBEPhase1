using System.Threading.Tasks;

namespace WebAPI.Services.Contracts.Common
{
    public interface ITokenService
    {
        Task<string> ValidateAndRefreshTokenAsync(string token);
    }
}
