using System.Threading.Tasks;
using WebAPI.Models.MainMaster;

namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IChangePasswordLogRepo
    {
        Task<bool> GetExistPassword(PasswordMaster passwordMaster);
    }
}
