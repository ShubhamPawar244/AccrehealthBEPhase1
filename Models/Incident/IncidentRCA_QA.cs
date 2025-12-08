using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentRCA_QA")]
    public class IncidentRCA_QA
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long RCAQAId { get; set; }
        public long RCAId { get; set; }
        public int RCAQuestionstId { get; set; }
        public string RootCause { get; set; }
        public string RootCauseFinding { get; set; }
        public bool IsNotApplicable { get; set; }
        public bool IsDelete { get; set; }
    }

    public class RCAQuestionAnswers
    { 
        public int RCAQuestionsId { get; set; }
        public string Questions { get; set; }
        public string QuestionsContent { get; set; }
        public string RootCause { get; set; }
        public string RootCauseFinding { get; set; }
        public bool? IsNotApplicable { get; set; }
    }
}
