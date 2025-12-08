using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MailLog")]
    public class MailLog
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long MailLogId { get; set; }
        public long FacilityId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public int TemplateId { get; set; }
        public string MailSubject { get; set; }
        public string FromMailId { get; set; }
        public string ToMailId { get; set; }
        public string CCMailId { get; set; }
        public string LogType { get; set; }
        public string ToUserId { get; set; }
        public string ReferenceNo { get; set; }
        public string ReminderRemarks { get; set; }
        public string HTMLTemplate { get; set; }
        public int MailStatus { get; set; }
        public string MailError { get; set; } 
        public Nullable<DateTime> CreatedDate { get; set; } 
        public long CreatedBy { get; set; } 
        public bool IsDelete { get; set; } 
    }

    public class MailLogListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }

        public Nullable<int> ModuleName { get; set; }
        public Nullable<int> PageName { get; set; }
        public Nullable<DateTime> SendDateFrom { get; set; }
        public Nullable<DateTime> SendDateTO { get; set; }
        public string ToUserId { get; set; }
        public string FacilityId { get; set; }
        public string ReferenceNo { get; set; }
    }
    public class MailDownloadData
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long MailLogId { get; set; }
        public String Facility { get; set; }
        public String ModuleName { get; set; }
        public String PageName { get; set; }
        public string MailSubject { get; set; }
        public string FromMailId { get; set; }
        public string ToMailId { get; set; }
        public string ReferenceNo { get; set; }
        public string ToMailStaffName { get; set; }
        public string SubmittedBy { get; set; }
        public Nullable<DateTime> SendDateTime { get; set; }
        
    }

}
