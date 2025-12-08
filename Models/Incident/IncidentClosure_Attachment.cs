using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentClosure_Attachment")]
    public class IncidentClosure_Attachment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IncidentAttachmentId { get; set; }
        public long IncidentClosureId { get; set; }
        public int RowNo { get; set; }
        public string AutogenFileName { get; set; }
        public string OriginalFileName { get; set; }
        public string OriginalFilePath { get; set; }
        public string AutogenFilePath { get; set; }
        public bool IsDelete { get; set; }

        public IncidentClosure_Attachment Clone()
        {
            return (IncidentClosure_Attachment)this.MemberwiseClone();
        }
    }

    public class IncidentClosure_AttachmentSave
    {
        public int RowNo { get; set; }
        public string AutogenFileName { get; set; }
        public string OriginalFileName { get; set; }
        public string OriginalFilePath { get; set; }
        public string AutogenFilePath { get; set; }
    }
}
