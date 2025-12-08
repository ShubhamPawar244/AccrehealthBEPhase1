using System.Threading.Tasks;
using WebAPI.Models.Common;

namespace WebAPI.Respository.Contracts.Common
{
    public interface IADConfigurationRepo
    {
        public Task<ADConfiguration> GetADConfiguration();
        public Task<ADConfiguration> CreateADConfiguration(ADConfiguration adConfiguration);
        public Task<ADConfiguration> UpdateADConfiguration(ADConfiguration adConfiguration);
    }
}
