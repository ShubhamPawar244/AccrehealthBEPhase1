using Elastic.Clients.Elasticsearch.IndexLifecycleManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_Actions_RejectedLog")]
    public class Actions_RejectedLog
    {
        [Key]
        public long ActionRejectedId { get; set; }
        public long IncidentId { get; set; }
        public long ActionsId { get; set; }
        public long IncidentClosureId { get; set; }
        public long ClosureActionId { get; set; }
        public DateTime RejectedDate { get; set; }
        public long RejectedBy { get; set; }
        public string RejectedReason { get; set; }
        public bool IsDelete { get; set; }
    }
    public class RejectedActionsList
    {
         
        public long ActionRejectedId { get; set; }
        public long IncidentId { get; set; }
        public long ActionsId { get; set; }
        public long IncidentClosureId { get; set; }
        public long ClosureActionId { get; set; }
        public DateTime RejectedDate { get; set; }
        public long RejectedBy { get; set; }
        public string RejectedName { get; set; }
        public string RejectedReason { get; set; }
        public bool IsDelete { get; set; }
    }

}
