using Elastic.Clients.Elasticsearch.IndexLifecycleManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_Actions_ReAssignedActionsLog")]
    public class Actions_ReAssignedActionsLog
    {
        [Key]
        public long ReAssignedActionsLogId { get; set; }
        public long IncidentId { get; set; }
        public long IncidentClosureId { get; set; }
        public long ClosureActionId { get; set; }
        public long ResponsibleUserId { get; set; }
        public long ReAssignedResponsibleUserId { get; set; }
        public string ReAssignedRemarks { get; set; }
        public DateTime PreviousTargetDate { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDelete { get; set; }
    }

    public class ReAssignedActionsList
    {

        public long ReAssignedActionsLogId { get; set; }
        public long IncidentId { get; set; }   
        public long IncidentClosureId { get; set; }
        public long ClosureActionId { get; set; }
        public long ResponsibleUserId { get; set; }
        public string ResponsibleUserName { get; set; }
        public long ReAssignedResponsibleUserId { get; set; }
        public string ReAssignedResponsibleUserName { get; set; }
        public DateTime PreviousTargetDate { get; set; }
        public DateTime NextTargetDate { get; set; }
        public string ReAssignedRemarks { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDelete { get; set; }
    }

    public class ReAssignedActionsLog
    {
        public long ReAssignedActionsLogId { get; set; }
        public long IncidentId { get; set; }
        public long ActionsId { get; set; }
        public long IncidentClosureId { get; set; }
        public long ClosureActionId { get; set; }
        public long ResponsibleUserId { get; set; }
        public long ReAssignedResponsibleUserId { get; set; }
        public string ReAssignedRemarks { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDelete { get; set; }
        public long HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
    }
}
