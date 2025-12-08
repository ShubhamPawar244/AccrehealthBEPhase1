using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentInvestigation_Attachment")]
    public class InvestigationAttachment
    {
        [Key]
        public long InvestigationAttachmentId { get; set; }

        public long IncidentInvestigationId { get; set; }

        public int RowNo { get; set; }

        
        public string AutogenFileName { get; set; }

        
        public string OriginalFileName { get; set; }

       
        public string AutogenFilePath { get; set; }

      
        public string FilePath { get; set; }

        public bool IsDelete { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]

        public long IncidentId { get; set; }

        
    }
}
