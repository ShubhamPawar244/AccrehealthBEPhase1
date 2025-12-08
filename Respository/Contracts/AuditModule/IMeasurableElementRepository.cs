


using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;

namespace WebAPI.Repositories.AuditModule
{
   
    public interface IMeasurableElementRepository
    {
       Task<List<am_MeasurableElement>> GetByTemplateIdAsync(int templateId);
        Task<List<am_MeasurableElement>> GetByStandardIdAsync(int standardId);
        Task<am_MeasurableElement> GetByIdAsync(int standardId, int id);
        Task<am_MeasurableElement> CreateAsync(am_MeasurableElement measurableElement);
        Task UpdateMEAsync(am_MeasurableElement measurableElement);
        Task<bool> DeleteMEByIdAsync(int id);
        Task<bool> MECodeExistsInTemplateAsync(int templateId, string code);
        Task UpdateMEOrderAsync(int meId, int displayOrder);
        Task BulkUpdateMEOrdersAsync(Dictionary<int, int> meOrders);
        Task<bool> TemplateExistsAsync(int templateId);
        Task<bool> StandardExistsAsync(int standardId);
        Task UpdateTemplateHasStandardsAsync(int templateId);
        Task<int> GetTemplateIdByStandardIdAsync(int standardId);
        Task<List<AM_Compliance>> GetCompliancesByTemplateIdAsync(int templateId);
        Task<List<AM_Metric>> GetMetricsByTemplateIdAsync(int templateId);

        Task<am_MeasurableElement> GetByMeIdAsync(int meId);

        Task LoadMetricsForMeasurableElementsAsync(IEnumerable<am_MeasurableElement> measurableElements);

    }
}