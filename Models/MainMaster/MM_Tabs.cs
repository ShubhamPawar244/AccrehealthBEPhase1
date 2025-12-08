using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.MainMaster;
namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_SD_Tab")]
    public class MM_Tabs
    {
        [Key]
        public int TabId { get; set; }
        public string TabName { get; set; }
        public long? FacilityId { get; set; }
        public int? SequenceOrder { get; set; }
        public bool? IsDefault { get; set; }
        public bool? IsInstitutionMandatory { get; set; }
        public bool? IsCountryMandatory { get; set; }
        public bool? IsIssuedateMandatory { get; set; }
        public bool? IsExpirydateMandatory { get; set; }
        public bool? IsAttachmentMandatory { get; set; }
        public string StaffCategoryId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool? IsDelete { get; set; }
        public string ScreenName { get; set; }
        public string Color { get; set; }

        [NotMapped]
        public string FacilityName { get; set; }
        [NotMapped]
        public string StaffCategory { get; set; }
        [NotMapped]
        public string CreatedByName { get; set; }

        [NotMapped]
        public string ModifiedByName { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }

        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }

        [NotMapped]
        public DateTime? Added_EditedDate { get; set; }

        public MM_Tabs Clone()
        {
            return (MM_Tabs)this.MemberwiseClone();
        }
    }
    public class StaffDemographyListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public string FacilityIds { get; set; }
    }
}
