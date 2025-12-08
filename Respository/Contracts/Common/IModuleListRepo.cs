using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;

namespace WebAPI.Respository.Contracts.Common
{
    public interface IModuleListRepo
    {
        public Task<PaginatedResponse<object>> GetAllModuleList();
        public Task<List<ModuleList>> UpdateModuleList(List<ModuleList> moduleList);
    }
}
