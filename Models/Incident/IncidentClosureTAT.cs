using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentClosureTAT")]
    public class IncidentClosureTAT
    {
        [Key]
        public int IncidentClosureTATId { get; set; } // Primary Key (auto-increment)
        public Nullable<long> FacilityId { get; set; } // NOT NULL
        public string SLAPriority { get; set; } // NOT NULL, max length 100
        public int MenuId { get; set; } // NOT NULL
        public int ClosureTATDays { get; set; } // NOT NULL
        public string TATCalculationType { get; set; } // NOT NULL, max length 30
        public string? WorkingDaysList { get; set; } // Nullable, max length 300
        public long CreatedBy { get; set; } // NOT NULL
        public DateTime CreatedDate { get; set; } // NOT NULL
        public long? ModifiedBy { get; set; } // Nullable
        public DateTime? ModifiedDate { get; set; } // Nullable
        public bool IsDelete { get; set; } // NOT NULL

        [NotMapped]
        public string CreatedByName { get; set; }
        [NotMapped]
        public string ModifiedByName { get; set; }
        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int PageMenuId { get; set; }

        public IncidentClosureTAT Clone()
        {
            return (IncidentClosureTAT)this.MemberwiseClone();
        }

    }
}
