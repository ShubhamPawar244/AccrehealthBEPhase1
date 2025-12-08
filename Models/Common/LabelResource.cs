using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Common
{
    [Table("tbl_MM_LabelResources")]
    public class LabelResource
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long FieldLabelId { get; set; }
        public int? ModuleId { get; set; }
        public int? MenuId { get; set; }
        public string TranslationId { get; set; }
        public string FieldDefaultLabel { get; set; }
        public string FieldEnglishLabel { get; set; }
        public string FieldArabicLabel { get; set; }
        public long? CreatedBy { get; set; } // Nullable bigint
        public DateTime? CreatedDate { get; set; } // Nullable datetime
        public long? ModifiedBy { get; set; } // Nullable bigint
        public DateTime? ModifiedDate { get; set; } // Nullable datetime
        public bool? IsDelete { get; set; }
        public string RegionCode { get; set; }// Nullable varchar
        public string TableColumnMapping { get; set; }// Nullable varchar
        public bool? IsCustomReportApplicable { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }

        [NotMapped]
        public long PageMenuId { get; set; }

        [NotMapped]
        public long PageModuleId { get; set; }

        [NotMapped]
        public long HeaderFacilityId { get; set; }

        public LabelResource Clone()
        {
            return (LabelResource)this.MemberwiseClone();
        }
    }

    public class LabelResourceListParams
    {
        //Given below params are default which must come with values
        public long LoginUserId { get; set; }
        public long FieldLabelId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public int PageModuleId { get; set; }
        public int PageMenuId { get; set; }
        public long HeaderFacilityId {  get; set; }
        public string RegionCode { get; set; }
    }
}
