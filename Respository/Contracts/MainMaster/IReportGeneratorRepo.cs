using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;

namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IReportGeneratorRepo
    {
        public Task<ReportGenerator> CreateReportGenerator(ReportGenerator reportGenerator);
        public Task<ReportGenerator> UpdateReportGenerator(ReportGenerator reportGenerator);
        public Task<ReportGenerator> DeleteReportGenerator(int id, long LoginUserId, int PageModuleId, int PageMenuId);
        public Task<bool> IsReportGeneratorExists(ReportGenerator reportGenerator);
        public Task<object> GetReportGeneratorbyID(int Id, long LoginUserId, int PageModuleId, int PageMenuId);
        public Task<PaginatedResponse<object>> GetAllReportGenerators(ReportGeneratorListParams reportGeneratorListParams, int ReportGeneratorId = 0);
    }
}
