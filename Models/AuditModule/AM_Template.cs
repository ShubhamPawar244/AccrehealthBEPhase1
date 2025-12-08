using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace WebAPI.Models.AuditModule
 
{
    [Table("tbl_Demo_Template", Schema = "Ahuser")]
        
    public class AM_Template
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Name { get; set; }

        public string Edition { get; set; }

        public string Type { get; set; }

        public int MainCategoryId { get; set; }

        public int? SubCategoryId { get; set; }
       
        public string AccreditationBody { get; set; }

        public string Version { get; set; }

        public long RequirementType { get; set; }

        public string Status { get; set; } = "Draft";

        public bool HasChapters { get; set; } = false;

        public bool HasStandards { get; set; } = false;

        public bool HasSections { get; set; } = false;

        public bool RequiresMetrics { get; set; } = false;
        
        [JsonIgnore]
        public long CreatedBy { get; set; }
        
        [JsonIgnore]
        public DateTime CreatedAt { get; set; } 
        
        [JsonIgnore]
        public long? UpdatedBy { get; set; }

        [JsonIgnore]
        public DateTime? UpdatedAt { get; set; } 

       
        public bool IsDeleted { get; set; } = false;

       
        public bool IsActive { get; set; } = true;
        
        
        [NotMapped]
        public long LoginUserId { get; set; }


       


       

        [JsonIgnore]
        public virtual ICollection<AM_Chapter> Chapters { get; set; } = new List<AM_Chapter>();

        [JsonIgnore]
        public virtual ICollection<AM_Section> Sections { get; set; } = new List<AM_Section>();
       
    }
}