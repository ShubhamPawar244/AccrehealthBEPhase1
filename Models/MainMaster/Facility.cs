using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.Common;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_Facility")]
    public class Facility
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long FacilityId { get; set; }
        public string FacilityCode { get; set; }
        public string FacilityName { get; set; }

        [ForeignKey("Company")]
        public Nullable<int> CompanyId { get; set; }
        public virtual Company Company { get; set; }
        public string LogoPath { get; set; }
        public string Email { get; set; }
        public string TelephoneNumber { get; set; }
        public string Address { get; set; }
        public string WebsiteURL { get; set; }
        public string Fax { get; set; }
        public string MobileNumber { get; set; }
        public string ContactPersonName { get; set; }
        public string ContactPersonEmail { get; set; }
        public string ContactPersonMobile { get; set; }
        public string MailType { get; set; }
        public string MailHost { get; set; }
        public Nullable<int> MailPortNumber { get; set; }
        public Nullable<bool> EnableSSL { get; set; }
        public Nullable<bool> EnableTLS { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> IsDelete { get; set; }
        public Nullable<long> CreatedBy { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
        public string ScreenName { get; set; }        
        public string TenantID { get; set; }
        public string ClientID { get; set; }
        public string ClientSecret { get; set; }
        public Nullable<int> RegionId { get; set; }

        [NotMapped]
        public int ModuleId { get; set; }

        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public string CompanyName { get; set; }
        [NotMapped]
        public string FacilityDetail { get; set; }

        [NotMapped]
        public string status { get; set; }

        public Facility Clone()
        {
            return (Facility)this.MemberwiseClone();
        }
    }
    public class FacilityListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public string Keyword { get; set; }
    }

    public class FacilityDataDownload
    {
        [Key]
        public long FacilityId { get; set; }
        public int SNo { get; set; }
        public string CompanyName { get; set; }
        public string FacilityName { get; set; }
        public string FacilityCode { get; set; }
        public string ContactPersonName { get; set; }
        public string Email { get; set; }
        public string status { get; set; }
    }
}
