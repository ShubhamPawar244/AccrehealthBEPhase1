using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentRCA_AttachmentRepo
    {
        public Task<List<IncidentRCA_Attachment>> GetRCAAttachmentList(long RCAId, int ModuleId, int MenuId, long LoginUserId);
    }
}
