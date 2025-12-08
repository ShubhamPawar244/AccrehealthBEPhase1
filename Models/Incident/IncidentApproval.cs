using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System.Collections.Generic;
using WebAPI.Models.Common;
using Org.BouncyCastle.Asn1.Cms;
using System.Diagnostics.Eventing.Reader;
namespace WebAPI.Models.Incident
{
    [Table("tbl_im_incidentapproval")]
    public class IncidentApproval
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IncidentApprovalId { get; set; }
        public long IncidentId { get; set; }
        public long FacilityId { get; set; }
        public long ApproverUserId { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public int? IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public string ClinicalType { get; set; }
        public long? MainCategoryId { get; set; }
        public string MainCategory { get; set; }
        public long? SubCategoryId { get; set; }
        public string SubCategory { get; set; }
        public long? IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public int? DepartmentId { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string IncidentReoccurence { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }
        public string LocationDetials { get; set; }
        public string AdditionalStaffNotify { get; set; }
        public string ApproverStatus { get; set; }
        public string RejectedReason { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsDelete { get; set; }
        public int? AffectedCategoryId { get; set; }
        public string AffectedCategory { get; set; }
        public bool? IsSentinel { get; set; }
        public bool? IsRejected { get; set; }
        public string SLAPriority { get; set; }
        public long? MergedIncidentId { get; set; }
        public string RequestRemarks { get; set; }
        public string OthersName { get; set; }
        public bool IsEdited { get; set; }

        [NotMapped]
        public string IncidentMainCategory { get; set; }

        [NotMapped]
        public string IncidentTypeName { get; set; }

        [NotMapped]
        public string DepartmentName { get; set; }

        [NotMapped]
        public string ApprovedBy { get; set; }

        [NotMapped]
        public TimeSpan ApprovalTime { get; set; }

        [NotMapped]
        public string ApproverDepartment { get; set; }

        [NotMapped]
        public string IncidentNo { get; set; }

        [NotMapped]
        public int ModuleId { get; set; }

        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
    }

    public class IncidentApprovalList
    {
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
        public string AddedEditedBy { get; set; }
        public DateTime? AddedEditedDate { get; set; }
        public DateTime ReportedDate { get; set; }
        public string IncidentStatus { get; set; }
        public int? TAT { get; set; }
        public string TATCompliance { get; set;}
        public string Remarks { get; set; }
        public string ApprovalStatus { get; set; }
    }

    public class IncidentApprovalListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public long HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }

        //Given below specific params, it is optional
        public string FacilityIds { get; set; }
        public DateTime? IncidentFromDate { get; set; }
        public DateTime? IncidentToDate { get; set; }
        public long IncidentId { get; set; }
        public long IncidentDetailId { get; set; }
        public int IncidentTypeId { get; set; }
        public long ReportedBy { get; set; }
        public long MainCategoryId { get; set; }
        public long SubCategoryId { get; set; }
        public int AffectedCategoryId { get; set; }
        public DateTime? ApprovalFromDate { get; set; }
        public DateTime? ApprovalToDate { get; set; }
        public string ApprovalStatus { get; set; }
        public long ApprovalBy { get; set; }
        public bool LastSevenDays { get; set; } = false;
    }

    public class IncidentApprovalEntry
    {
        public string FacilityName { get; set; }
        public long FacilityId { get; set; }
        public long IncidentId { get; set; }
        public string IncidentNo { get; set; }
        public string IsSentinel { get; set; }
        public long IncidentApprovalId { get; set; }
        public int? AffectedCategoryId { get; set; }
        public string AffectedCategory { get; set; }
        public string AffectedCategoryCode { get; set; }
        public long? MainCategoryId { get; set; }
        public string MainCategory { get; set; }
        public string MainCategoryCode { get; set; }
        public long? SubCategoryId { get; set; }
        public string SubCategory { get; set; }
        public string SubCategoryCode { get; set; }
        public long? IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public string IncidentDetailCode { get; set; }
        public string ClinicalType { get; set; }
        public int? DepartmentId { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string DepartmentName { get; set; }
        public string LocationDetials { get; set; }
        public int? IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public string AdditionalStaffNotify { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }
        public List<IncidentApproval_AdditionalNotifyStaff> incidentApproval_AdditionalNotifyStaff { get; set; }
        public List<IncidentApprovalOpinion> incidentOpinions { get; set; }
        public List<ReoccurrenceDetails> reoccurrenceDetails { get; set; }
        public List<MergeIncidentList> mergeIncidentList { get; set; }
    }

