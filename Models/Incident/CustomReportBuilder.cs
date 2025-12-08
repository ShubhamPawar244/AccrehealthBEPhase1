using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;
using System.Numerics;

namespace WebAPI.Models.Incident
{
        [Table("tbl_IM_CustomReportBuilder")]
        public class CustomReportBuilder
        {
            [Key]
            public long BuilderId { get; set; }
            public long FacilityId { get; set; }
            public string ReportName { get; set; }
            public long ReportUserId { get; set; }
            public string DynamicQuery { get; set; }
            public string FileDownloadPath { get; set; }
            public bool DownloadStatus { get; set; }
            public DateTime? LastGeneratedDate { get; set; }
            public long CreatedBy { get; set; }
            public DateTime CreatedDate { get; set; }
            public long? ModifiedBy { get; set; }
            public DateTime? ModifiedDate { get; set; }
            public bool IsDelete { get; set; }

            // Not Mapped Properties (Extra fields for API)
            [NotMapped]
            public string FacilityName { get; set; }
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

            public CustomReportBuilder Clone()
            {
                return (CustomReportBuilder)this.MemberwiseClone();
            }
        }

        public class CustomReportBuilderParams
        {
            //Given below params are default which must come with values
            //public int PageIndex { get; set; }
            //public int PageSize { get; set; }
            public long BuilderId { get; set; }
            public int HeaderFacility { get; set; }
            public long LoginUserId { get; set; }
            public int ModuleId { get; set; }
            public int MenuId { get; set; }
            
        }
    public class CustomReportGenerateParams
    {
        //Given below params are default which must come with values
        //public int PageIndex { get; set; }
        //public int PageSize { get; set; }
        public long BuilderId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int HeaderFacility { get; set; }
        public int SearchedFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }

    }

}
