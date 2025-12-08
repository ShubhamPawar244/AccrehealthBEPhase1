using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.MainMaster
{
    public interface IReportGeneratorService
    {
        public Task<APIResult> GetAllReportGenerators(ReportGeneratorListParams reportGeneratorListParams);
        public Task<APIResult> CreateReportGenerator(ReportGenerator reportGenerator);
        public Task<APIResult> UpdateReportGenerator(ReportGenerator reportGenerator);
        public Task<APIResult> DeleteReportGenerator(int ReportGeneratorId, long LoginUserId, int PageModuleId, int PageMenuId);
        public Task<APIResult> GetReportGeneratorById(int ReportGeneratorId, long LoginUserId, int PageModuleId, int PageMenuId);
    }
}
