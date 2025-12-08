using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Common
{
    [Table("tbl_FormBuilderData")]
    public class FormBuilderData
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FormBuilderId { get; set; }
        public int MenuId { get; set; }
        public int? Tabs { get; set; }
        public string FormData { get; set; }
        public long CreatedBy { get; set; } 
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; } // Nullable bigint
        public DateTime? ModifiedDate { get; set; } // Nullable datetime
        public bool IsDelete { get; set; } 
    }

    public class FormBuilder
    {
        public int MenuId { get; set; }
        public int? Tabs { get; set; }
        public List<MetaData> FormData { get; set; }

        [NotMapped]
        public int ModuleId { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }

        [NotMapped]
        public long HeaderFacilityId { get; set; }
    }

    public class MetaData
    {
        public string id { get; set; }
        public string element { get; set; }
        public string text { get; set; }

        [JsonProperty("static")]
        public bool? Static  { get; set; }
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
        public List<Options> options { get; set; }
    }

    public class Options
    {
        public string value { get; set; }
        public string text { get; set; }
        public string key { get; set; }
    }
}
