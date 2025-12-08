using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_Incident_OthersInvolved")]
    public class IncidentOthersInvolved
    {
        [Key]
        public long OthersInvolvedId { get; set; }
        public long? IncidentId { get; set; }
        public int? RowNo { get; set; }
        public string Name { get; set; }
        public int? Age { get; set; }
        public string Gender { get; set; }
        public string Details { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }
    }
}
