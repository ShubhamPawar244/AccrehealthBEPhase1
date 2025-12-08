using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Data;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentRCA_EventSequenceRepo : IIncidentRCA_EventSequenceRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public IncidentRCA_EventSequenceRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<IncidentRCA_EventSequence>> GetEventSequenceList(long RCAId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var eventSequences = _context.IncidentRCA_EventSequence.Where(F => F.RCAId == RCAId && F.IsDelete == false).ToList();

                return eventSequences;
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetEventSequenceList - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
    }
}
