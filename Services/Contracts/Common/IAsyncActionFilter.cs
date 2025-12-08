using System.Threading.Tasks;

namespace WebAPI.Services.Contracts.Common
{
    public interface IAsyncActionFilter
    {

      public Task LogEventAsync(string eventName, string eventDetails, string performedBy);
        
    }
}
