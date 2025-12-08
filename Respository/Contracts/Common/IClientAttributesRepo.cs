using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;

namespace WebAPI.Respository.Contracts.Common
{
    public interface IClientAttributesRepo
    {
        public Task<List<ClientAttributes>> GetAllClientAttributes();
        public Task<List<ClientAttributes>> UpdateClientAttributes(List<ClientAttributes> clientAttributes, long LoginUserId, ADConfiguration adConfiguration, long eventId);
        public Task<List<ClientAttributes>> GetRequiredClientAttributes(string adIdentityProvider);
    }
}
