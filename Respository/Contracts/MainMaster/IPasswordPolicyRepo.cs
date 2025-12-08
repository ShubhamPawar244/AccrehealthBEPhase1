using System.Threading.Tasks;
using WebAPI.Models.MainMaster;

namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IPasswordPolicyRepo
    {
        Task<object> GetPasswordPolicy();
        Task<PasswordPolicy> CreatePasswordPolicy(PasswordPolicy passwordPolicy);
        Task<PasswordPolicy> UpdatePasswordPolicy(PasswordPolicy passwordPolicy);
        Task<string> CheckPasswordPolicy(PasswordMaster passwordMaster);
    }
}
