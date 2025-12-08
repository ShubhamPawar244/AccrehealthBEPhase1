using Microsoft.AspNetCore.Mvc.Filters;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Services.Contracts.Common;


namespace WebAPI.Services.Implementation.Common
{
    public class EventLogActionFilter: Microsoft.AspNetCore.Mvc.Filters.IAsyncActionFilter
    {
        private readonly IEventLogService _eventLogService;

        public EventLogActionFilter(IEventLogService eventLogService)
        {
            _eventLogService = eventLogService;
        }

       

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Before the action executes
            var actionName = context.ActionDescriptor.DisplayName;
            var eventDetails = $"Executed action {actionName} with arguments {string.Join(", ", context.ActionArguments.Select(kv => kv.Key + "=" + kv.Value))}";
            await _eventLogService.LogEventAsync("","",actionName, eventDetails, "System");

            // Execute the action
            await next();

            // After the action executes (if needed)
        }
    }
}
