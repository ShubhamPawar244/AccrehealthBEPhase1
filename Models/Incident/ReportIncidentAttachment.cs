using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_ReportIncident_Attachment")]
    public class ReportIncidentAttachment
    {
        [Key]
        public long IncidentAttachmentId { get; set; }
        public long IncidentId { get; set; }
        public int RowNo { get; set; }
        public string AutogenFileName { get; set; }
        public string OriginalFileName { get; set; }
        public string OriginalFilePath { get; set; }
        public string AutogenFilePath { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }
    }

}
