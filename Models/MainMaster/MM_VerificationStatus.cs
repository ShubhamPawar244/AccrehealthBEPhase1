using DocumentFormat.OpenXml.Drawing.Charts;
using iTextSharp.text.pdf.security;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.MainMaster;
namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_SD_VerificationStatus")]

    public class MM_VerificationStatus
    {
        [Key]
        public int VerificationId { get; set; }
        public string     VerificationStatus { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool? IsDelete { get; set; }
        public string? ScreenName { get; set; }

        [NotMapped]
        public string FacilityName { get; set; }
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

        public MM_VerificationStatus Clone()
        {
            return (MM_VerificationStatus)this.MemberwiseClone();
        }
    }
    public class StaffDemographyVerificationStatusListParams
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
