using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using System.Linq;
using DocumentFormat.OpenXml.Office2021.Excel.RichDataWebImage;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentRCA_DefaultContentRepo : IIncidentRCA_DefaultContentRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public IncidentRCA_DefaultContentRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<string> GetRCADefaultContent(int ModuleId, int MenuId, long FaciltiyId, long LoginUserId, string ContentType)
        {
            try
            {
                var defaultContent = await _context.IncidentRCA_DefaultContent
                    .Where(x => x.FacilityId == FaciltiyId && x.IsDelete == false && x.ContentType == ContentType)
                    .Select(x => x.Content).FirstOrDefaultAsync();

                return defaultContent;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetRCADefaultContent - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
    }
}
