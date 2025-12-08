using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentCustomReportRepo
    {
        #region Count
        Task<object> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        public Task<List<CustomReportBuilder>> CreateReportName(CustomReportBuilder customReportBuilder);
        public Task<object> GetReportDetails(CustomReportBuilderParams customReportBuilderParams);
        public Task<bool> SubmitReportFields(CustomReportBuilderDetailSubmit customReportBuilderDetailSubmit);
        public Task<List<object>> GenerateExcelReport(CustomReportGenerateParams customReportGenerateParams);

        #endregion
    }
}
