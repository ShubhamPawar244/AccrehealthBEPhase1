using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentRCA_Attachment")]
    public class IncidentRCA_Attachment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long RCAAttachmentId { get; set; }
        public long RCAId { get; set; }
        public int RowNo { get; set; }
        public string AutogenFileName { get; set; }
        public string OriginalFileName { get; set; }
        public string OriginalFilePath { get; set; }
        public string AutogenFilePath { get; set; }
        public bool IsDelete { get; set; }
    }
}
