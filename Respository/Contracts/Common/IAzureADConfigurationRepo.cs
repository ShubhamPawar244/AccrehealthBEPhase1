using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;

namespace WebAPI.Respository.Contracts.Common
{
    public interface IAzureADConfigurationRepo
    {
        public Task<List<AzureADConfiguration>> GetAzureADConfiguration();
        public Task<List<AzureADConfiguration>> SaveAzureAD(int ADConfigurationId, List<AzureADConfiguration> azureADConfigurations);
    }
}
