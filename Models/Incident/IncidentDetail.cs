using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentDetail")]
    public class IM_IncidentDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public string IncidentDetailCode { get; set; }
        public long SubCategoryId { get; set; }
        public long FacilityId { get; set; }
        public string NotifyStaffs { get; set; }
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
        public long MainCategoryId { get; set; }
        [NotMapped]
        public string MainCategory { get; set; }
        [NotMapped]
        public string MainCategoryCode { get; set; }
        [NotMapped]
        public string SubCategory { get; set; }
        [NotMapped]
        public string SubCategoryCode { get; set; }

        public IM_IncidentDetail Clone()
        {
            return (IM_IncidentDetail)this.MemberwiseClone();
        }
    }

    public class IncidentDetailParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public string FacilityIds { get; set; }
    }
}
