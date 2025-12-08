using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_Actions_Attachment")]
    public class Actions_Attachment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ActionsAttachmentId { get; set; }
        public long ActionsId { get; set; }
        public int RowNo { get; set; }
        public string AutogenFileName { get; set; }
        public string OriginalFileName { get; set; }
        public string OriginalFilePath { get; set; }
        public string AutogenFilePath { get; set; }
        public bool IsDelete { get; set; }
    }

    public class ActionAttachments
    {
        public long ActionsAttachmentId { get; set; }
        public long ActionsId { get; set; }
        public int RowNo { get; set; }
        public string AutogenFileName { get; set; }
        public string OriginalFileName { get; set; }
        public string OriginalFilePath { get; set; }
        public string AutogenFilePath { get; set; }
        public bool IsDelete { get; set; }
    }
}
