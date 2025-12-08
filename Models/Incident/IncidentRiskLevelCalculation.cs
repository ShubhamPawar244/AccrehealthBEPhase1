using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System.Collections.Generic;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentRiskLevelCalculation")]
    public class IM_IncidentRiskLevelCalculation
    {
        [Key]
        public long RiskCalculationId { get; set; }
        public int ConsequenceLevelId { get; set; }
        public int LikelihoodId { get; set; }
        public int IncidentRiskLevelId { get; set; }
        public long FacilityId { get; set; }
        //public int OrderSequence { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]
        public string CategoryAffected { get; set; }
        [NotMapped]
        public string ConsequenceLevel { get; set; }
        [NotMapped]
        public int ConsequenceLevelScore { get; set; }
        [NotMapped]
        public string Consequence { get; set; }
        [NotMapped]
        public string Likelihood { get; set; }
        [NotMapped]
        public int LikelihoodScore { get; set; }
        [NotMapped]
        public string IncidentRiskLevel { get; set; }
        [NotMapped]
        public string IRLBackgroundColorCode { get; set; }


        //[NotMapped]
        //public string FacilityIds { get; set; } // for capture multiple facility id in create
        //[NotMapped]
        //public string Facility { get; set; } // for get facility name in get all API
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

        public IM_IncidentRiskLevelCalculation Clone()
        {
            return (IM_IncidentRiskLevelCalculation)this.MemberwiseClone();
        }
    }
    public class IncidentRiskLevelCalculationParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public List<IM_IncidentRiskLevelCalculation> IncidentRiskLevelCalculations { get; set; }
    }

    public class IncidentRiskLevelCalculations
    {
        public long RiskCalculationId { get; set; }
        public int ConsequenceLevelId { get; set; }
        public int LikelihoodId { get; set; }
        public int IncidentRiskLevelId { get; set; }
        public long FacilityId { get; set; }        
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsDelete { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        
        public string CategoryAffected { get; set; }
        
        public string ConsequenceLevel { get; set; }
        
        public int ConsequenceLevelScore { get; set; }
        
        public string Consequence { get; set; }
        
        public string Likelihood { get; set; }
        
        public int LikelihoodScore { get; set; }
        
        public string IncidentRiskLevel { get; set; }
        
        public string IRLBackgroundColorCode { get; set; }
    }
}
