using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System;


namespace WebAPI.Models.AuditModule
{
    [Table("tbl_Demo_Question", Schema = "Ahuser")]
    public class AM_Question
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // Denormalized for performance & queries
        [Required]
        [Column("template_id")]
        public int TemplateId { get; set; }

        [Column("chapter_id")]
        public int? ChapterId { get; set; }

        [Column("standard_id")]
        public int? StandardId { get; set; }

        [Column("section_id")]
        public int? SectionId { get; set; }

        [Column("main_category_id")]
        public int? MainCategoryId { get; set; }

        [Column("sub_category_id")]
        public int? SubCategoryId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("code")]
        public string Code { get; set; }

        [Required]
        [Column("question_text")]
        public string QuestionText { get; set; }

        [Required]
        [StringLength(50)]
        [Column("question_type")]
        public string QuestionType { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("max_score")]
        public int? MaxScore { get; set; }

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

        // Navigation Properties
        [JsonIgnore]
        [ForeignKey("TemplateId")]
        public virtual AM_Template Template { get; set; }

        [JsonIgnore]
        [ForeignKey("ChapterId")]
        public virtual AM_Chapter Chapter { get; set; }

        [JsonIgnore]
        [ForeignKey("StandardId")]
        public virtual AM_Standard Standard { get; set; }

        [JsonIgnore]
        [ForeignKey("SectionId")]
        public virtual AM_Section Section { get; set; }
        
        [NotMapped]
        public long loginUserId { get; set; }

        // Helper
        [NotMapped]
        public string Placement =>
            SectionId.HasValue ? "Section" :
            StandardId.HasValue ? "Standard" :
            ChapterId.HasValue ? "Chapter" : "Unknown";

        // Temporary for login context
        [NotMapped] public long LoginUserId { get; set; }
        
    }
}