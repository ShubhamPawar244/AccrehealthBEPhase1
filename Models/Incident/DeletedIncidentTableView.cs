using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace WebAPI.Models.Incident
{

    [Table("VW_IM_DeletedIncident_GetList")]
    public class DeletedIncidentTableView
    {
        [Key]
        public long DeletedIncidentLogId { get; set; }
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
        public string IncidentClosureDate { get; set; }
        public string ClosedBy { get; set; }
        public string RequestReceivedDate { get; set; }
        public string LessonLearned { get; set; }      
        public string DeletedType { get; set; }
        public string DeletedReason { get; set; }
        public string DeletedBy { get; set; }
        public DateTime DeletedOn { get; set; }
        public bool StaffInvolved { get; set; }
        public bool PatientInvolved { get; set; }
        public bool CompanionInvolved { get; set; }
        public bool VisitorInvolved { get; set; }
        public bool OutSourcedStaffInvolved { get; set; }
        public bool OthersInvolved { get; set; }

    }

    public class DeletedIncidentView
    {
        public long DeletedIncidentLogId { get; set; }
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
        public string ClosedDate { get; set; }
        public string ClosedBy { get; set; }
        public string RootCause { get; set; }
        public string LessonLearned { get; set; }
        public string ResponsibleStaff { get; set; }
        public string RequestReceivedDate { get; set; }
        public string IncidentStatus { get; set; }
        public string DeletedBy { get; set; }
        public DateTime DeletedOn { get; set; }
        public string DeletedReason { get; set; }
        public string DeletedType { get; set; }
        //public string TATCalculationType { get; set; }
        //public string ActionCompletionStatus { get; set; }

    }
}
