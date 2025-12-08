

using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;

namespace WebAPI.Services.Contracts.AuditModule
{
   
    public interface IMeasurableElementService
    {
      Task<Result> GetMEsByTemplateIdAsync(int templateId);
        Task<Result> GetMEsByStandardIdAsync(int standardId);
        Task<Result> GetMEByIdAsync(int standardId, int id);
        Task<Result> CreateMEAsync(int standardId, am_MeasurableElement measurableElement);
        Task<Result> UpdateMEAsync(int standardId, int id, am_MeasurableElement measurableElement);
        Task<Result> DeleteMEAsync(int standardId, int id);
        Task<Result> UpdateMEDisplayOrderAsync(int standardId, int id, int displayOrder); // Updated
        Task<Result> ReorderMEsAsync(int standardId, Dictionary<int, int> meOrders);
        Task<bool> TemplateExistsAsync(int templateId);
        Task<bool> StandardExistsAsync(int standardId);
    }
}