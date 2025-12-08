using WebAPI.Helpers.Common.Contracts;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Incident;
using System.Reflection;
using WebAPI.Services.Implementation.Common;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace WebAPI.Respository.Implementation.Incident
{
    public class Incident_FormBuilderDataRepo : IIncident_FormBuilderDataRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public Incident_FormBuilderDataRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<ReportIncidentFormData> GetReportIncidentFormData(int ModuleId, int MenuId, long LoginUserId, long IncidentId)
        {
            try
            {
                ReportIncidentFormData reportIncidentFormData = new ReportIncidentFormData();

                var formData = await _context.Incident_FormBuilderData.Where(u => u.IncidentId == IncidentId
                && u.IsDelete == false).FirstOrDefaultAsync();

                if (formData != null)
                {
                    if (formData.MainCategoryFormData != null && formData.MainCategoryFormData != "")
                        reportIncidentFormData.mainCategoryMetaData = JsonConvert.DeserializeObject<List<MainCategoryMetaData>>(formData.MainCategoryFormData);
                    if (formData.MainCategoryFormValue != null && formData.MainCategoryFormValue != "")
                        reportIncidentFormData.mainCategoryFormValue = JsonConvert.DeserializeObject<List<ReportIncidentMetaData>>(formData.MainCategoryFormValue);
                    if (formData.SubCategoryFormData != null && formData.SubCategoryFormData != "")
                        reportIncidentFormData.subCategoryMetaData = JsonConvert.DeserializeObject<List<SubCategoryMetaData>>(formData.SubCategoryFormData);
                    if (formData.SubCategoryFormValue != null && formData.SubCategoryFormValue != "")
                        reportIncidentFormData.subCategoryFormValue = JsonConvert.DeserializeObject<List<ReportIncidentMetaData>>(formData.SubCategoryFormValue);
                    if (formData.IncidentDetailFormData != null && formData.IncidentDetailFormData != "")
                        reportIncidentFormData.incidentDetailMetaData = JsonConvert.DeserializeObject<List<IncidentDetailMetaData>>(formData.IncidentDetailFormData);
                    if (formData.IncidentDetailFormValue != null && formData.IncidentDetailFormValue != "")
                        reportIncidentFormData.incidentDetailFormValue = JsonConvert.DeserializeObject<List<ReportIncidentMetaData>>(formData.IncidentDetailFormValue);
                }

                return reportIncidentFormData;
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetReportIncidentFormData - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
    }
}
