using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Text.Json;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;


namespace WebAPI.Models.AuditModule
{
    [Table("tbl_AM_ComplianceMapping", Schema = "Ahuser")] 
    public class AM_Compliance
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        
        [Column("TemplateId")]
        public int TemplateId { get; set; }

       
        [ForeignKey("TemplateId")]
        public AM_Template Template { get; set; }

        [Required]
        [StringLength(200)]
        public string ComplianceName { get; set; }


        [Required]
        [Column("Status")]
        [StringLength(50)]
        public string Status { get; set; }

        [Required]
        [Column("Color")]
        [StringLength(50)]
        public string Color { get; set; }

        [Column("Score")]
        public int? Score { get; set; }

        [Required]
        [Column("DisplayOrder")]
        public int DisplayOrder { get; set; } = 0;

        [Required]
        [Column("IsActive")]
        public bool IsActive { get; set; } = true;

        [Required]
        [Column("CreatedBy")]
        public long CreatedBy { get; set; }

        [Required]
        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("UpdatedBy")]
        public long UpdatedBy { get; set; }

        [Required]
        [Column("UpdatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("IsDeleted")]
        public bool IsDeleted { get; set; } = false;
        
        [Column("ParentId")]
        public int? ParentId { get; set; }

        [Required]
        [Column("Scored")]
        public bool Scored { get; set; } = false;


        [Column("QuestionId")]
        public int? QuestionId { get; set; }
         [JsonIgnore]
        [ForeignKey("QuestionId")]
         public AM_Question Question { get; set; }

        

        [JsonIgnore]
        [NotMapped]
        public long LoginUserId { get; set; }

        [JsonIgnore]
        [NotMapped]
        public long ModuleId { get; set; }

        [JsonIgnore]
        [NotMapped]
        public long MenuId { get; set; }
    }
}