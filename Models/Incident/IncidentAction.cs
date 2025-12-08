using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;
using Serilog;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System.Collections.Generic;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_Actions")]
    public class IncidentAction
    {
        [Key]
        public long ActionsId { get; set; }
        public long IncidentId { get; set; }
        public long IncidentClosureId { get; set; }
        public long ClosureActionId { get; set; }
        public string ActionStatus { get; set; }
        public string Comments { get; set; }
        public DateTime? ClosedDate { get; set; }
        public long ClosedBy { get; set; }
        public string ApprovalStatus { get; set; }
        public string ApprovalRemarks { get; set; }
        public long? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public bool IsRejected { get; set; }
        public bool IsDelete { get; set; }
    }

    public class IncidentActionSave
    {
        public long ActionsId { get; set; }
        public long IncidentId { get; set; }
        public string FacilityName { get; set; }
        public string IncidentNo { get; set; }
        public DateTime IncidentDateTime { get; set; }
        public string TaskAssigned { get; set; }
        public long ResponsibleStaffId { get; set; }
        public string ResponsibleStaff { get; set; }
        public long ResponsibleStaffDepartmentId { get; set; }        
        public string BriefDescriptionOfIncident { get; set; }
        public string DepartmentName { get; set; }
        public DateTime? TargetDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string ActionStatus { get; set; }
        public string Comments { get; set; }
        public long SubmittedById { get; set; }
        public string SubmittedBy { get; set; }
        public long? ApprovedById { get; set; }
        public string ApprovedBy { get; set; }
        public string ApproverRemarks { get; set; }
        public bool IsRejected { get; set; }
        public bool IsDelete { get; set; }
        public string ApprovalStatus { get; set; }
        public DateTime ClosedDate { get; set; }
        public long ClosedById { get; set; }
        public string ClosedBy { get; set; }
        public string ColorCode { get;set; }
        public long HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long IncidentClosureId { get; set; }
        public long ClosureActionId { get; set; }
        public List<RejectedActionsList> RejectedActionsList { get; set; }
        public List<ActionAttachments> ActionAttachmentList { get; set; }
        //public List<ReAssignedActionsList> ReAssignedActionsList { get; set; }
    }
    public class IncidentActionlList
    {
        public long ActionsId { get; set; }
        public long IncidentId { get; set; }
        public string FacilityName { get; set; }
        public string IncidentNo { get; set; }
        public DateTime? IncidentDateTime { get; set; }
        public string TaskAssigned { get; set; }
        public long ResponsibleStaffId { get; set; }
        public string ResponsibleStaff { get; set; }
        public long ResponsibleStaffDepartmentId { get; set; }
        public string IncidentType { get; set; }
        public string IncidentDetail { get; set; }
        public string IncidentDetailCode { get; set; }
        public string BriefDescriptionOfIncident { get; set; }
        public string DepartmentName { get; set; }
        public DateTime? TargetDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string ActionStatus { get; set; }
        public string Comments { get; set; }
        public long SubmittedById { get; set; }
        public string SubmittedBy { get; set; }
        public long? ApprovedBy { get; set; }
        public string ApproverRemarks { get; set; }
        public bool IsRejected { get; set; }
        public bool IsDelete { get; set; }
        public string ApprovalStatus { get; set; }
        public DateTime? ClosedDate { get; set; }
        public long ClosedBy { get; set; }
        public string ColorCode { get; set; }
        public long IncidentClosureId { get; set; }
        public long ClosureActionId { get; set; }

    }

    public class IncidentPendingActions
    {
        public long ActionsId { get; set; }
        public long IncidentId { get; set; }
        public string FacilityName { get; set; }
        public string IncidentNo { get; set; }
        public DateTime? IncidentDateTime { get; set; }
        public string TaskAssigned { get; set; }
        public long ResponsibleStaffId { get; set; }
        public string ResponsibleStaff { get; set; }
        public long ResponsibleStaffDepartmentId { get; set; }
        public string BriefDescriptionOfIncident { get; set; }
        public string DepartmentName { get; set; }
        public DateTime? TargetDate { get; set; }        
        public string ActionStatus { get; set; }        
        public bool IsRejected { get; set; }
        public bool IsDelete { get; set; }       
        public string ColorCode { get; set; }
        public long IncidentClosureId { get; set; }
        public long ClosureActionId { get; set; }
    }
    public class IncidentApprovalPendingActions
    {
        public long ActionsId { get; set; }
        public long IncidentId { get; set; }
        public string FacilityName { get; set; }
        public string IncidentNo { get; set; }
        public DateTime? IncidentDateTime { get; set; }
        public string TaskAssigned { get; set; }
        public long ResponsibleStaffId { get; set; }
        public string ResponsibleStaff { get; set; }
        public long ResponsibleStaffDepartmentId { get; set; } 
        public string BriefDescriptionOfIncident { get; set; }
        public string DepartmentName { get; set; }
        public DateTime? TargetDate { get; set; }
        public DateTime? SubmittedDate { get; set; }        
        public string ActionStatus { get; set; }
        public string Comments { get; set; }
        public long SubmittedById { get; set; }
        public string SubmittedBy { get; set; }        
        public bool IsRejected { get; set; }
        public bool IsDelete { get; set; }     
        public string ColorCode { get; set; }
        public long IncidentClosureId { get; set; }
        public long ClosureActionId { get; set; }
        public string ApprovalStatus { get; set; }
    }

    public class IncidentCompletedActions
    {
        public long ActionsId { get; set; }
        public long IncidentId { get; set; }
        public string FacilityName { get; set; }
        public string IncidentNo { get; set; }
        public DateTime IncidentDateTime { get; set; }
        public string TaskAssigned { get; set; }
        public long ResponsibleStaffId { get; set; }
        public string ResponsibleStaff { get; set; }
        public long ResponsibleStaffDepartmentId { get; set; } 
        public string IncidentDetailCode { get; set; }
        public string BriefDescriptionOfIncident { get; set; }
        public string DepartmentName { get; set; }
        public DateTime? TargetDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string ActionStatus { get; set; }
        public string Comments { get; set; }
        public long SubmittedById { get; set; }
        public string SubmittedBy { get; set; }
        public long? ApprovedBy { get; set; }
        public string ApproverRemarks { get; set; }
        public string ApproverName{ get; set; }
        public bool IsRejected { get; set; }
        public bool IsDelete { get; set; }
        public string ApprovalStatus { get; set; }
        public DateTime? ClosedDate { get; set; }
        public long ClosedBy { get; set; }
        public string ColorCode { get; set; }
        public long IncidentClosureId { get; set; }
        public long ClosureActionId { get; set; }
    }
    public class IncidentActionListParams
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
        public DateTime? DeadlineFromDate { get; set; }
        public DateTime? DeadlineToDate { get; set; }
        public long IncidentId { get; set; } 
        public long ResponsibleStaff { get; set; }
        public long ResponsibleDepartment { get; set; }
        public long ResponsibleSpeciality { get; set; }
 
    }

    public class IncidentActionsPendingDownload
    {
        public long IncidentId { get; set; }
        public string FacilityName { get; set; }
        public string IncidentNo { get; set; }
        public DateTime IncidentDateTime { get; set; }
        public string TaskAssigned { get; set; }
        public long ResponsibleStaffId { get; set; }
        public string ResponsibleStaff { get; set; }
        public long ResponsibleStaffDepartmentId { get; set; }
        public string IncidentType { get; set; }
        public string IncidentDetail { get; set; }
        public string IncidentDetailCode { get; set; }
        public string BriefDescriptionOfIncident { get; set; }
        public string DepartmentName { get; set; }
        public DateTime? TargetDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string ActionStatus { get; set; }
        public string Comments { get; set; }
        public long SubmittedById { get; set; }
        public string SubmittedBy { get; set; }
        public long? ApprovedBy { get; set; }
        public string ApproverName { get; set; }
        public string ApproverRemarks { get; set; }
        public bool IsRejected { get; set; }
        public bool IsDelete { get; set; }
        public string ApprovalStatus { get; set; }
        public DateTime ClosedDate { get; set; }
        public long ClosedBy { get; set; }
        public string ColorCode { get; set; }
    }

    public class IncidentActionsCompletedDownload
    {
        public long IncidentId { get; set; }
        public string FacilityName { get; set; }
        public string IncidentNo { get; set; }
        public DateTime IncidentDateTime { get; set; }
        public string TaskAssigned { get; set; }
        public long ResponsibleStaffId { get; set; }
        public string ResponsibleStaff { get; set; }
        public long ResponsibleStaffDepartmentId { get; set; }
        public string IncidentType { get; set; }
        public string IncidentDetail { get; set; }
        public string IncidentDetailCode { get; set; }
        public string BriefDescriptionOfIncident { get; set; }
        public string DepartmentName { get; set; }
        public DateTime? TargetDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string ActionStatus { get; set; }
        public string Comments { get; set; }
        public long SubmittedById { get; set; }
        public string SubmittedBy { get; set; }
        public long? ApprovedBy { get; set; }
        public string ApproverName { get; set; }
        public string ApproverRemarks { get; set; }
        public bool IsRejected { get; set; }
        public bool IsDelete { get; set; }
        public string ApprovalStatus { get; set; }
        public DateTime ClosedDate { get; set; }
        public long ClosedBy { get; set; }
        public string ColorCode { get; set; }
    }

    public class IncidentActionsApprovalPendingDownload
    {
        public long IncidentId { get; set; }
        public string FacilityName { get; set; }
        public string IncidentNo { get; set; }
        public DateTime? IncidentDateTime { get; set; }
        public string TaskAssigned { get; set; }
        public long ResponsibleStaffId { get; set; }
        public string ResponsibleStaff { get; set; }
        public long ResponsibleStaffDepartmentId { get; set; }
        public string IncidentType { get; set; }
        public string IncidentDetail { get; set; }
        public string IncidentDetailCode { get; set; }
        public string BriefDescriptionOfIncident { get; set; }
        public string DepartmentName { get; set; }
        public DateTime? TargetDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string ActionStatus { get; set; }
        public string Comments { get; set; }
        public long SubmittedById { get; set; }
        public string SubmittedBy { get; set; }
        public long? ApprovedBy { get; set; }
        public string ApproverName { get; set; }
        public string ApproverRemarks { get; set; }
        public bool IsRejected { get; set; }
        public bool IsDelete { get; set; }
        public string ApprovalStatus { get; set; }
        public DateTime ClosedDate { get; set; }
        public long? ClosedBy { get; set; }
        public string ColorCode { get; set; }
    }

    public class ReAssignIncidentActions
    {
        public long ReAssignedActionsLogId { get; set; }
        public long IncidentId { get; set; }
        public long ActionsId { get; set; }
        public long IncidentClosureId { get; set; }
        public long ClosureActionId { get; set; }
        public long ResponsibleUserId { get; set; }
        public long ReAssignedResponsibleUserId { get; set; }
        public string ReAssignedRemarks { get; set; }
        public DateTime PreviousTargetDate { get; set; }
        public DateTime NextTargetDate { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDelete { get; set; }
        public long HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
    }
}
