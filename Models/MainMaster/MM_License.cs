using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.MainMaster;
namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_SD_License")]
    public class MM_License
    {
        [Key]
        public int LicenseId { get; set; } // Auto-increment primary key
        public string Title { get; set; } // NVARCHAR(200)
        public long? FacilityId { get; set; } // BIGINT
        public bool? IsCountryMandatory { get; set; } // BIT
        public bool? IsInstitutionMandatory { get; set; } // BIT
        public bool? IsIssuedateMandatory { get; set; } // BIT
        public bool? IsExpirydateMandatory { get; set; } // BIT
        public bool? IsAttachmentMandatory { get; set; } // BIT
        public string StaffCategoryId { get; set; } // NVARCHAR(300)
        public long? CreatedBy { get; set; } // BIGINT
        public DateTime? CreatedDate { get; set; } // DATETIME
        public long? ModifiedBy { get; set; } // BIGINT
        public DateTime? ModifiedDate { get; set; } // DATETIME
        public bool? IsDelete { get; set; } // BIT
        public string ScreenName { get; set; } // NVARCHAR(100)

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
        public MM_License Clone()
        {
            return (MM_License)this.MemberwiseClone();
        }
    }
    public class StaffDemographyLicenseListParams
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
