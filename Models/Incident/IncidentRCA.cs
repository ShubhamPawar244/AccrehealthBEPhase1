using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_im_IncidentRCA")]
    public class IncidentRCA
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long RCAId { get; set; }
        public long IncidentId { get; set; }
        public long IncidentClosureId { get; set; }
        public long FacilityId { get; set; }
        public DateTime RCAEntryDate { get; set; }
        public string TeamMembers { get; set; }
        public string MailNotifyStaffId { get; set; }
        public string RCAStatus { get; set; }
        public string FishboneAutogenFileName { get; set; }
        public string FishboneOriginalFileName { get; set; }
        public string FishboneAutogenFilePath { get; set; }
        public string FishboneOriginalFilePath { get; set; }
        public bool IsFillRCA { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModfiedDate { get; set; }
        public bool IsDelete { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }

        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }
        [NotMapped]
        public long LoginUserId { get; set; }
    }

    public class IncidentRCAListParams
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
        public long IncidentId { get; set; }
        public long IncidentDetailId { get; set; }
        public int IncidentTypeId { get; set; }
        public long MainCategoryId { get; set; }
        public long SubCategoryId { get; set; }
        public int AffectedCategoryId { get; set; }
        public int IncidentRiskLevelId { get; set; }
    }

    public class IncidentRCAList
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
        public string DepartmentName { get; set; }
        public string CompletedBy { get; set; }
        public DateTime? CompletedDate { get; set; }
        public DateTime AddedEditedDate { get; set; }
        public string AddedEditedBy { get; set; }
        public DateTime ReportedDate { get; set; }
        public string IncidentStatus { get; set; }
        public int? TAT { get; set; }
        public string TATCompliance { get; set; }
        public string IncidentLevel { get; set; }
        public string IncidentLevelColor { get; set; }
        public long RCAId { get; set; }
    }

    public class IncidentRCAPendingDownload
    {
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
        public string DepartmentName { get; set; }
        public DateTime ReportedDate { get; set; }
        public string IncidentStatus { get; set; }
        public int? TAT { get; set; }
        public string TATCompliance { get; set; }
        public string IncidentLevel { get; set; }
        public string IncidentLevelColor { get; set; }
        public string AddedEditedBy  { get; set; }
        public DateTime AddedEditedDate { get; set; }
    }

    public class IncidentRCACompletedDownload
    {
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
        public string DepartmentName { get; set; }
        public string CompletedBy { get; set; }
        public DateTime? CompletedDate { get; set; }
        public DateTime ReportedDate { get; set; }
        public string IncidentStatus { get; set; }
        public int? TAT { get; set; }
        public string TATCompliance { get; set; }
        public string IncidentLevel { get; set; }
        public string IncidentLevelColor { get; set; }
        public string AddedEditedBy { get; set; }
        public DateTime AddedEditedDate { get; set; }
    }

    public class IncidentRCAEntry
    {
        public string Introduction { get; set; }
        public List<RCAQuestions> rcaQuestions { get; set; }
        public string ActionPlan { get; set; }
        public long RCAId { get; set; }
        public long IncidentId { get; set; }
        public string IncidentNo { get; set; }
        public long IncidentClosureId { get; set; }
        public long IncidentApprovalId { get; set; }
        public long FacilityId { get; set; }
        public string RCAStatus { get; set; }
        public bool IsFillRCA { get; set; }
    }

    public class RCAQuestions
    {
        public int RCAQuestionstId { get; set; }
        public string Questions { get; set; }
        public string QuestionsContent { get; set; }
    }

    public class IncidentRCADraftEntry
    {
        public string Introduction { get; set; }
        public string ActionPlan { get; set; }
        public long RCAId { get; set; }
        public long IncidentId { get; set; }
        public string IncidentNo { get; set; }
        public long IncidentClosureId { get; set; }
        public long IncidentApprovalId { get; set; }
        public long FacilityId { get; set; }
        public string RCAStatus { get; set; }
        public bool IsFillRCA { get; set; }
        public string TeamMembers { get; set; }
        public string FishboneAutogenFileName { get; set; }
        public string FishboneOriginalFileName { get; set; }
        public string FishboneAutogenFilePath { get; set; }
        public string FishboneOriginalFilePath { get; set; }
        public string MailNotifyStaffId { get; set; }
        public List<IncidentRCA_EventSequence> RCAEventSequence { get; set; }
        public List<TeamMembersRCA> teamMembersRCA { get; set; }
        public List<RCAQuestionAnswers> rCAQuestionAnswers { get; set; }
        public List<RCAActions> rcaActions { get; set; }
        public List<MailToStaff> mailToStaffs { get; set; }
        public List<IncidentRCA_Attachment> incidentRCA_Attachments { get; set; }
    }

    public class TeamMembersRCA
    { 
        public long UserId { get; set; }
        public string UserName { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
    }

    public class MailToStaff
    {
        public long UserId { get; set; }
        public string UserName { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
    }

    public class RCASave
    {
        public long RCAId { get; set; }
        public long IncidentId { get; set; }
        public long IncidentClosureId { get; set; }
        public long FacilityId { get; set; }
        public string TeamMembers { get; set; }
        public string MailNotifyStaffId { get; set; }
        public string FishboneAutogenFileName { get; set; }
        public string FishboneOriginalFileName { get; set; }
        public string FishboneAutogenFilePath { get; set; }
        public string FishboneOriginalFilePath { get; set; }
        public string RCAStatus { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public string IncidentNo { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }
        public List<EventSequenceSave> eventSequenceSave { get; set; }
        public List<RCAQuestionAnswerSave> rcaQuestionAnswerSave { get; set; }
        public List<RCAActionsSave> rcaActionsSave { get; set; }
    }

    public class PreviewRCASave
    {
        public long RCAId { get; set; }
        public long IncidentId { get; set; }
        public long IncidentClosureId { get; set; }
        public long FacilityId { get; set; }
        public string TeamMembers { get; set; }
        public string MailNotifyStaffId { get; set; }
        public string FishboneAutogenFileName { get; set; }
        public string FishboneOriginalFileName { get; set; }
        public string FishboneAutogenFilePath { get; set; }
        public string FishboneOriginalFilePath { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public string IncidentNo { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }
        public List<EventSequenceSave> eventSequenceSave { get; set; }
        public List<RCAQuestionAnswerSave> rcaQuestionAnswerSave { get; set; }
        public List<RCAActionsSave> rcaActionsSave { get; set; }
    }

    public class RCAActionsSave
    {
        public int RowNo { get; set; }
        public string AssignedTask { get; set; }
        public string RootCauseFinding { get; set; }
        public string RootCauseReference { get; set; }
        public long UserId { get; set; }
        public DateTime TargetDate { get; set; }
        public bool IsManuallyAdded { get; set; }
        public string RootCause { get; set; }
        public string ExistingControl { get; set; }
        public string EffectivenessMeasure { get; set; }
    }

    public class RCAAttachmentSave
    {
        public int RowNo { get; set; }
        public string AutogenFileName { get; set; }
        public string OriginalFileName { get; set; }
        public string OriginalFilePath { get; set; }
        public string AutogenFilePath { get; set; }
    }

    public class RCAQuestionAnswerSave
    { 
        public int RCAQuestionsId { get; set; }
        public string RootCause { get; set; }
        public string RootCauseFinding { get; set; }
        public bool IsNotApplicable { get; set; }
    }

    public class EventSequenceSave
    { 
        public DateTime EventDate { get; set; }
        public string EventActivity { get; set; }
        public int OrderNo { get; set; }
    }

    public class IncidentRCAView
    {
        public string Introduction { get; set; }
        public string ActionPlan { get; set; }
        public long RCAId { get; set; }
        public long FacilityId { get; set; }
        public string IncidentNo { get; set; }
        public string FishboneAutogenFileName { get; set; }
        public string FishboneOriginalFileName { get; set; }
        public string FishboneAutogenFilePath { get; set; }
        public string FishboneOriginalFilePath { get; set; }
        public string SubmittedBy { get; set; }
        public DateTime SubmittedDate { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public List<IncidentRCA_EventSequence> RCAEventSequence { get; set; }
        public List<TeamMembersRCA> teamMembersRCA { get; set; }
        public List<RCAQuestionAnswers> rCAQuestionAnswers { get; set; }
        public List<RCAActions> rcaActions { get; set; }
        public List<MailToStaff> mailToStaffs { get; set; }
        public List<IncidentRCA_Attachment> incidentRCA_Attachments { get; set; }
    }

    public class PreviewIncidentRCAView
    {
        public string Introduction { get; set; }
        public string ActionPlan { get; set; }
        public long RCAId { get; set; }
        public long FacilityId { get; set; }
        public string IncidentNo { get; set; }
        public string FishboneAutogenFileName { get; set; }
        public string FishboneOriginalFileName { get; set; }
        public string FishboneAutogenFilePath { get; set; }
        public string FishboneOriginalFilePath { get; set; }
        public List<IncidentRCA_EventSequence> RCAEventSequence { get; set; }
        public List<TeamMembersRCA> teamMembersRCA { get; set; }
        public List<RCAQuestionAnswers> rCAQuestionAnswers { get; set; }
        public List<RCAActions> rcaActions { get; set; }
        public List<MailToStaff> mailToStaffs { get; set; }
        public List<IncidentRCA_Attachment> incidentRCA_Attachments { get; set; }
    }
}
