using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System.Collections.Generic;
using WebAPI.Models.Common;
using NHapi.Model.V26.Segment;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_ReportIncident")]
    public class ReportIncident
    {
        [Key]
        public long IncidentId { get; set; }
        public string IncidentNo { get; set; }
        public long? FacilityId { get; set; }
        public bool IsBriefIncident { get; set; }
        public long? ReportedUserId { get; set; }
        public string Anonymous { get; set; }
        public int? IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public string ClinicalType { get; set; }
        public DateTime IncidentDateTime { get; set; }
        public DateTime ReportingDateTime { get; set; }
        public int? AffectedCategoryId { get; set; }
        public string AffectedCategory { get; set; }
        public int? MainCategoryId { get; set; }
        public string MainCategory { get; set; }
        public int? SubCategoryId { get; set; }
        public string SubCategory { get; set; }
        public int? IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public string OthersName { get; set; }
        public string BriefDescriptionOfIncident { get; set; }
        public string LocationDetails { get; set; }
        public string DepartmentName { get; set; }
        public int DepartmentId { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string Remarks { get; set; }
        public string IncidentDescription { get; set; }
        public bool IsActionTakenTable { get; set; }
        public string ActionTaken { get; set; }
        //public string IncidentRoomNo { get; set; }
        public string ReportingToNotify { get; set; }
        public string AdditionalStaffNotify { get; set; }
        public bool StaffInvolved { get; set; }
        public bool PatientInvolved { get; set; }
        public bool CompanionInvolved { get; set; }
        public bool VisitorInvolved { get; set; }
        public bool OutSourcedStaffInvolved { get; set; }
        public bool OthersInvolved { get; set; }
        public bool IsWitnessedBy { get; set; }
        public int IncidentStatusId { get; set; }
        public string ReportingStaffName { get; set; }
        public int? ReportingStaffFacilityId { get; set; }
        public int? ReportingStaffDepartmentId { get; set; }
        public int? ReportingStaffDesignationId { get; set; }
        public string MailId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsDelete { get; set; }
        public string GoodCatches { get; set; }
        public int? DOHHarmLevelId { get; set; }
        public string DOHHarmLevel { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }
        [NotMapped]
        public string CreatedByName { get; set; }
        [NotMapped]
        public string ModifiedByName { get; set; }
        [NotMapped]
        public string FacilityName { get; set; }
        [NotMapped]
        public DateTime IncidentDate { get; set; }

        [NotMapped]
        public string IncidentDay { get; set; }

        [NotMapped]
        public string IncidentTime { get; set; }

        [NotMapped]
        public DateTime ReportDate { get; set; }

        [NotMapped]
        public string ReportDay { get; set; }

        [NotMapped]
        public string ReportTime { get; set; }

        [NotMapped]
        public string ReportingEmployeeId { get; set; }

        [NotMapped]
        public string ReportingEmployeeName { get; set; }

        [NotMapped]
        public string ReportingEmployeeDepartmentName { get; set; }

        [NotMapped]
        public string ReportingEmployeeStaffCategory { get; set; }

        [NotMapped]
        public string IncidentTypeName { get; set; }

        [NotMapped]
        public string DesignationName { get; set; }

        //-------- DOH related table fields---------//
        public bool? IsSentinel { get; set; }
        public string MedicationBrandNameInvolvedIfApplicable { get; set; }
        public string MedicationGenricNameInvolvedIfApplicable { get; set; }
        public string MedicationRoute { get; set; }
        public string MedicationDose { get; set; }
        public string MedicationForm { get; set; }
        public string ReactionCode { get; set; }
        public string ReactionName { get; set; }
        public string MedicationInvolvedGeneric { get; set; }
        public string MedicationInvolvedBrand { get; set; }
        public string ConsentSinged { get; set; }

        //-------- DOH related table fields---------//

        public ReportIncident Clone()
        {
            return (ReportIncident)this.MemberwiseClone();
        }
    }
    public class BriefIncidentSave
    {
       public ReportIncident reportIncident { get; set; }
       public List<IncidentActionTaken> incidentActionTaken { get; set;}
    }

    public class IncidentMailSupportingFields
    {
        public string ReportingDepartmentName { get; set; }
        public string ReportingDesignationName { get; set; }
        public string WebsiteURL { get; set; }
        public string PersonInvolved { get; set; }
        public string remarks { get; set; }
        public DateTime? SupportingDate { get; set; }
    }

    public class ReportIncidentSave
    {
        public ReportIncident reportIncident { get; set; }
        public List<IncidentStaffInvolved> incidentStaffInvolved { get; set; }
        public List<IncidentPatientInvolved> incidentPatientInvolved { get; set; }
        public List<IncidentVisitorInvolved> incidentVisitorInvolved { get; set; }
        public List<IncidentRelativeInvolved> incidentRelativeInvolved { get; set; }
        public List<IncidentOutStaffInvolved> incidentOutStaffInvolved { get; set; }
        public List<IncidentOthersInvolved> incidentOthersInvolved { get; set; }
        public List<IncidentActionTaken> incidentActionTaken { get; set; }
        public List<IncidentWitnessedBy> incidentWitnessedBy { get; set; }
        public List<IncidentAdditionalNotifyStaff> incidentAdditionalNotifyStaff { get; set; }
        public List<ReportIncidentAttachment> reportIncidentAttachment { get; set; }
        public List<PopupData> incidentTypeDefinition { get; set; }
        public List<PopupData> harmLevelDefinition { get; set; }
        public List<PopupData> clinicalDefinition { get; set; }
        public List<SentinelDefinition> sentinelDefinition { get; set; }
        public ReportIncidentFormData incidentFormBuilderData { get; set; }
    }

    public class IncidentList
    {
        [Key]
        public long IncidentId { get; set; }
        public string FacilityName { get; set; }
        public string IncidentNo { get; set; }
        public DateTime IncidentDateTime { get; set; }
        public string IsSentinel { get; set; }
        public string IncidentType { get; set; }
        public string AffectedCategory { get; set; }
        public string AffectedCategoryCode { get; set; }
        public string MainCategory { get; set; }
        public string MainCategoryCode { get; set; }
        public string SubCategory { get; set; }
        public string SubCategoryCode { get; set; }
        public string IncidentDetail { get; set; }
        public string IncidentDetailCode { get; set; }
        public string BriefDescriptionOfIncident { get; set; }
        public string DepartmentName { get; set; }
        public string Added_EditedBy { get; set; }
        public DateTime? Added_EditedDate { get; set; }
        public DateTime ReportedDate { get; set; }
        public string IncidentStatus { get; set; }
    }

    public class ReportIncidentListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public int ListingTabNo { get; set; }

        //Given below specific params, it is optional
        public string FacilityId { get; set; }
    }
    public class IncidentDashboardReportParams
    { 
        public int HeaderFacility { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; } 
        public string FacilityId { get; set; }
        public string IncidentTypeId { get; set; }
        public string IncidentDetail { get; set; }
        public string HarmLevel { get; set; }
        public string IncidentRiskLevel { get; set; }
        public string IncidentDepartment { get; set; }
        public string SelectedGraphType { get; set; }
        public string Year { get; set; }
        public DateTime? IncidentDateFrom { get; set; }
        public DateTime? IncidentDateTo { get; set; }
        public string PersonInvoled { get; set; }
        public string CustomProperty { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
    public class IncidentDashboardDetails
    {
        public long IncidentId { get; set; }
        public string FacilityName { get; set; }
        public string IncidentNo { get; set; }
        public DateTime IncidentDateTime { get; set; }
        public int? IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public int? IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string IncidentRiskLevel { get; set; }
        public string IncidentDepartment { get; set; }
        public int? IncidentDepartmentId { get; set; }
        public string IncidentDay { get; set; }
        public DateTime IncidentReportingDateTime { get; set; }
        public string ReportingTime { get; set; }
        public string ResponsibleStaff { get;set; }
        public long ResponsibleStaffId { get; set; }
        public string Personinvolved { get; set; }
        public int ReportingTAT { get;set; }
        public string IncidentClosureTime { get;set; }
        public DateTime IncidentClosureDateTime { get; set;}
        public string IncidentClosureTAT { get; set; }
        public string ContributingMainFactor { get; set; }  
        public string ContributingSubFactor { get; set; }
        public int? ContributingSubFactorId { get;set; }
        public int? ContributingMainFactorId { get; set; }
        public string TaskAssigned { get;set;}
        public string ActionClosure { get; set; }
        public string IncidentStatus { get;set; }
        public int? IncidentStatusId { get; set; }
        public string PersonInvolved { get; set; }

    }
    public class FacilityRecord
    {
        public long? FacilityId { get; set; }
        public string FacilityName { get; set; } = String.Empty; 
        public int RecordCount { get; set; }
        public List<PersonTypeRecord> PersonTypes { get; set; }
    }
    public class PersonTypeRecord
    {
        public string PersonType { get; set; }
        public int Count { get; set; }
    }
}
