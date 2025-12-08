using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_ReportGenerator")]
    public class ReportGenerator
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReportGeneratorId { get; set; }
        public long? FacilityId { get; set; }
        public int? ModuleId { get; set; }
        public int? MenuId { get; set; }
        public string Frequency { get; set; }
        public int? ReportingDate { get; set; }
        public string NotifyUsers { get; set; }
        public long? CreatedBy { get; set; } // Nullable bigint
        public DateTime? CreatedDate { get; set; } // Nullable datetime
        public long? ModifiedBy { get; set; } // Nullable bigint
        public DateTime? ModifiedDate { get; set; } // Nullable datetime
        public bool? IsDelete { get; set; } // Nullable bit (boolean)
        public long? UserFacilityId { get; set; }

        [NotMapped]
        public int PageModuleId { get; set; }

        [NotMapped]
        public int PageMenuId { get; set; }
        [NotMapped]
        public long LoginUserId { get; set; }

        [NotMapped]
        public string FacilityName { get; set; }

        [NotMapped]
        public string AddedEditedBy { get; set; }

        [NotMapped]
        public DateTime? AddedEditedDate { get; set; }

        [NotMapped]
        public string ModuleName { get; set; }

        [NotMapped]
        public string MenuName { get; set; }

        public ReportGenerator Clone()
        {
            return (ReportGenerator)this.MemberwiseClone();
        }
    }

    public class ReportGeneratorListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
    }
}
