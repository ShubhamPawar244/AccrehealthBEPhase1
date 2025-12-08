using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentMedicationHarmLevel")]
    public class IM_IncidentMedicationHarmLevel
    {
        [Key]
        public int IncidentMedicationHarmId { get; set; }
        public string IncidentMedicationHarmLevel { get; set; }
        public long FacilityId { get; set; }
        public string MedicationHarmDefinition { get; set; }
        public int OrderSequence { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]
        public string FacilityIds { get; set; } // for capture multiple facility id in create
        [NotMapped]
        public string Facility { get; set; } // for get facility name in get all API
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
        public IM_IncidentMedicationHarmLevel Clone()
        {
            return (IM_IncidentMedicationHarmLevel)this.MemberwiseClone();
        }
    }

    public class MedicationHarmLevelParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public string FacilityIds { get; set; }
    }
}
