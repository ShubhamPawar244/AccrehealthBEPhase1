using Org.BouncyCastle.Asn1.Cms;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentInvestigation_EventSequence")]
    public class InvestigationEventSequence
    {
        [Key]
        public long EventSequenceId { get; set; }

        public long IncidentInvestigationId { get; set; }

        public DateTime EventDate { get; set; }


        public string Activity { get; set; }

        public int SequenceNo { get; set; }

        public bool IsDelete { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]

        public TimeSpan EventTime { get; set; }

        [NotMapped]

        public string DesignationName { get; set; }

        [NotMapped]

        public long IncidentId { get; set; }
    }

    public class EventSequenceListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public string FacilityIds { get; set; }
    }
}
