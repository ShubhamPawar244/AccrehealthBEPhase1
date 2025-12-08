using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;

namespace WebAPI.Respository.Contracts.Common
{
    public interface IGroupConfigRepo
    {
        public Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        public Task<GroupConfig> CreateUpdateGroupConfig(GroupConfig groupConfig);
    }
}
