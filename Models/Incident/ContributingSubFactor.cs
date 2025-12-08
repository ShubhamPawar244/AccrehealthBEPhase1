using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace WebAPI.Models.Incident
{

    [Table("tbl_IM_ContributingSubFactor")]
    public class IM_ContributingSubFactor
    {
        [Key]
        public int SubFactorId { get; set; }
        public string ContributingSubFactor { get; set; }
        public long FacilityId { get; set; }
        public int MainFactorId { get; set; }
        public int OrderSequence { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsDelete { get; set; }
        public string ContributingSubFactorCode { get; set; }

        [NotMapped]
        public string MainFactorCode { get; set; }
        [NotMapped]
        public string MainFactor { get; set; }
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
        public IM_ContributingSubFactor Clone()
        {
            return (IM_ContributingSubFactor)this.MemberwiseClone();
        }
    }
    public class SubFactorParams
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
}
