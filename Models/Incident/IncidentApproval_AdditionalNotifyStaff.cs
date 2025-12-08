using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_im_IncidentApproval_AdditionalNotifyStaff")]
    public class IncidentApproval_AdditionalNotifyStaff
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ApprovalAdditionalNotifyId { get; set; }
        public long IncidentApprovalId { get; set; }
        public int RowNo { get; set; }
        public long AdditionalStaffId { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]
        public string UserName { get; set; }

        [NotMapped]
        public string Department { get; set; }

        [NotMapped]
        public string Designation { get; set; }

        [NotMapped]
        public string FacilityName { get; set; }

        [NotMapped]
        public long FacilityId { get; set; }
    }
}
