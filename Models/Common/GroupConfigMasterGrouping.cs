using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Common
{
    [Table("tbl_GroupConfig_MasterGrouping")]
    public class GroupConfigMasterGrouping
    {
        [Key] 
        public int GroupMasterId { get; set; }
        public int GroupId { get; set; }
        public int ModuleId { get; set; }
        public bool IsDelete { get; set; }
        public bool DisableGroupwiseMaster { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }

        public GroupConfigMasterGrouping Clone()
        {
            return (GroupConfigMasterGrouping)this.MemberwiseClone();
        }
    }
}
