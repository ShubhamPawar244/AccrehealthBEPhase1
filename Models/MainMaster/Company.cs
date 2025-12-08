using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_Company")]
    public class Company
    {
        [Key]
        public int CompanyId { get; set; }
        public string CompanyCode { get; set; }
        public string CompanyName { get; set; }
        public DateTime? LicenseActivatedDate { get; set; }
        public DateTime? RenewalDate { get; set; }
        public string LicenseKey { get; set; }
        public bool? isFooterLogoHide { get; set; }
        public bool? isFooterLinkHide { get; set; }
        public bool? IsDelete { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ScreenName { get; set; }
        public bool? IsActive { get; set; }

        [NotMapped]
        public string Status { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }

        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }


        public Company Clone()
        {
            return (Company)this.MemberwiseClone();
        }

    }
    public class CompanyListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        

        public int MenuId { get; set; }
        public bool? IsActive { get; set; }
        public string Keyword { get; set; }

        // public bool IsActive { get; set; }   

    }
    public class UserCompany
    {
        internal bool IsAlert;

        public DateTime? IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? DaysToExpire { get; set; }
        public bool? IsActive { get; set; }
    }
}
