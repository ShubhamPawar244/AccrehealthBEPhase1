using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;
using WebAPI.Models.MainMaster;

namespace WebAPI.Models.Incident
{

    [Table("tbl_IM_AffectedCategory")]
    public class IM_AffectedCategory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AffectedCategoryId { get; set; }
        public string AffectedCategoryCode { get; set; }
        public string AffectedCategory { get; set; }
        public long FacilityId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]
        public string FacilityIds { get; set; } // for capture multiple facility id in create
        [NotMapped]
        public string Facility { get; set; } // for get facility name in get all API
        [NotMapped]
        public string AddedEditedBy { get; set; }
        [NotMapped]
        public DateTime AddedEditedDate { get; set; }
        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }

        public IM_AffectedCategory Clone()
        {
            return (IM_AffectedCategory)this.MemberwiseClone();
        }

    }

    public class AffectedCategoryParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        }

}
