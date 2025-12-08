using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Diagnostics.Eventing.Reader;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentClosure")]
    public class IncidentClosure
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IncidentClosureId { get; set; }
        public long IncidentId { get; set; }
        public long FacilityId { get; set; }
        public int? IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public string ClinicalType { get; set; }
        public int? JAWDALevelId { get; set; }
        public string JAWDALevel { get;set; }
        public int? AffectedCategoryId { get; set; }
        public string AffectedCategory { set; get; }
        public long? MainCategoryId { get; set; }
        public string MainCategory { get; set; }
        public long? SubCategoryId { get; set; }
        public string SubCategory { get; set; }
        public long? IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public string IncidentReason { get; set; }
        public string LessonLearned { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string ContributingDepartmentId { get; set; }
        public string IncidentReoccurence { get; set; }
        public DateTime? IncidentClosureDate { get; set; }
        public string TBDCommittee { get; set; }
        public string ReportExternalBody { get; set; }
        public string ExternalBody { get; set; }
        public string Remarks { get; set; }
        public int? LikelihoodId { get; set; }
        public string Likelihood { get; set; }
        public int? IncidentRiskLevelId { get; set; }
        public string IncidentRiskLevel { get; set; }
        public int? ConsequenceLevelId { get; set; }
        public string ConsequenceLevel { get; set; }
        public bool IsRCARequired { get; set; }
        public bool IsRCACompleted { get; set; }
        public bool SkipRCA { get; set; }
        public string ClosureStatus { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsDelete { get; set; }
        public bool IsSentinel { get; set; }
        public string SLAPriority { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }
        public string OthersName { get; set; }
        public int? CategoryAffectedId { get; set; }
        public string CategoryAffected { get; set; }
        public string FishboneAutogenFileName { get; set; }
        public string FishboneOriginalFileName { get; set; }
        public string FishboneAutogenFilePath { get; set; }
        public string FishboneOriginalFilePath { get; set; }
        public bool IsFillRCA { get; set; }
        public bool IsAnyInvestigate { get; set; }

        [NotMapped]
        public string IncidentMainCategory { get; set; }

        [NotMapped]
        public string IncidentNo { get; set; }

        [NotMapped]
        public int ModuleId { get; set; }

        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
    }

    public class IncidentClosureListParams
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
        public DateTime? IncidentFromDate { get; set; }
        public DateTime? IncidentToDate { get; set; }
        public DateTime? ReportFromDate { get; set; }
        public DateTime? ReportToDate { get; set; }
        public int DepartmentId { get; set; }
        public int ContributingDepartmentId { get; set; }
        public int IncidentHarmLevelId { get; set; }
        public int IncidentLevelId { get;set; }
    }

    public class IncidentClosurePendingList
    {
        public long IncidentId { get; set; }
        public long IncidentClosureId { get; set; }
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
        public DateTime? RequestReceivedDate { get; set; }
        public DateTime AddedEditedDate { get; set; }
        public string AddedEditedBy { get; set; }
        public DateTime ReportedDate { get; set; }
        public string IncidentStatus { get; set; }
        public int? TAT { get; set; }
        public string TATCompliance { get; set; }
    }

    public class IncidentClosureCompletedList
    {
        public long IncidentId { get; set; }
        public long IncidentClosureId { get; set; }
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
        public DateTime AddedEditedDate { get; set; }
        public string AddedEditedBy { get; set; }
        public DateTime ReportedDate { get; set; }
        public string IncidentStatus { get; set; }
        public int? TAT { get; set; }
        public string TATCompliance { get; set; }
        public string ContributingDepartment { get; set; }
        public string IncidentLevel { get; set; }
        public string ColorCode { get; set; }
        public string RootCauses { get; set; }
        public string RCAStatus {  get; set; }
        public string HarmLevel { get; set; }
        public string CompletedBy { get; set; }
        public DateTime CompletedDate { get; set; }
    }

    public class IncidentClosurePendingDownload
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
        public DateTime? RequestReceivedDate { get; set; }
        public DateTime AddedEditedDate { get; set; }
        public string AddedEditedBy { get; set; }
        public DateTime ReportedDate { get; set; }
        public string IncidentStatus { get; set; }
        public int? TAT { get; set; }
        public string TATCompliance { get; set; }
    }

    public class IncidentClosureCompletedDownload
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
        public DateTime AddedEditedDate { get; set; }
        public string AddedEditedBy { get; set; }
        public DateTime ReportedDate { get; set; }
        public string IncidentStatus { get; set; }
        public int? TAT { get; set; }
        public string TATCompliance { get; set; }
        public string ContributingDepartment { get; set; }
        public string IncidentLevel { get; set; }
        public string ColorCode { get; set; }
        public string RootCauses { get; set; }
        public string RCAStatus { get; set; }
        public string HarmLevel { get; set; }
        public string CompletedBy { get; set; }
        public DateTime CompletedDate { get; set; }
    }

    public class IncidentClosureEntry
    {
        public long IncidentClosureId { get; set; }
        public long IncidentId { get; set; }
        public string IncidentNo { get; set; }
        public long FacilityId { get; set; }
        public int? IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public string ClinicalType { get; set; }
        public int? AffectedCategoryId { get; set; }
        public string AffectedCategory { set; get; }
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
        public string OthersName { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string IncidentReoccurence { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }
        public bool SkipRCA { get; set; }
        public bool IsFillRCA { get; set; }
        public List<ReoccurrenceDetails> reoccurrenceDetails { get; set; }
        public List<MainCategoryMetaData> mainCategoryMetaData { get; set; }
        public List<SubCategoryMetaData> subCategoryMetaData { get; set; }
        public List<IncidentDetailMetaData> incidentDetailMetaData { get; set; }
        public List<DefinitionPopup> jawdaIncidentLevelDefinition { get; set; }
        public List<DefinitionPopup> medicationHarmLevelDefinition { get; set; }
        public List<DefinitionPopup> LikelihoodDefinition { get; set; }
    }

    public class IncidentClosureDraft
    {
        public long IncidentClosureId { get; set; }
        public long IncidentId { get; set; }
        public string IncidentNo { get; set; }
        public long FacilityId { get; set; }
        public int? IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public string ClinicalType { get; set; }
        public int? AffectedCategoryId { get; set; }
        public string AffectedCategory { set; get; }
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
        public string OthersName { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string IncidentReoccurence { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }
        public bool SkipRCA { get; set; }
        public int? JAWDALevelId { get; set; }
        public string JAWDALevel { get; set; }
        public string IncidentReason { get; set; }
        public string LessonLearned { get; set; }
        public string ContributingDepartmentId { get; set; }
        public string ContributingDepartments { get; set; }
        public string TBDCommittee { get; set; }
        public string ReportExternalBody { get; set; }
        public string ExternalBody { get; set; }
        public string Remarks { get; set; }
        public int? LikelihoodId { get; set; }
        public string Likelihood { get; set; }
        public int? IncidentRiskLevelId { get; set; }
        public string IncidentRiskLevel { get; set; }
        public int? ConsequenceLevelId { get; set; }
        public string ConsequenceLevel { get; set; }
        public int? CategoryAffectedId { get; set; }
        public string CategoryAffected { get; set; }
        public bool IsRCARequired { get; set; }
        public bool IsRCACompleted { get; set; }
        public string FishboneAutogenFileName { get; set; }
        public string FishboneOriginalFileName { get; set; }
        public string FishboneAutogenFilePath { get; set; }
        public string FishboneOriginalFilePath { get; set; }
        public string ExternalBodys {  get; set; }
        public bool IsFillRCA {  get; set; }
        public List<ReoccurrenceDetails> reoccurrenceDetails { get; set; }
        public List<MainCategoryMetaData> mainCategoryMetaData { get; set; }
        public List<SubCategoryMetaData> subCategoryMetaData { get; set; }
        public List<IncidentDetailMetaData> incidentDetailMetaData { get; set; }
        public AllQuestionMetaData allQuestionMetaData { get; set; }
        public List<ContributingFactor> contributingFactors { get; set; }
        public List<NegligenceStaff> NegligenceStaffList { get; set; }
        public List<IncidentClosure_ReoccurrenceLog> reoccurrenceLog { get; set; } 
        public List<Actions> actionsList { get; set; } 
        public List<IncidentClosure_Attachment> attachments { get; set; }
        public List<IncidentRiskLevelClosure> incidentRiskLevelClosure { get; set; }
        public List<DefinitionPopup> jawdaIncidentLevelDefinition { get; set; }
        public List<DefinitionPopup> medicationHarmLevelDefinition { get; set; }
        public List<DefinitionPopup> LikelihoodDefinition { get; set; }
    }

    public class IncidentClosureMetaData
    {
        public string id { get; set; }
        public string name { get; set; }
        public string custom_name { get; set; }
        public object value { get; set; }
    }

    public class IncidentClosureOptions
    {
        public string value { get; set; }
        public string text { get; set; }
        public string key { get; set; }
    }

    public class DefinitionPopup
    { 
        public int Id { get; set; }
        public string Name { get; set; }
        public string Definition { get; set; }
    }

    public class AllDefinitionPopup
    {
        public List<DefinitionPopup> jawdaIncidentLevelDefinition { get; set; }
        public List<DefinitionPopup> medicationHarmLevelDefinition { get; set; }
        public List<DefinitionPopup> LikelihoodDefinition { get; set; }
    }

    public class ClosureSave
    { 
        public long IncidentClosureId { get; set; }
        public string IncidentNo { get; set; }
        public long FacilityId { get; set; }
        public int? IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public string ClinicalType { get; set; }
        public int? JAWDALevelId { get; set; }
        public string JAWDALevel { get; set; }
        public int? AffectedCategoryId { get; set; }
        public string AffectedCategory { set; get; }
        public long? MainCategoryId { get; set; }
        public string MainCategory { get; set; }
        public long? SubCategoryId { get; set; }
        public string SubCategory { get; set; }
        public long? IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public string IncidentReason { get; set; }
        public string LessonLearned { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string ContributingDepartmentId { get; set; }
        public string IncidentReoccurence { get; set; }
        public string TBDCommittee { get; set; }
        public string ReportExternalBody { get; set; }
        public string ExternalBody { get; set; }
        public string Remarks { get; set; }
        public int? LikelihoodId { get; set; }
        public string Likelihood { get; set; }
        public int? IncidentRiskLevelId { get; set; }
        public string IncidentRiskLevel { get; set; }
        public int? ConsequenceLevelId { get; set; }
        public string ConsequenceLevel { get; set; }
        public bool IsRCARequired { get; set; }
        public bool IsRCACompleted { get; set; }
        public bool SkipRCA { get; set; }
        public string ClosureStatus { get; set; }
        public bool IsSentinel { get; set; }
        public string SLAPriority { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }
        public string OthersName { get; set; }
        public int? CategoryAffectedId { get; set; }
        public string CategoryAffected { get; set; }
        public string FishboneAutogenFileName { get; set; }
        public string FishboneOriginalFileName { get; set; }
        public string FishboneAutogenFilePath { get; set; }
        public string FishboneOriginalFilePath { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public List<IncidentClosure_ReoccurrenceLogSave> IncidentClosure_ReoccurrenceLog { get; set; }
        public List<IncidentClosure_NegligenceStaffSave> IncidentClosure_NegligenceStaff {  get; set; }
        public List<IncidentClosure_ActionsSave> IncidentClosure_Actions { get; set; }
        public List<IncidentClosure_ContributingFactorSave> IncidentClosure_ContributingFactor { get; set; }
        public List<IncidentClosure_IncidentRiskLevelSave> incidentClosure_IncidentRiskLevel { get; set; }
        public AllQuestionMetaData allQuestionMetaData { get; set; }
    }

    public class EditClosureSave
    {
        public long IncidentClosureId { get; set; }
        public string IncidentNo { get; set; }
        public long FacilityId { get; set; }
        public int? IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public string ClinicalType { get; set; }
        public int? JAWDALevelId { get; set; }
        public string JAWDALevel { get; set; }
        public int? AffectedCategoryId { get; set; }
        public string AffectedCategory { set; get; }
        public long? MainCategoryId { get; set; }
        public string MainCategory { get; set; }
        public long? SubCategoryId { get; set; }
        public string SubCategory { get; set; }
        public long? IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public string IncidentReason { get; set; }
        public string LessonLearned { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string ContributingDepartmentId { get; set; }
        public string IncidentReoccurence { get; set; }
        public string TBDCommittee { get; set; }
        public string ReportExternalBody { get; set; }
        public string ExternalBody { get; set; }
        public string Remarks { get; set; }
        public int? LikelihoodId { get; set; }
        public string Likelihood { get; set; }
        public int? IncidentRiskLevelId { get; set; }
        public string IncidentRiskLevel { get; set; }
        public int? ConsequenceLevelId { get; set; }
        public string ConsequenceLevel { get; set; }
        public bool IsRCARequired { get; set; }
        public bool IsRCACompleted { get; set; }
        public bool SkipRCA { get; set; }
        public bool IsSentinel { get; set; }
        public string SLAPriority { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }
        public string OthersName { get; set; }
        public int? CategoryAffectedId { get; set; }
        public string CategoryAffected { get; set; }
        public string FishboneAutogenFileName { get; set; }
        public string FishboneOriginalFileName { get; set; }
        public string FishboneAutogenFilePath { get; set; }
        public string FishboneOriginalFilePath { get; set; }
        public bool IsRecalculateRCA {  get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public List<IncidentClosure_ReoccurrenceLogSave> IncidentClosure_ReoccurrenceLog { get; set; }
        public List<IncidentClosure_NegligenceStaffSave> IncidentClosure_NegligenceStaff { get; set; }
        public List<IncidentClosure_ActionsSave> IncidentClosure_Actions { get; set; }
        public List<IncidentClosure_ContributingFactorSave> IncidentClosure_ContributingFactor { get; set; }
        public List<IncidentClosure_IncidentRiskLevelSave> incidentClosure_IncidentRiskLevel { get; set; }
        public AllQuestionMetaData allQuestionMetaData { get; set; }
    }

    public class AdditionalFields
    {
        public string DepartmentName { get; set; }
        public string LocationDetails { get; set; }
        public string ContributingFactor { get; set; }
    }

    public class FillRCAClosureSave
    {
        public long IncidentClosureId { get; set; }
        public string IncidentNo { get; set; }
        public long FacilityId { get; set; }
        public int? IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public string ClinicalType { get; set; }
        public int? JAWDALevelId { get; set; }
        public string JAWDALevel { get; set; }
        public int? AffectedCategoryId { get; set; }
        public string AffectedCategory { set; get; }
        public long? MainCategoryId { get; set; }
        public string MainCategory { get; set; }
        public long? SubCategoryId { get; set; }
        public string SubCategory { get; set; }
        public long? IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public string IncidentReason { get; set; }
        public string LessonLearned { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string ContributingDepartmentId { get; set; }
        public string IncidentReoccurence { get; set; }
        public string TBDCommittee { get; set; }
        public string ReportExternalBody { get; set; }
        public string ExternalBody { get; set; }
        public string Remarks { get; set; }
        public int? LikelihoodId { get; set; }
        public string Likelihood { get; set; }
        public int? IncidentRiskLevelId { get; set; }
        public string IncidentRiskLevel { get; set; }
        public int? ConsequenceLevelId { get; set; }
        public string ConsequenceLevel { get; set; }
        public bool IsSentinel { get; set; }
        public string SLAPriority { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }
        public string OthersName { get; set; }
        public int? CategoryAffectedId { get; set; }
        public string CategoryAffected { get; set; }
        public string FishboneAutogenFileName { get; set; }
        public string FishboneOriginalFileName { get; set; }
        public string FishboneAutogenFilePath { get; set; }
        public string FishboneOriginalFilePath { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public List<IncidentClosure_ReoccurrenceLogSave> IncidentClosure_ReoccurrenceLog { get; set; }
        public List<IncidentClosure_NegligenceStaffSave> IncidentClosure_NegligenceStaff { get; set; }
        public List<IncidentClosure_ActionsSave> IncidentClosure_Actions { get; set; }
        public List<IncidentClosure_ContributingFactorSave> IncidentClosure_ContributingFactor { get; set; }
        public List<IncidentClosure_IncidentRiskLevelSave> incidentClosure_IncidentRiskLevel { get; set; }
        public AllQuestionMetaData allQuestionMetaData { get; set; }
    }

    public class IncidentClosureView
    {
        public long IncidentClosureId { get; set; }
        public long IncidentId { get; set; }
        public string IncidentNo { get; set; }
        public long FacilityId { get; set; }
        public int? IncidentTypeId { get; set; }
        public string IncidentType { get; set; }
        public string ClinicalType { get; set; }
        public int? AffectedCategoryId { get; set; }
        public string AffectedCategory { set; get; }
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
        public string OthersName { get; set; }
        public int? IncidentHarmLevelId { get; set; }
        public string IncidentHarmLevel { get; set; }
        public string IncidentReoccurence { get; set; }
        public int? IncidentClosureTATId { get; set; }
        public int? ClosureTATDays { get; set; }
        public bool SkipRCA { get; set; }
        public int? JAWDALevelId { get; set; }
        public string JAWDALevel { get; set; }
        public string IncidentReason { get; set; }
        public string LessonLearned { get; set; }
        public string ContributingDepartmentId { get; set; }
        public string ContributingDepartments { get; set; }
        public string TBDCommittee { get; set; }
        public string ReportExternalBody { get; set; }
        public string ExternalBody { get; set; }
        public string Remarks { get; set; }
        public int? LikelihoodId { get; set; }
        public string Likelihood { get; set; }
        public int? IncidentRiskLevelId { get; set; }
        public string IncidentRiskLevel { get; set; }
        public int? ConsequenceLevelId { get; set; }
        public string ConsequenceLevel { get; set; }
        public int? CategoryAffectedId { get; set; }
        public string CategoryAffected { get; set; }
        public bool IsRCARequired { get; set; }
        public bool IsRCACompleted { get; set; }
        public string FishboneAutogenFileName { get; set; }
        public string FishboneOriginalFileName { get; set; }
        public string FishboneAutogenFilePath { get; set; }
        public string FishboneOriginalFilePath { get; set; }
        public string ExternalBodys { get; set; }
        public bool IsFillRCA { get; set; }
        public List<ReoccurrenceDetails> reoccurrenceDetails { get; set; }
        public List<MainCategoryMetaData> mainCategoryMetaData { get; set; }
        public List<SubCategoryMetaData> subCategoryMetaData { get; set; }
        public List<IncidentDetailMetaData> incidentDetailMetaData { get; set; }
        public AllQuestionMetaData allQuestionMetaData { get; set; }
        public List<ContributingFactor> contributingFactors { get; set; }
        public List<NegligenceStaff> NegligenceStaffList { get; set; }
        public List<IncidentClosure_ReoccurrenceLog> reoccurrenceLog { get; set; }
        public List<Actions> actionsList { get; set; }
        public List<IncidentClosure_Attachment> attachments { get; set; }
        public List<IncidentRiskLevelClosure> incidentRiskLevelClosure { get; set; }
        public List<DefinitionPopup> jawdaIncidentLevelDefinition { get; set; }
        public List<DefinitionPopup> medicationHarmLevelDefinition { get; set; }
        public List<DefinitionPopup> LikelihoodDefinition { get; set; }
    }

    public class IncidentRiskLevelClosureCalculation
    {
        public int IncidentRiskLevelId { get; set; }
        public string IncidentRiskLevel { get; set; }
        public string ActionToBeTaken { get; set; }
        public string BackgroundColorCode { get; set; }
        public bool IsRCARequired { get; set; }
        public string RCAStatus { get; set; }
    }

    public class IncidentRiskLevelClosureParams
    {
        public long HeaderFacilityId { get; set; }
        public int ConsequenceLevelId { get; set; }
        public int LikelihoodId { get; set; }
        public string IncidentNo { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
    }

    public class IncidentRiskLevelData
    {
        public IncidentRiskLevelClosureCalculation incidentRiskLevelClosure { get; set; }
        public string Message { get; set; }
    }   
}
