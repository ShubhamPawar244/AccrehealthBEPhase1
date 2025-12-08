using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System.Collections.Generic;
using WebAPI.Models.Common;
namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentInvestigation")]
    public class IncidentInvestigationMaster
    {
        [Key]
        public long IncidentInvestigationId { get; set; } // Primary Key (Identity)
        public long IncidentId { get; set; }
        public long FacilityId { get; set; }
        public long IncidentApprovalId { get; set; }
        public long InvestigatorId { get; set; }
        public DateTime AsssignedDate { get; set; }
        public long AssignedBy { get; set; }
        public string IncidentReason { get; set; } // Nullable
        public string Recommendation { get; set; } // Nullable
        public string Comments { get; set; } // Nullable
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; } // Nullable
        public DateTime? ModifiedDate { get; set; } // Nullable
        public bool IsDelete { get; set; }
        public string InvestigationStatus { get; set; } // Maximum length: 30
        public bool IsRejected { get; set; }
        public string FormData { get; set; }

        public string FormValue { get; set; }
        public long? AssignedInvestigatorsId { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public DateTime? IncidentDate { get; set; }

        [NotMapped]
        public DateTime? ReportedDate { get; set; }

        [NotMapped]
        public DateTime AssignedOn { get; set; }

        [NotMapped]
        public string IncidentNumber { get; set; }

        [NotMapped]
        public string IncidentDetail { get; set; }

        [NotMapped]
        public string IncidentType { get; set; }

        [NotMapped]
        public string DepartmentName { get; set; }


        [NotMapped]
        public string DesignationName { get; set; }

        [NotMapped]
        public string AssignedByApprover { get; set; }

        [NotMapped]
        public string IncidentStatus { get; set; }

        [NotMapped]
        public string InvestigatorName { get; set; }

        [NotMapped]

        public bool StaffInvolved { get; set; }
        [NotMapped]
        public string FacilityName { get; set; }

        [NotMapped]
        public string IncidentNo { get; set; }

        [NotMapped]

        public int TATDays { get; set; }

        [NotMapped]

        public string TATCompliance { get; set; }

        public IncidentInvestigationMaster Clone()
        {
            return (IncidentInvestigationMaster)this.MemberwiseClone();
        }
    }

    public class IncidentInvestigationMasterPending
    {

        public long IncidentInvestigationId { get; set; } // Primary Key (Identity)
        public long IncidentId { get; set; }
        public long FacilityId { get; set; }
        public long IncidentApprovalId { get; set; }
        public long InvestigatorId { get; set; }

        [NotMapped]
        public DateTime? IncidentDate { get; set; }

        [NotMapped]
        public DateTime? ReportedDate { get; set; }

        [NotMapped]
        public string IncidentNumber { get; set; }

        [NotMapped]
        public string IncidentDetail { get; set; }

        [NotMapped]
        public string FacilityName { get; set; }

        [NotMapped]
        public string IncidentType { get; set; }

        [NotMapped]
        public string DepartmentName { get; set; }

        [NotMapped]
        public string AssignedByApprover { get; set; }


        [NotMapped]
        public DateTime AssignedOn { get; set; }

        [NotMapped]
        public string IncidentStatus { get; set; }

        [NotMapped]

        public int TATDays { get; set; }

        [NotMapped]

        public string TATCompliance { get; set; }

    }

    public class IncidentInvestigationMasterComplete
    {

        public long IncidentInvestigationId { get; set; } // Primary Key (Identity)
        public long IncidentId { get; set; }
        public long FacilityId { get; set; }
        public long IncidentApprovalId { get; set; }
        public long InvestigatorId { get; set; }

        [NotMapped]
        public string InvestigatorName { get; set; }

        [NotMapped]
        public DateTime? IncidentDate { get; set; }

        [NotMapped]
        public DateTime? ReportedDate { get; set; }

        [NotMapped]
        public string IncidentNumber { get; set; }

        [NotMapped]
        public string IncidentDetail { get; set; }

        [NotMapped]
        public string FacilityName { get; set; }

        [NotMapped]
        public string IncidentType { get; set; }

        [NotMapped]
        public string DepartmentName { get; set; }

        [NotMapped]
        public string AssignedByApprover { get; set; }


        [NotMapped]
        public DateTime AssignedOn { get; set; }

        [NotMapped]
        public string IncidentStatus { get; set; }

        [NotMapped]

        public int TATDays { get; set; }

        [NotMapped]

        public string TATCompliance { get; set; }

        public string InvestigationStatus { get; set; }

        [NotMapped]
        public DateTime? CompletedDate { get; set; }

    }

    public class IncidentInvestigationMasterReject
    {

        public long IncidentInvestigationId { get; set; } // Primary Key (Identity)
        public long IncidentId { get; set; }
        public long FacilityId { get; set; }
        public long IncidentApprovalId { get; set; }
        public long InvestigatorId { get; set; }

        [NotMapped]
        public DateTime? IncidentDate { get; set; }

        [NotMapped]
        public DateTime? ReportedDate { get; set; }

        [NotMapped]
        public string IncidentNumber { get; set; }

        [NotMapped]
        public string IncidentDetail { get; set; }

        [NotMapped]
        public string FacilityName { get; set; }

        [NotMapped]
        public string IncidentType { get; set; }

        [NotMapped]
        public string DepartmentName { get; set; }

        [NotMapped]
        public string AssignedByApprover { get; set; }


        [NotMapped]
        public DateTime AssignedOn { get; set; }

        [NotMapped]
        public string IncidentStatus { get; set; }

        [NotMapped]
        public string RejectedBy { get; set; }

        [NotMapped]
        public DateTime? RejectedDate { get; set; }

        [NotMapped]

        public int TATDays { get; set; }

        [NotMapped]

        public string TATCompliance { get; set; }

    }

    public class IncidentApprovalView
    {
        public IncidentApproval incidentApproval { get; set; }
        public List<IncidentApprovalInvestigators> incidentApprovalInvestigators { get; set; }
    }

    public class IncidentDetailView
    {
        public IncidentInvestigationMaster incidentInvestigationMaster { get; set; }
        public ReportIncident reportIncident { get; set; }
        public IncidentInvestigationApproval incidentInvestigationApproval { get; set; }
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
    }

    public class IncidentInvestigationMasterView
    {
        public IncidentInvestigationMaster Investigation { get; set; }
        public List<InvestigationActionTaken> ActionTaken { get; set; }
        public List<InvestigationEventSequence> EventSequence { get; set; }
        public List<InvestigationAttachment> Attachments { get; set; }
        public List<IncidentOpinion> Opinions { get; set; }
    }

    public class InvestigationUpdate
    {
        public IncidentInvestigationMaster incidentInvestigationMaster { get; set; }
        public IncidentInvestigationApproval incidentInvestigationApproval { get; set; }
        public List<InvestigationActionTaken> investigationActionTakens { get; set; }
        public List<InvestigationAttachment>investigationAttachments { get; set; }
        public List<InvestigationEventSequence> investigationEventSequences { get; set; }
        public List<IncidentOpinion> incidentOpinions { get; set; }

        public List<Incidentinvestigationformbuilderdata> incidentinvestigationformbuilderdata { get; set; } = new List<Incidentinvestigationformbuilderdata>();

        [NotMapped]
        public List<MaincategoryFormMetaData> MaincategoryFormBuilderData { get; set; }

        [NotMapped]
        public List<MaincategoryFormMetaValue> MaincategoryFormBuilderValue { get; set; }

        [NotMapped]
        public List<SubcategoryFormMetaData> SubcategoryFormBuilderData { get; set; }

        [NotMapped]
        public List<SubcategoryFormMetaValue> SubcategoryFormBuilderValue { get; set; }

        [NotMapped]
        public List<IncidentDetailFormMetaData> IncidentDetailFormBuilderData { get; set; }

        [NotMapped]
        public List<IncidentDetailFormMetaValue> IncidentDetailFormBuilderValue { get; set; }

        public string FormData { get; set; }
        public string FormValue { get; set; }

        public string IncidentNo { get; set; }

    }
    public class IncidentInvestigationListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacilityId { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }

        public long IncidentId { get; set; }

        public int IncidentDetailId { get; set; }

        public int InvestigatorId { get; set; }

        //Given below specific params, it is optional
        public string FacilityId { get; set; }

        public DateTime? IncidentFromDate { get; set; }
        public DateTime? IncidentToDate { get; set; }
    }

    public class MaincategoryFormMetaData
    {
        public string id { get; set; }
        public string name { get; set; }
        public string custom_name { get; set; }
        public object value { get; set; }
    }

    public class RejectionData
    {
        public string RejectedBy { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string Remarks { get; set; }

        [NotMapped]
        public string IncidentNo { get; set; }

    }

        public class MaincategoryFormMetaValue
    {
        public string id { get; set; }
        public object value { get; set; }
    }

    public class SubcategoryFormMetaData
    {
        public string id { get; set; }
        public string name { get; set; }
        public string custom_name { get; set; }
        public object value { get; set; }
    }

    public class SubcategoryFormMetaValue
    {
        public string id { get; set; }
        public object value { get; set; }
    }

    public class IncidentDetailFormMetaData
    {
        public string id { get; set; }
        public string name { get; set; }
        public string custom_name { get; set; }
        public object value { get; set; }
    }

    public class IncidentDetailFormMetaValue
    {
        public string id { get; set; }
        public object value { get; set; }
    }

    public class AssignedInvestigatorList
    {
        public long AssignedInvestigatorsId { get; set; }
        public int RowNo { get; set; }
        public long UserId { get; set; }
        public string Comments { get; set; }
        public string UserName { get; set; }
        public string Department { get; set; }
        public  string Designation { get; set; }
        public string FacilityName  { get; set; }
        public long FacilityId { get; set; }
    }
}
