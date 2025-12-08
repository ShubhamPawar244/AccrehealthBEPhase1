using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentDetailQuestions")]
    public class IncidentDetailQuestions
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IncidentDetailQuestionsId { get; set; }
        public long IncidentDetailId { get; set; }
        public int MenuId { get; set; }
        public long FacilityId { get; set; }
        public string FormBuilder { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int PageModuleId { get; set; }
        [NotMapped]
        public int PageMenuId { get; set; }

        public IncidentDetailQuestions Clone()
        {
            return (IncidentDetailQuestions)this.MemberwiseClone();
        }
    }

    public class IncidentDetailQuestionsParams
    {
        //Given below params are default which must come with values
        public int HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int PageModuleId { get; set; }
        public int PageMenuId { get; set; }
        public long FacilityId { get; set; }
        public int MenuId { get; set; }
        public long IncidentDetailId { get; set; }
    }

    public class IncidentDetailFormBuilder
    {
        public int PageMenuId { get; set; }
        public List<IncidentDetailMetaData> FormData { get; set; }
        public int PageModuleId { get; set; }
        public long LoginUserId { get; set; }
        public long HeaderFacilityId { get; set; }
        public long FacilityId { get; set; }
        public int MenuId { get; set; }
        public long IncidentDetailId { get; set; }
    }

    public class IncidentDetailMetaData
    {
        public string id { get; set; }
        public string element { get; set; }
        public string text { get; set; }

        [JsonProperty("static")]
        public bool? Static { get; set; }
        public bool required { get; set; }
        public bool? readOnly { get; set; }
        public bool? defaultToday { get; set; }
        public bool? bold { get; set; }
        public bool? italic { get; set; }
        public string content { get; set; }
        public bool? canHaveAnswer { get; set; }
        public bool? canHavePageBreakBefore { get; set; }
        public bool? canHaveAlternateForm { get; set; }
        public bool? canHaveDisplayHorizontal { get; set; }
        public bool? canHaveOptionCorrect { get; set; }
        public bool? canHaveOptionValue { get; set; }
        public bool? canPopulateFromApi { get; set; }
        public string dateFormat { get; set; }
        public string timeFormat { get; set; }
        public bool? showTimeSelect { get; set; }
        public bool? showTimeSelectOnly { get; set; }
        public bool? showTimeInput { get; set; }
        public string field_name { get; set; }
        public string label { get; set; }
        public List<IncidentDetailOptions> options { get; set; }
    }

    public class IncidentDetailOptions
    {
        public string value { get; set; }
        public string text { get; set; }
        public string key { get; set; }
    }
}
