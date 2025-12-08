using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentClosure_AttachmentRepo
    {
        public Task<List<IncidentClosure_Attachment>> GetClosureAttachmentList(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId);
    }
}
