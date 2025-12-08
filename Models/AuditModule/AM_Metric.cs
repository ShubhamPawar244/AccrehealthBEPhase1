using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace WebAPI.Models.AuditModule
{
    [Table("tbl_AM_Metrics") ]
    public class AM_Metric
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int TemplateId { get; set; }

        [StringLength(200)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public int DisplayOrder { get; set; }
        
        [JsonIgnore]
        public long createdBy { get; set; }

        [JsonIgnore]
        public DateTime? createdAt { get; set; }
        
        [JsonIgnore]
         public long updatedBy { get; set; }

        [JsonIgnore]
        public DateTime? updatedAt { get; set; }
        
        [NotMapped]
        public long LoginUserId { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; } = false;
    }
}
