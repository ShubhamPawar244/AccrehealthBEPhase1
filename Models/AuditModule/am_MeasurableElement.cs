using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;


namespace WebAPI.Models.AuditModule
{
    [Table("tbl_Demo_MeasurableElement", Schema = "Ahuser")]
    public class am_MeasurableElement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column("template_id")]
        public int TemplateId { get; set; }

        [Required]
        [Column("standard_id")]
        public int Standard_Id { get; set; }

        [Required]
        [StringLength(255)]
        //[Column("name")]
        public string name { get; set; }

        [Required]
        [StringLength(50)]
        //[Column("code")]
        public string code { get; set; }
        
        [Column("MetricType")]
        public string MetricType { get; set; } = "Required";
        
       [Column("metric_id")]
public string MetricIds { get; set; } 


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
        [Column("created_datetime")]
        public DateTime? Created_DateTime { get; set; } 

        [JsonIgnore]
        [Column("updated_by")]
        public long UpdatedBy { get; set; }
        
        [JsonIgnore]
        [Column("updated_datetime")]
        public DateTime? Updated_DateTime { get; set; } 
        
        [JsonIgnore]
        [Column("IsDeleted")]
        public bool IsDeleted { get; set; } = false;

        [NotMapped]
        public long LoginUserId { get; set; }

        [JsonIgnore]
        [ForeignKey("TemplateId")]
        public virtual AM_Template Template { get; set; }

        [JsonIgnore]
        [ForeignKey("Standard_Id")]
        public virtual AM_Standard Standard { get; set; }
    
      // Uncomment and keep this (remove JsonIgnore if you want it in response)
        [JsonIgnore]
        [NotMapped]
        public List<AM_Metric> Metrics { get; set; } = new List<AM_Metric>();


    }


    
}