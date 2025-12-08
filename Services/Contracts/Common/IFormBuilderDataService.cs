using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.Common
{
    public interface IFormBuilderDataService
    {
        public Task<APIResult> SaveFormBuilder(FormBuilder formBuilder);
        public Task<APIResult> GetFormBuilderById(int MenuId, long LoginUserId, int ModuleId, long HeaderFacility, int? Tabs);
    }
}
