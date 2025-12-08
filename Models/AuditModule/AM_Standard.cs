using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Collections.Generic;


namespace WebAPI.Models.AuditModule
{
    [Table("tbl_Demo_Standard", Schema = "Ahuser")]
    public class AM_Standard
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column("template_id")]
        public int TemplateId { get; set; }

        [Required]
        [Column("chapter_id")]
        public int ChapterId { get; set; }

        [Required]
        [StringLength(255)]
        //[Column("name")]
        public string name { get; set; }

        [Required]
        [StringLength(50)]
        //[Column("code")]
        public string code { get; set; }
            
        //[Column("description")]
        public string description { get; set; }

        public long RequirementLevel { get; set; }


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
        [ForeignKey("ChapterId")]
        public virtual AM_Chapter Chapter { get; set; }

        [JsonIgnore]
        public virtual ICollection<am_MeasurableElement> amMeasurableElement { get; set; } = new List<am_MeasurableElement>();

         [JsonIgnore]
         public virtual ICollection<AM_Question> Questions { get; set; } 
    }
}