using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Common
{
    [Table("tbl_AuditLog")]
    public class AuditLog
    {
        public long Id { get; set; } 
        public Nullable<int> ModuleId { get; set; }
        public Nullable<int> MenuId { get; set; }
        public Nullable<long> EntityId { get; set; }
        public string FieldName { get; set; }      
        public string OldValue { get; set; } 
        public string NewValue { get; set; } 
        public Nullable<long> ChangedBy { get; set; }
        public Nullable<DateTime> ChangedAt { get; set; }
        public Nullable<long> EventId { get; set; }
        public Nullable<long> FacilityId { get; set; }
        public string ReferenceNo { get; set; }

    }
    public class AuditLogListParams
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
        public Nullable<DateTime> FromDate { get; set; }
        public Nullable<DateTime> ToDate { get; set; }
        public string UserId { get; set; }
        public string FacilityIds { get; set; }
        public string ReferenceNo { get; set; }
    }
}
