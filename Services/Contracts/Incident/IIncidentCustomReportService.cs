using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.Incident
{
    public interface IIncidentCustomReportService
    {
        #region Count
        Task<APIResult> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        public Task<APIResult> CreateReportName(CustomReportBuilder customReportBuilder);
        public Task<APIResult> GetReportDetails(CustomReportBuilderParams customReportBuilderParams);
        public Task<APIResult> SubmitReportFields(CustomReportBuilderDetailSubmit customReportBuilderDetailSubmit);
        Task<APIResult> GenerateExcelReport(CustomReportGenerateParams customReportGenerateParams);

        #endregion
    }
}
