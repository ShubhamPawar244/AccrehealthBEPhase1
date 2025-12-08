using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentRCA_EventSequence")]
    public class IncidentRCA_EventSequence
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long RCAEventId { get; set; }
        public long RCAId { get; set; }
        public DateTime EventDate { get; set; }
        public string EventActivity { get; set; }
        public int OrderNo { get; set; }
        public bool IsDelete { get; set; }
    }
}
