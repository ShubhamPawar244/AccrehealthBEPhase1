using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_Incident_FormBuilderData")]
    public class Incident_FormBuilderData
    {
        [Key]
        public int FormBuilderId { get; set; }
        public long IncidentId { get; set; } // BIGINT in SQL
        public string MainCategoryFormData { get; set; }
        public string MainCategoryFormValue { get; set; }
        public string SubCategoryFormData { get; set; }
        public string SubCategoryFormValue { get; set; }
        public string IncidentDetailFormData { get; set; }
        public string IncidentDetailFormValue { get; set; }     
        public bool IsDelete {  get; set; }
    }

    public class ReportIncidentFormData
    {
        public List<MainCategoryMetaData> mainCategoryMetaData { get; set; }
        public List<ReportIncidentMetaData> mainCategoryFormValue { get; set; }
        public List<SubCategoryMetaData> subCategoryMetaData { get; set; }
        public List<ReportIncidentMetaData> subCategoryFormValue { get; set; }
        public List<IncidentDetailMetaData> incidentDetailMetaData { get; set; }
        public List<ReportIncidentMetaData> incidentDetailFormValue { get; set; }
    }

    public class ReportIncidentMetaData
    {
        public string id { get; set; }
        public string name { get; set; }
        public string custom_name { get; set; }
        public object value { get; set; }
    }
}
