using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace WebAPI.Models.AuditModule
{
    [Table("tbl_Demo_Chapter", Schema = "Ahuser")]
    public class AM_Chapter
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column("template_id")]
        public int TemplateId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("code")]
        public string Code { get; set; }

        [Required]
        [StringLength(255)]
        [Column("name")]
        public string Name { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Required]
        [Column("display_order")]
        public int DisplayOrder { get; set; } = 0;
        
        [JsonIgnore]
        [Column("created_by")]
        public long CreatedBy { get; set; }
        
        [JsonIgnore]
        [Column("created_at")]
        public DateTime? CreatedAt { get; set; } 
        
        [JsonIgnore]
        [Column("updated_by")]
        public long UpdatedBy { get; set; }
        
        [JsonIgnore]
        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; } 
        
        [JsonIgnore]
        [Column("IsDeleted")]
        public bool IsDeleted { get; set; } = false;

       
        [NotMapped]
        public long LoginUserId { get; set; }

        
        [JsonIgnore]
        [ForeignKey("TemplateId")]
        public virtual AM_Template Template { get; set; }

        [JsonIgnore]
        public virtual ICollection<AM_Standard> Standards { get; set; } = new List<AM_Standard>();

        // [JsonIgnore]
        // public virtual ICollection<AM_Section> Sections { get; set; } = new List<AM_Section>();
        [JsonIgnore]
        public virtual ICollection<AM_Question> Questions { get; set; } = new List<AM_Question>();

    }
}