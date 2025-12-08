using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_Incident_ActionTaken")]
    public class IncidentActionTaken
    {
        [Key]
        public long ImmediateActionId { get; set; }
        public long IncidentId { get; set; }
        public int RowNo { get; set; }
        public long ResponsibleStaffId { get; set; }
        public string ImmediateActionTaken { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]

        public string ResponsibleStaffName { get; set; }

        [NotMapped]

        public string DepartmentName { get; set; }

        [NotMapped]

        public string DesignationName { get; set; }
    }

}
