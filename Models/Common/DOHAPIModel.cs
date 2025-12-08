using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AHTSource.Models.Common
{
    public class DOHAPIModel
    {
        public class IncidentAPI
        {
            public DateTime IncidentDate { get; set; }
            public DateTime ReportedDate { get; set; }
            public string IncidentClosedDate { get; set; }
            public string FacilityName { get; set; }
            public string FacilityLicenseId { get; set; }
            public string IncidentID { get; set; }
            public string IncidentRecordStatus { get; set; }
            public string AffectedCategory { get; set; }
            public string MainCategory { get; set; }
            public string SubCategory { get; set; }
            public string IncidentDetail { get; set; }
            public string HarmLevel { get; set; }
            public string HarmLevel2 { get; set; }
            public string IsSentinel { get; set; }
            public string GoodCatches { get; set; }
            public string PatientAge { get; set; }
            public string PatientGender { get; set; }
            public string ContributingFactors { get; set; }
            public string ContributingSubFactors { get; set; }
            public string BrandName { get; set; }
            public string GenricName { get; set; }
            public string MedicationRoute { get; set; }
            public string MedicationDose { get; set; }
            public string MedicationForm { get; set; }
            public string Reactions { get; set; }
            public string MedicationInvolvedGeneric { get; set; }
            public string MedicationInvolvedBrand { get; set; }
        }
    }
}