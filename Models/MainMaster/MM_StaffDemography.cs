using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_SD_StaffDemography")]
    public class MM_StaffDemography
    {
        [Key]
        public int StaffDemographyMappingId { get; set; }
        public int TabId { get; set; }
   
        public string? Title { get; set; }
        public string? Institute { get; set; }
        public int? CountryId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public long UserId { get; set; }
        public int? Lno { get; set; }
        public int? AdditionalTabId { get; set; }
        public string? AutogenFileName { get; set; }
        public string? OriginalFileName { get; set; }
        public string? FilePath { get; set; }
        public bool? IsLatestCertificate { get; set; }
        public int? HRVerificationId { get; set; }
        public string? FormStatus { get; set; }
        public string? HRAutogenFileName { get; set; }
        public string? HROriginalFileName { get; set; }
        public string? HRFilePath { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ScreenName { get; set; }
        public int? FacilityId { get; set; }

        [NotMapped]
        public string TabName { get; set; }

        [NotMapped]
        public int ModuleId { get; set; }

        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }

        [NotMapped]
        public bool? IsDelete { get; set; }

        //public MM_StaffDemography Clone()
        //{
        //    return (MM_StaffDemography)this.MemberwiseClone();
        //}


    }

    //public class MM_StaffDemographySave
    //{
    //    public MM_StaffDemography staff_Demography { get; set; }
        
    //}
}
