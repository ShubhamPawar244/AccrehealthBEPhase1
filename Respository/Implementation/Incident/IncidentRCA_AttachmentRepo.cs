using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using System.Linq;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentRCA_AttachmentRepo : IIncidentRCA_AttachmentRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public IncidentRCA_AttachmentRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<IncidentRCA_Attachment>> GetRCAAttachmentList(long RCAId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var eventSequences = _context.IncidentRCA_Attachment.Where(F => F.RCAId == RCAId && F.IsDelete == false).ToList();

                return eventSequences;
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetRCAAttachmentList - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
    }
}
