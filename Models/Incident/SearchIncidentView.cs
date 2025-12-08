using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("VW_IM_SearchIncident_GetList")]
    public class SearchIncidentView
    {
        [Key]
        public long IncidentId { get; set; }
        public DateTime ReportingDateTime { get; set; }
        public int ReportingYear { get; set; }
        public string DayOfWeek { get; set; }
        public DateTime IncidentDateTime { get; set; }
        public int FacilityId { get; set; }
        public string FacilityName { get; set; }
        public string IncidentNo { get; set; }
        public bool IsSentinel { get; set; }
        public long? ReportedUserId { get; set; }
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
        public int? IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string DepartmentName { get; set; }
        public int? DepartmentId { get; set; }
        public string IncidentRiskLevel { get; set; }
        public int? IncidentRiskLevelId { get; set; }
        public string BackGroundColorCode { get; set; }
        public string RootCause { get; set; }
        public DateTime? IncidentClosureDate { get; set; }
        public string ClosedBy { get; set; }
        public string LessonLearned { get; set; }
        public string OverAllIncidentStatus { get; set; }
        public string DetailedIncidentStatus { get; set; }
        public int? IncidentStatusId { get; set; }
        public string ResponsibleStaff { get; set; }
        public string OverAllTAT { get; set; }
        public string OverAllTATCompliance { get; set; }
        public string SpecificTAT { get; set; }
        public string SpecificTATCompliance { get; set; }
        public string TATCalculationType { get; set; }
        public string ActionCompletionStatus { get; set; }
        public bool StaffInvolved { get; set; }
        public bool PatientInvolved { get; set; }
        public bool CompanionInvolved { get; set; }
        public bool VisitorInvolved { get; set; }
        public bool OutSourcedStaffInvolved { get; set; }
        public bool OthersInvolved { get; set; }

    }
    public class SubmittedIncidentView
    {
        public long IncidentId { get; set; }
        public string FacilityName { get; set; }
        public DateTime ReportedDate { get; set; }
        public DateTime IncidentDate { get; set; }      
        public string IncidentNumber { get; set; }
        public string IsSentinel { get; set; }
        public string AffectedCategory { get; set; }
        public string AffectedCategoryCode { get; set; }
        public string MainCategory { get; set; }
        public string MainCategoryCode { get; set; }
        public string IncidentDetail { get; set; }
        public string IncidentDetailCode { get; set; }
        public string IncidentType { get; set; }
        public string Department { get; set; }
        public string IncidentRiskLevel { get; set; }
        public string BackGroundColorCode { get; set; }
        public string IncidentHarmLevel { get; set; }        
        public DateTime? ClosedDate { get; set; }
        public string ClosedBy { get; set; }
        public string RootCause { get; set; }
        public string LessonLearned { get; set; }
        public string ResponsibleStaff { get; set; }
        public DateTime? RequestReceivedDate { get; set; }
        public string OverAllIncidentStatus { get; set; }
        public string DetailedIncidentStatus { get; set; }
        //public string OverAllTAT { get; set; }
        //public string OverAllTATCompliance { get; set; }
        //public string SpecificTAT { get; set; }
        //public string SpecificTATCompliance { get; set; }
        //public string TATCalculationType { get; set; }
        //public string ActionCompletionStatus { get; set; }

    }
    public class SubmittedByMeListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacilityId { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        //Given below specific params, it is optional
        public string FacilityId { get; set; }
        public string PersonInvolved { get; set; }
        public DateTime? IncidentFromDate { get; set; }
        public DateTime? IncidentToDate { get; set; }
        public long? IncidentId { get; set; }
        public int? IncidentDetailId { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public int? IncidentStatusId { get; set; }
        public string OverAllIncidentStatus { get; set; }
        public int? IncidentTypeId { get; set; }
        public int? DepartmentId { get; set; }
        public int? IncidentRiskLevelId { get; set; }
        public string DayOfWeek { get; set; }
        public string ReportingYear { get; set; }
    }
    public class AllIncidentView
    {
        public long IncidentId { get; set; }
        public string FacilityName { get; set; }
        public DateTime ReportedDate { get; set; }
        public DateTime IncidentDate { get; set; }
        public string IncidentNumber { get; set; }
        public string IsSentinel { get; set; }
        public string AffectedCategory { get; set; }
        public string AffectedCategoryCode { get; set; }
        public string MainCategory { get; set; }
        public string MainCategoryCode { get; set; }
        public string IncidentDetail { get; set; }
        public string IncidentDetailCode { get; set; }
        public string IncidentType { get; set; }
        public string Department { get; set; }
        public string IncidentRiskLevel { get; set; }
        public string BackGroundColorCode { get; set; }
        public string IncidentHarmLevel { get; set; }
        public DateTime? ClosedDate { get; set; }
        public string ClosedBy { get; set; }
        public string RootCause { get; set; }
        public string LessonLearned { get; set; }
        public string ResponsibleStaff { get; set; }
        public DateTime? RequestReceivedDate { get; set; }
        public string OverAllIncidentStatus { get; set; }
        public string DetailedIncidentStatus { get; set; }
        public string OverAllTAT { get; set; }
        public string OverAllTATCompliance { get; set; }
        public string SpecificTAT { get; set; }
        public string SpecificTATCompliance { get; set; }
        public string TATCalculationType { get; set; }
        public string ActionCompletionStatus { get; set; }

    }
    public class AllIncidentListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacilityId { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        //Given below specific params, it is optional
        public string FacilityId { get; set; }
        public string PersonInvolved { get; set; }
        public DateTime? IncidentFromDate { get; set; }
        public DateTime? IncidentToDate { get; set; }
        public long? IncidentId { get; set; }
        public int? IncidentDetailId { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public int? IncidentStatusId { get; set; }
        public string OverAllIncidentStatus { get; set; }
        public int? IncidentTypeId { get; set; }
        public int? DepartmentId { get; set; }
        public int? IncidentRiskLevelId { get; set; }
        public string DayOfWeek { get; set; }
        public string ResponsibleStaff { get; set; }
        public string OverAllTATCompliance { get; set; }
        public string ReportingYear { get; set; }
    }
    public class DeletedIncidentListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacilityId { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        //Given below specific params, it is optional
        public string FacilityId { get; set; }
        public string PersonInvolved { get; set; }
        public DateTime? IncidentFromDate { get; set; }
        public DateTime? IncidentToDate { get; set; }
        public long? IncidentId { get; set; }
        public int? IncidentDetailId { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public int? IncidentStatusId { get; set; }
        public int? IncidentTypeId { get; set; }
        public int? DepartmentId { get; set; }
        public int? IncidentRiskLevelId { get; set; }
        public string DayOfWeek { get; set; }
        public string ReportingYear { get; set; }
    }
    public class IncidentHistoryList
    {
        public string Task { get; set; }
        public string ResponsibleStaff { get; set; }
        public string Department { get; set; }
        public string RequestReceivedDate { get; set; }
        public string CompletedDate { get; set; }
    }
    public class DeleteTypeList
    {
        public string Task { get; set; }
        public string IncidentStatus { get; set; }
        public long SpecificTableRecordId { get; set; }
        public long IncidentId { get; set; }
    }
    public class DeletedIncidentParams
    {
        //Given below params are default which must come with values
        public int HeaderFacilityId { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public string Remarks { get; set; }
        public DeleteTypeList DeleteTypeList { get; set; }
    }

    public class DeletedIncidentLogViewParams
    {
        //Given below params are default which must come with values
        public int HeaderFacilityId { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public string Remarks { get; set; }
        public long DeletedIncidentLogId { get; set; }
    }


    public class DeletedIncidentLogView
    {
        public long DeletedBy { get; set; }
        public string DeletedByName { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public DateTime DeletedDate { get; set; }
        public string Remarks { get; set; }
        public string DeletedType { get; set; }
        public long DeletedIncidentLogId { get; set; }
        public long IncidentId { get; set; }
    }

    public class SendReminderMailParams
    {
        //Given below params are default which must come with values
        public int HeaderFacilityId { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public string Remarks { get; set; }
        public long IncidentId { get; set; }
        public string IncidentStatus { get; set; }
        public string ResponsibleStaff { get; set; }
    }
}
