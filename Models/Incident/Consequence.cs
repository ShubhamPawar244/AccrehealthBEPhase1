using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_Consequence")]
    public class IM_Consequence
    {
        [Key]
        public int ConsequenceId { get; set; }
        public string Consequence { get; set; }
        public long FacilityId { get; set; }
        public int CategoryAffectedId { get; set; }
        public int ConsequenceLevelId { get; set; }
        public int OrderSequence { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsDelete { get; set; }

        //[NotMapped]
        //public string FacilityIds { get; set; } // for capture multiple facility id in create
        [NotMapped]
        public string CategoryAffected { get; set; } 
        [NotMapped]
        public string ConsequenceLevel { get; set; } 
        //[NotMapped]
        //public string Facility { get; set; } // for get facility name in get all API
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

        public IM_Consequence Clone()
        {
            return (IM_Consequence)this.MemberwiseClone();
        }
    }
    public class ConsequenceParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        //public string FacilityId { get; set; }
    }

}
