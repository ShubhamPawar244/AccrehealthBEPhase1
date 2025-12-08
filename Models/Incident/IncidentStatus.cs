using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentStatus")]
    public class IM_IncidentStatus
    {
        [Key]
        public int IncidentStatusId { get; set; }
        public string IncidentStatus { get; set; }
        public string DisplayName { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }
    }

}