    public class MergeIncidentList
    { 
        public long IncidentId { get; set; }
        public string IncidentNo { get; set; }
        public DateTime IncidentDateTime { get; set; }
        public string AffectedCategory { get; set; }
        public string AffectedCategoryCode { get; set; }
        public string MainCategory { get; set; }
        public string MainCategoryCode { get; set; }
        public string CategoryDetail { get; set; }
        public string CategoryDetailCode { get; set; }
        public long? FacilityId { get; set; }
    }

    public class MergeIncidentSave
    {
        public long IncidentId { get; set; }
        public long FacilityId { get; set; }
        public long ApproverUserId { get; set; }
        public DateTime ApprovalDate { get; set; }
        public int IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public string ClinicalType { get; set; }
        public int? AffectedCategoryId { get; set; }
        public string AffectedCategory { set; get; }
        public long? MainCategoryId { get; set; }
        public string MainCategory { get; set; }
        public long? SubCategoryId { get; set; }
        public string SubCategory { get; set; }
        public long? IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string IncidentReoccurence { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays {  get; set; }  
        public string LocationDetials { get; set; } 
        public string AdditionalStaffNotify { get; set; }
        public string ApproverStatus { get; set; }
        public bool? IsSentinel { get; set; }
        public string SLAPriority { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public long? MergedIncidentId { get; set; }
        public string OthersName { get; set; }
        public List<IncidentApproval_ReoccurrenceLog> incidentApproval_ReoccurrenceLog { get; set; }
        public List<IncidentApproval_AdditionalNotifyStaff> incidentApproval_AdditionalNotifyStaff { get; set; }
    }

    public class RequestIncidentSave
    {
        public long IncidentId { get; set; }
        public long FacilityId { get; set; }
        public long ApproverUserId { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }
        public string ApproverStatus { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public string RequestRemarks { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public List<IncidentApproval_ReoccurrenceLog> incidentApproval_ReoccurrenceLog { get; set; }
        public List<IncidentApproval_AdditionalNotifyStaff> incidentApproval_AdditionalNotifyStaff { get; set; }
    }

    public class IncidentApprovalPendingDownload
    {
        public string FacilityName { get; set; }
        public string IncidentNumber { get; set; }
        public DateTime IncidentDate { get; set; }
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
        public string ReportedBy { get; set; }
        public DateTime? Added_EditedDate { get; set; }
        public DateTime ReportedDate { get; set; }
        public string IncidentStatus { get; set; }
        public int? TAT { get; set; }
        public string TATCompliance { get; set; }
    }

    public class IncidentApprovalCompletedDownload
    {
        public string FacilityName { get; set; }
        public string IncidentNumber { get; set; }
        public DateTime IncidentDate { get; set; }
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
        public string ApprovedRejectedBy { get; set; }
        public DateTime? ApprovedRejectedDate { get; set; }
        public DateTime ReportedDate { get; set; }
        public string IncidentStatus { get; set; }
        public int? TAT { get; set; }
        public string TATCompliance { get; set; }
        public string Remarks { get; set; }
        public string ApprovalStatus { get; set; }
    }

    public class IncidentApprovalRejectedDownload
    {
        public string FacilityName { get; set; }
        public string IncidentNumber { get; set; }
        public DateTime IncidentDate { get; set; }
        public string IncidentType { get; set; }
        public string AffectedCategory { get; set; }
        public string AffectedCategoryCode { get; set; }
        public string MainCategory { get; set; }
        public string MainCategoryCode { get; set; }
        public string SubCategory { get; set; }
        public string SubCategoryCode { get; set; }
        public string IncidentDetail { get; set; }
        public string IncidentDetailCode { get; set; }
        public string DepartmentName { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public DateTime ReportedDate { get; set; }
        public string IncidentStatus { get; set; }
        public string ApprovalStatus { get; set; }
    }

    public class TATData
    {
        public int TATDays { get; set; }
        public string TATCompliance { get; set; }
    }

    public class SkipIncidentSave
    {
        public long IncidentId { get; set; }
        public long FacilityId { get; set; }
        public long ApproverUserId { get; set; }
        public DateTime ApprovalDate { get; set; }
        public int IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public string ClinicalType { get; set; }
        public int? AffectedCategoryId { get; set; }
        public string AffectedCategory { set; get; }
        public long? MainCategoryId { get; set; }
        public string MainCategory { get; set; }
        public long? SubCategoryId { get; set; }
        public string SubCategory { get; set; }
        public long? IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string IncidentReoccurence { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }
        public string LocationDetials { get; set; }
        public string AdditionalStaffNotify { get; set; }
        public string ApproverStatus { get; set; }
        public bool? IsSentinel { get; set; }
        public string SLAPriority { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public string OthersName { get; set; }
        public List<IncidentApproval_ReoccurrenceLog> incidentApproval_ReoccurrenceLog { get; set; }
        public List<IncidentApproval_AdditionalNotifyStaff> incidentApproval_AdditionalNotifyStaff { get; set; }
    }

    public class ReoccurrenceDetails
    {
        public long IncidentClosureId { get; set; }
        public long IncidentId { get; set; }
        public string IncidentNo { get; set; }
        public long? IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public string IncidentDetailCode { get; set; }
        public DateTime IncidentDate { get; set; }
        public DateTime SubmittedDate { get; set; }
        public string LocationDetails  { get; set; }
        public string IncidentReason { get; set; }
        public string Recommendation { get; set; }
        public int ReoccurenceDays { get; set; }
    }

    public class OpinionRequestSave
    {
        public long IncidentId { get; set; }
        public long IncidentApprovalId { get; set; }
        public long FacilityId { get; set; }
        public List<ResponsibleUserList> OpinionLists { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public string IncidentNo { get; set; }
        public long ApproverUserId { get; set; }
        public DateTime ApprovalDate { get; set; }
        public int IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public string ClinicalType { get; set; }
        public int? AffectedCategoryId { get; set; }
        public string AffectedCategory { set; get; }
        public long? MainCategoryId { get; set; }
        public string MainCategory { get; set; }
        public long? SubCategoryId { get; set; }
        public string SubCategory { get; set; }
        public long? IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string IncidentReoccurence { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }
        public string LocationDetials { get; set; }
        public string AdditionalStaffNotify { get; set; }
        public bool? IsSentinel { get; set; }
        public string SLAPriority { get; set; }
        public string OthersName { get; set; }
        public List<IncidentApproval_ReoccurrenceLog> incidentApproval_ReoccurrenceLog { get; set; }
        public List<IncidentApproval_AdditionalNotifyStaff> incidentApproval_AdditionalNotifyStaff { get; set; }
    }

    public class ResponsibleUserList
    {
        public long UserId { get; set; }
        public string Comments { get; set; }
    }

    public class AssignInvestigatorSave
    {
        public long IncidentId { get; set; }
        public long IncidentApprovalId { get; set; }
        public long FacilityId { get; set; }
        public List<ResponsibleUserList> investigatorList { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public string IncidentNo { get; set; }
        public long ApproverUserId { get; set; }
        public DateTime ApprovalDate { get; set; }
        public int IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public string ClinicalType { get; set; }
        public int? AffectedCategoryId { get; set; }
        public string AffectedCategory { set; get; }
        public long? MainCategoryId { get; set; }
        public string MainCategory { get; set; }
        public long? SubCategoryId { get; set; }
        public string SubCategory { get; set; }
        public long? IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string IncidentReoccurence { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }
        public string LocationDetials { get; set; }
        public string AdditionalStaffNotify { get; set; }
        public bool? IsSentinel { get; set; }
        public string SLAPriority { get; set; }
        public string OthersName { get; set; }
        public List<IncidentApproval_ReoccurrenceLog> incidentApproval_ReoccurrenceLog { get; set; }
        public List<IncidentApproval_AdditionalNotifyStaff> incidentApproval_AdditionalNotifyStaff { get; set; }
    }

    public class ApprovalRejectSave
    {
        public long IncidentId { get; set; }
        public long IncidentApprovalId { get; set; }
        public long FacilityId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public string IncidentNo { get; set; }
        public long ApproverUserId { get; set; }
        public int IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public string ClinicalType { get; set; }
        public int? AffectedCategoryId { get; set; }
        public string AffectedCategory { set; get; }
        public long? MainCategoryId { get; set; }
        public string MainCategory { get; set; }
        public long? SubCategoryId { get; set; }
        public string SubCategory { get; set; }
        public long? IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string IncidentReoccurence { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }
        public string LocationDetials { get; set; }
        public string AdditionalStaffNotify { get; set; }
        public bool? IsSentinel { get; set; }
        public string SLAPriority { get; set; }
        public string RejectedReason { get; set; }
        public string OthersName { get; set; }
        public List<IncidentApproval_ReoccurrenceLog> incidentApproval_ReoccurrenceLog { get; set; }
        public List<IncidentApproval_AdditionalNotifyStaff> incidentApproval_AdditionalNotifyStaff { get; set; }
    }

    public class AdditionalInvestigatorSave
    { 
        public long IncidentApprovalId { get; set; }
        public long IncidentId { get; set; }
        public long FacilityId { get; set; }
        public string IncidentNo { get; set; }
        public List<ResponsibleUserList> investigatorList { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
    }

    public class ReassignInvestigatorSave
    {
        public long IncidentApprovalId { get; set; }
        public long IncidentId { get; set; }
        public long FacilityId { get; set; }
        public string IncidentNo { get; set; }
        public List<ReassignUserList> investigatorList { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public string ReassignRemarks { get; set; }
        public bool IsReplace { get; set; }
    }

    public class ReassignUserList
    {
        public long Id { get; set; }
        public long PrevUserId { get; set; }
        public long UserId { get; set; }
        public string Comments { get; set; }
    }

    public class ReassignOpinionSave
    {
        public long IncidentApprovalId { get; set; }
        public long IncidentId { get; set; }
        public long FacilityId { get; set; }
        public string IncidentNo { get; set; }
        public List<ReassignUserList> opinionList { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public string ReassignRemarks { get; set; }
    }

    public class DeleteInvestigatorSave
    {
        public long IncidentApprovalId { get; set; }
        public long IncidentId { get; set; }
        public long FacilityId { get; set; }
        public string IncidentNo { get; set; }
        public List<long> UserIds { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
    }

    public class FillRCASave
    {
        public long IncidentId { get; set; }
        public long FacilityId { get; set; }
        public long ApproverUserId { get; set; }
        public DateTime ApprovalDate { get; set; }
        public int IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public string ClinicalType { get; set; }
        public int? AffectedCategoryId { get; set; }
        public string AffectedCategory { set; get; }
        public long? MainCategoryId { get; set; }
        public string MainCategory { get; set; }
        public long? SubCategoryId { get; set; }
        public string SubCategory { get; set; }
        public long? IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string IncidentReoccurence { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }
        public string LocationDetials { get; set; }
        public string AdditionalStaffNotify { get; set; }
        public string ApproverStatus { get; set; }
        public bool? IsSentinel { get; set; }
        public string SLAPriority { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public string OthersName { get; set; }
        public List<IncidentApproval_ReoccurrenceLog> incidentApproval_ReoccurrenceLog { get; set; }
        public List<IncidentApproval_AdditionalNotifyStaff> incidentApproval_AdditionalNotifyStaff { get; set; }
    }

    public class IncidentApprovalAccordion
    {
        public string FacilityName { get; set; }
        public long FacilityId { get; set; }
        public long IncidentId { get; set; }
        public string IncidentNo { get; set; }
        public string IsSentinel { get; set; }
        public long IncidentApprovalId { get; set; }
        public int? AffectedCategoryId { get; set; }
        public string AffectedCategory { get; set; }
        public string AffectedCategoryCode { get; set; }
        public long? MainCategoryId { get; set; }
        public string MainCategory { get; set; }
        public string MainCategoryCode { get; set; }
        public long? SubCategoryId { get; set; }
        public string SubCategory { get; set; }
        public string SubCategoryCode { get; set; }
        public long? IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public string IncidentDetailCode { get; set; }
        public string ClinicalType { get; set; }
        public int? DepartmentId { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string DepartmentName { get; set; }
        public string LocationDetials { get; set; }
        public int? IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public string AdditionalStaffNotify { get; set; }
        public string IncidentReoccurence { get; set; }
        public string ApproverStatus { get; set; }
        public DateTime ApprovedDateTime { get; set; }
        public string ApprovalRemarks { get; set; }
        public string ApprovedBy { get; set; }

        public string IncidentStatus { get; set; }
        public List<IncidentApproval_AdditionalNotifyStaff> incidentApproval_AdditionalNotifyStaff { get; set; }
        public List<IncidentApprovalOpinion> incidentOpinions { get; set; }
        public List<IncidentApproval_ReoccurrenceLog> reoccurrenceList { get; set; }
        public List<IncidentInvestigator_RejectedAndReAssigned> rejectedHistory { get; set; }
        public List<IncidentInvestigator_RejectedAndReAssigned> reassignInvestigatorHistory { get; set; }
        public List<IncidentApproval_ReAssignedOpinionLog> reassignOpinionHistory { get; set; }
        public List<IncidentApproval_RequestedLog> requestedHistory { get; set; }
        public List<ReplaceHistory> replaceHistory { get; set; }
        public List<AssignedInvestigatorList> assignedInvestigatorList { get; set; }
    }

    public class PopupData
    {
        public string Type { get; set; }
        public string Definition { get; set; }
    }

    public class SentinelDefinition
    {
        public string Definition { get; set; }
        public string Inclusion { get; set; }
        public string Exclusion { get; set; }
    }

    public class IncidentCategoryParams
    {
        public int? AffectedCategoryId { get; set; }
        public long HeaderFacilityId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string keyword { get; set; }
    }

    public class IncidentCategoryList
    {
        public long MainCategoryId { get; set; }
        public string MainCategoryCode { get; set; }
        public string MainCategory { get; set; }
        public long SubCategoryId { get; set; }
        public string SubCategory { get; set; }
        public string SubCategoryCode { get; set; }
        public long IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public string IncidentDetailCode { get; set; }
    }
}
