using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_SubCategory")]
    public class IM_IncidentSubCategory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long SubCategoryId { get; set; }
        public long MainCategoryId { get; set; }
        public string SubCategory { get; set; }
        public string SubCategoryCode { get; set; }
        public long FacilityId { get; set; }
        public string NotifyStaffs { get; set; }
        public bool IsDelete { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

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

        [NotMapped]
        public string AffectedCategory { get; set; }
        [NotMapped]
        public string AffectedCategoryCode { get; set; }
        [NotMapped]
        public int? AffectedCategoryId { get; set; }
        [NotMapped]
        public string MainCategory { get; set; }
        [NotMapped]
        public string MainCategoryCode { get; set; }

        public IM_IncidentSubCategory Clone()
        {
            return (IM_IncidentSubCategory)this.MemberwiseClone();
        }
    }

    public class SubCategoryParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public string FacilityIds { get;set; }
    }
}
