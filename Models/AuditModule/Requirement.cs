
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace WebAPI.Models.AuditModule
{
    [Table("Requirement")]
    public class Requirement
    {
        public int RequirementID { get; set; }
        public string RequirementName { get; set; }
        public string Description { get; set; }
        public bool IsDeleted { get; set; } = false; //default = 0
        public bool IsUpdated { get; set; }
        public bool IsCreated { get; set; }
        public int? ParentID { get; set; }
        public string Status { get; set; }
    }
}

