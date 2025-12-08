using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_ClinicalNonClinicalDefinition")]
    public class IM_ClinicalNonClinicalDefinition
    {
        [Key]
        public int DefinitionId { get; set; }
        public string ClinicalDefinition { get; set; }
        public string NonClinicalDefinition { get; set; }
        public long FacilityId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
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
        public IM_ClinicalNonClinicalDefinition Clone()
        {
            return (IM_ClinicalNonClinicalDefinition)this.MemberwiseClone();
        }
    }
    public class CNCParams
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
