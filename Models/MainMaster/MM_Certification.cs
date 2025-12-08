using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.MainMaster;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_SD_Certificate")]
    public class MM_Certification
    {
        [Key]
        public int CertificateId { get; set; } // Auto-increment primary key
        public string? CertificationTitle { get; set; } // Nullable nvarchar(200)
        public long? FacilityId { get; set; } // Nullable bigint
        public bool? IsCountryMandatory { get; set; } // Nullable bit
        public bool? IsInstitutionMandatory { get; set; } // Nullable bit
        public bool? IsIssuedateMandatory { get; set; } // Nullable bit
        public bool? IsExpirydateMandatory { get; set; } // Nullable bit
        public bool? IsAttachmentMandatory { get; set; } // Nullable bit
        public string? StaffCategoryId { get; set; } // Nullable nvarchar(300)
        public long? CreatedBy { get; set; } // Nullable bigint
        public DateTime? CreatedDate { get; set; } // Nullable datetime
        public long? ModifiedBy { get; set; } // Nullable bigint
        public DateTime? ModifiedDate { get; set; } // Nullable datetime
        public bool? IsDelete { get; set; } // Nullable bit
        public string? ScreenName { get; set; } // Nullable nvarchar(100)

        [NotMapped]
        public string FacilityName { get; set; }

        [NotMapped]
        public string TabName { get; set; }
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

        public MM_Certification Clone()
        {
            return (MM_Certification)this.MemberwiseClone();
        }
    }
    public class StaffDemographyCertificationListParams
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
