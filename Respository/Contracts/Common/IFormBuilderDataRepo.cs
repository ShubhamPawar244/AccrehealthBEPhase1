using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;

namespace WebAPI.Respository.Contracts.Common
{
    public interface IFormBuilderDataRepo
    {
        public Task<FormBuilderData> SaveFormBuilder(FormBuilder formBuilder);
        public Task<List<MetaData>> GetFormBuilderDatabyID(int MenuId, long LoginUserId, int ModuleId, int? Tabs);
        public Task<FormBuilderData> IsFormBuilderDataExists(FormBuilder formBuilder);
    }
}
