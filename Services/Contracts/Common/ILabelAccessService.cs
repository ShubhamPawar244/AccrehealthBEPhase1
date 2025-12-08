using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;

namespace WebAPI.Services.Contracts.Common
{
    public interface ILabelAccessService
    { 
        public Task<object> getLabelDetail(int MenuId, int ModuleId);
        public Task<object> getFieldAccess(int MenuId, int ModuleId);
    }
}
