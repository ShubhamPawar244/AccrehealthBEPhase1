using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;

namespace WebAPI.Respository.Contracts.Common
{
    public interface IDataSyncNotifiedStaffsRepo
    {
        public Task<List<DataSyncNotifiedStaffs>> GetDataSyncNotifiedStaffs();
        public Task<List<DataSyncNotifiedStaffs>> SaveNotifyStaffs(int ADConfigurationId, List<DataSyncNotifiedStaffs> dataSyncNotifiedStaffs);

    }
}
