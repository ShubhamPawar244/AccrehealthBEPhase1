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
    public class IncidentClosure_AttachmentRepo : IIncidentClosure_AttachmentRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public IncidentClosure_AttachmentRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<IncidentClosure_Attachment>> GetClosureAttachmentList(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var attachment = _context.IncidentClosure_Attachment.Where(F => F.IncidentClosureId == IncidentClosureId && F.IsDelete == false).ToList();

                return attachment;
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetClosureAttachmentList - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
    }
}
