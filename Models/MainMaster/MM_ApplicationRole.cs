using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_ApplicationRole")]
    public class MM_ApplicationRole
    {
        [Key]
        public int RoleId { get; set; }
        public string ApplicationRole { get; set; }
        public Nullable<bool> IsRoleHide { get; set; }
        public Nullable<bool> IsDefaultRole { get; set; }
      
        public Nullable<long> CreatedBy { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
        public Nullable<bool> IsDelete { get; set; }
        public string ScreenName { get; set; }
        
        [NotMapped]
        public int LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }
        [NotMapped]
        public string Createdby { get; set; }
        [NotMapped]
        public string Modifiedby { get; set; }
        [NotMapped]
        public List<MM_ApplicationRoleMenuMapping> ApplicationRoleMenuMapping { get; set; }

        public MM_ApplicationRole Clone()
        {
            return (MM_ApplicationRole)this.MemberwiseClone();
        }

    }

    public class RoleListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public int HeaderFacilityId { get; set; }

        //Given below staff list specific params, it is optional
        public int RoleId { get; set; }
        
    }
    public class RoleListSearchParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public int HeaderFacilityId { get; set; }
        public string Keyword { get; set; }

    }

    public class RoleDataDownload
    {
        [Key]
        public int RoleId { get; set; }
        public int SNo { get; set; }
        public string ApplicationRole { get; set; }
    }

    
}
