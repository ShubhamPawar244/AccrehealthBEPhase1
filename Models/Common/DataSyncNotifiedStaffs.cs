using DocumentFormat.OpenXml.Presentation;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.MainMaster;

namespace WebAPI.Models.Common
{
    [Table("tbl_MM_SD_DataSyncNotifiedStaffs")]
    public class DataSyncNotifiedStaffs
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DataSyncNotifyId { get; set; }
        public int ADConfigurationId { get; set; }
        public long UserId { get; set; }

        [NotMapped]
        public string UserName { get; set; }

        [NotMapped]
        public string Department {  get; set; }

        [NotMapped]
        public string Designation {  get; set; }

        [NotMapped]
        public string FacilityName { get; set; }

        [NotMapped]
        public string CompanyName { get; set; }

        [NotMapped]
        public long FacilityId { get; set; }

        public DataSyncNotifiedStaffs Clone()
        {
            return (DataSyncNotifiedStaffs)this.MemberwiseClone();
        }
    }
}
