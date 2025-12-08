using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System.Collections.Generic;

namespace WebAPI.Models.Incident
{

        [Table("tbl_IM_CustomReportBuilderDetail")]
        public class CustomReportBuilderDetail
        {
            [Key]
            public long BuilderDetailId { get; set; }
            public long BuilderId { get; set; }
            public long FacilityId { get; set; }
            public int MenuId { get; set; }
            public long FieldLabelId { get; set; }
            public string FieldEnglishLabel { get; set; }
            public bool IsDelete { get; set; }
            public CustomReportBuilderDetail Clone()
            {
                return (CustomReportBuilderDetail)this.MemberwiseClone();
            }
        }
    public class CustomReportBuilderDetailSubmit
    {
        public long LoginUserId { get; set; }
        public long BuilderId { get; set; }
        public long FacilityId { get; set; }
        public int ModuleId { get; set; }
        public int PageMenuId { get; set; }
        public List<CustomReportBuilderDetail> customReportBuilderDetail { get; set; }
    }

}
