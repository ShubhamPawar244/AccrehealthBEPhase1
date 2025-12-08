using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace WebAPI.Models.Common
{
    [Table("tbl_MM_PageUtilities")]
    public class PageUtility
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long PageUtilityId { get; set; } // Primary Key
        public int? ModuleId { get; set; } // Nullable int
        public int? MenuId { get; set; } // Nullable int
        [MaxLength(150)]
        public string SubPage { get; set; } // NVARCHAR(150), Nullable
        [MaxLength(150)]
        public string ScreenSection { get; set; } // NVARCHAR(150), Nullable
        public long FieldLabelId { get; set; } // Non-nullable bigint
        public bool? IsShow { get; set; } // Nullable bit
        public bool? IsMandatory { get; set; } // Nullable bit
        public bool? DisableShowAccess { get; set; } // Nullable bit
        public bool? DisableMandatoryAccess { get; set; } // Nullable bit
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? OrderSequence { get; set; } // Nullable decimal(18, 2)
        public long? CreatedBy { get; set; } // Nullable bigint
        public DateTime? CreatedDate { get; set; } // Nullable datetime
        public long? ModifiedBy { get; set; } // Nullable bigint
        public DateTime? ModifiedDate { get; set; } // Nullable datetime
        public bool? IsDelete { get; set; } // Nullable bit
        [MaxLength(200)]
        public string FieldId { get; set; } // NVARCHAR(200), Nullable
        public string RegionCode { get; set; } // varchar(20), Nullable

        [NotMapped]
        public long LoginUserId { get; set; }

        [NotMapped]
        public int PageModuleId { get; set; }

        [NotMapped]
        public int PageMenuId { get; set; }

        [NotMapped]
        public long HeaderFacilityId { get; set; }

        public PageUtility Clone()
        {
            return (PageUtility)this.MemberwiseClone();
        }
    }

    public class PageUtilityListParams
    {
        //Given below params are default which must come with values
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public string SubPage { get; set; }
        public int PageModuleId { get; set; }
        public int PageMenuId { get; set; }
        public long HeaderFacilityId { get; set; }
        public string RegionCode { get; set; }
    }
}
