using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.Common;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentClosure_FormBuilderData")]
    public class IncidentClosure_FormBuilderData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FormbuilderId { get; set; }
        public long IncidentClosureId { get; set; }
        public string MainCategoryFormData { get; set; }
        public string MainCategoryFormValue { get; set; }
        public string SubCategoryFormData { get; set; }
        public string SubCategoryFormValue { get; set; }
        public string IncidentDetailFormData { get; set; }
        public string IncidentDetailFormValue { get; set; }
        public bool IsDelete { get; set; }

        public IncidentClosure_FormBuilderData Clone()
        {
            return (IncidentClosure_FormBuilderData)this.MemberwiseClone();
        }
    }

    public class AllQuestionMetaData
    {
        public List<MetaData> mainCategoryFormData {  get; set; }
        public List<IncidentClosureMetaData> mainCategoryFormValueData { get; set; }
        public List<MetaData> subCategoryFormData {  get; set; }
        public List<IncidentClosureMetaData> subCategoryFormValueData { get; set; }
        public List<MetaData> incidentDetailFormData {  get; set; }
        public List<IncidentClosureMetaData> incidentDetailFormValueData { get; set; }
    }
}
