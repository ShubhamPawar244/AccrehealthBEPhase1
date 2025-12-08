using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_CommonSetupSubMaster")]
    public class CommonSetupSubMaster
    {
        [Key]
        public int CommonSetupId { get; set; }
        public bool IsLatestValueUpdate { get; set; }
        public bool IsAnyInvestigationComplete { get; set; }
        public int IncidentPendingReminder { get; set; }
        public bool IsJAWDALevel { get; set; }
        public int ReoccurrenceDays { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        [NotMapped]
        public string CreatedByName { get; set; }
        [NotMapped]
        public string ModifiedByName { get; set; }
        [NotMapped]
        public long HeaderFacilityId { get; set; }
        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }
        public CommonSetupSubMaster Clone()
        {
            return (CommonSetupSubMaster)this.MemberwiseClone();
        }
    }
    public class CommonSetupParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
    }
}
