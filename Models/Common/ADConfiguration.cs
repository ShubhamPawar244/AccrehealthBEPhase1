using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.MainMaster;

namespace WebAPI.Models.Common
{
    [Table("tbl_ADConfiguration")]
    public class ADConfiguration
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ADConfigurationId { get; set; }
        public bool ADRequired { get; set; }
        public string ADIdentityProvider { get; set; }        
        public string PostLogoutURL { get; set; }
        public string WindowsUserName { get; set; }
        public string WindowsUserPassword { get; set; }
        public bool DataSyncRequired { get; set; }
        public string MailId { get; set; }
        public string MailPassword { get; set; }
        public bool IsADSyncErrorMailSend { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }

        [NotMapped]
        public List<DataSyncNotifiedStaffs> DataSyncNotifiedStaffs { get;set; }

        [NotMapped]
        public int ModuleId { get; set; }

        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }

        [NotMapped]
        public List<ClientAttributes> ClientAttributes { get; set; }

        [NotMapped]
        public List<AzureADConfiguration> AzureADConfiguration { get; set; }

        [NotMapped]
        public List<Company> CompanyList { get; set; }

        [NotMapped]
        public List<Facility> FacilityList { get; set; }

        [NotMapped]
        public long HeaderFacilityId { get; set; }

        public ADConfiguration Clone()
        {
            return (ADConfiguration)this.MemberwiseClone();
        }
    }

    public class ADConfigurationParams
    {
        //Given below params are default which must come with values
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long HeaderFacilityId {  get; set; }
    }
}
