using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;
using Newtonsoft.Json;
using System.Collections.Generic;
namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentRCAQuestions")]
    public class IncidentRCAQuestions
    {
        [Key]
        public int RCAQuestionstId { get; set; }
        public Nullable<long> FacilityId { get; set; }
        public string Questions { get; set; }
        public string QuestionsContent { get; set; }
        public int OrderSequence { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
        public bool IsDelete { get; set; }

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

        public IncidentRCAQuestions Clone()
        {
            return (IncidentRCAQuestions)this.MemberwiseClone();
        }
    }
    public class IncidentRCAQuestionsParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
    }
}
