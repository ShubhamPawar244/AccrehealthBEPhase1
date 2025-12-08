using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.MainMaster;

namespace WebAPI.Models.Common
{
    [Table("tbl_ModuleList")]
    public class ModuleList
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string DisplayName { get; set; }
        public Nullable<bool> IsDeployed { get; set; }
        public Nullable<long> CreatedBy { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
        public Nullable<bool> IsDelete { get; set; }

        [NotMapped]
        public int PageModuleId { get; set; }

        [NotMapped]
        public int PageMenuId { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }

        [NotMapped]
        public long HeaderFacilityId { get; set; }

        public ModuleList Clone()
        {
            return (ModuleList)this.MemberwiseClone();
        }
    }

    public class ModuleListParams
    {
        //Given below params are default which must come with values
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public int PageModuleId { get; set; }
        public int PageMenuId { get; set; }
        public long HeaderFacilityId { get; set; }
    }
}
