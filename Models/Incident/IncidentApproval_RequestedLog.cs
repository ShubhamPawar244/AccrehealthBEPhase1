using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentApproval_RequestedLog")]
    public class IncidentApproval_RequestedLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long RequestIncidentId { get; set; }
        public long IncidentId { get; set; }
        public long RequestedUserId { get; set; }
        public DateTime RequestedDate { get; set; }
        public string RequestedRemarks { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]
        public string RequestedUserName { get; set; }
        [NotMapped]
        public string Department { get; set; }
        [NotMapped]
        public string Designation { get;set; }
    }
}
