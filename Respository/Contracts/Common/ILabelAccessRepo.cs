using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;

namespace WebAPI.Respository.Contracts.Common
{
    public interface ILabelAccessRepo
    {
        Task<object> getLabelDetail(int MenuId, int ModuleId);
        Task<object> getFieldAccess(int MenuId, int ModuleId);
        Task<object> GetFieldLabelData(LabelResourceListParams labelResourceListParams);
        Task<LabelResource> UpdateLabelResource(LabelResource labelResource);
        Task<object> GetFieldLabelList(LabelResourceListParams labelResourceListParams);
    }
} 
