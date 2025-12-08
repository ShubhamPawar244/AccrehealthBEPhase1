using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
using WebAPI.Models.Common;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentType")]
    public class IncidentType
    {
        [Key]
        public int IncidentTypeId { get; set; }
        public string IncidentTypeName { get; set; }
        public long FacilityId { get; set; }
        public string TypeDefinition { get; set; }
        public string NotifyStaffId { get; set; }
        public int OrderSequence { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsDelete { get; set; }
        public Nullable<bool> IsSentinel { get; set; }


        [NotMapped]
        public List<NotifyStaff> NotifyStaff { get; set; }
        [NotMapped]
        public string NotifyStaffs { get; set; }
        [NotMapped]
        public string FacilityIds { get; set; } // for capture multiple facility id in create
        [NotMapped]
        public string Facility { get; set; } // for get facility name in get all API
        [NotMapped]
        public string CreatedByName { get; set; }
        [NotMapped]
        public string ModifiedByName { get; set; }
        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }
        public IncidentType Clone()
        {
            return (IncidentType)this.MemberwiseClone();
        }
    }

    public class IncidentTypeParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public string FacilityIds { get; set; }
    }

    public class NotifyStaff
    {
        public Nullable<int> SNo { get; set; }
        public Nullable<long> UserId { get; set; }
        public string UserName { get; set; }
        public string StaffFacility { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public Nullable<int> DesignationId { get; set; }
        public string DesignationName { get; set; }
        
        

    }

}
