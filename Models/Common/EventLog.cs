using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Common
{
    [Table("tbl_EventLog")]
    public class EventLog
    {
        public long Id { get; set; }
        public string EventName { get; set; }
        public Nullable<int> ModuleId { get; set; }
        public Nullable<int> MenuId { get; set; }
        public string EventDetails { get; set; }
        public Nullable<DateTime>  EventTimestamp { get; set; }
        public Nullable<long> PerformedBy { get; set; }
        public Nullable<long> FacilityId { get; set; }
        public string ReferenceNo { get; set; }
    }

    public class EventLogListParams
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
        public Nullable<DateTime> From { get; set; }
        public Nullable<DateTime> TO { get; set; }
        public Nullable<long> StaffName { get; set; }
        public string FacilityId { get; set; }
        public string ReferenceNo { get; set; }
    }

    public class UserSessionLogListParams
    {
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public Nullable<DateTime> From { get; set; }
        public Nullable<DateTime> TO { get; set; }
        public string FacilityId { get; set; }
        public string EmployeeId { get; set; }
    }
    public class AuditlogDownloadData
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public String Facility { get; set; }
        public Nullable<DateTime> DateTime { get; set; }
        public String StaffName { get; set; }
        public String ModuleName { get; set; }
        public String PageName { get; set; }
        public string ReferenceNo { get; set; }
        public string Activity { get; set; }

    }
}
