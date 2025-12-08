using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
using WebAPI.Models.Common;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_Designation")]
    public class DesignationMaster
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DesignationId { get; set; } // Primary Key

        public long? FacilityId { get; set; } // Nullable bigint

        public int? DepartmentId { get; set; } // Nullable int

        [MaxLength(80)]
        public string DesignationName { get; set; } // VARCHAR(80), Nullable

        [MaxLength(200)]
        public string Description { get; set; } // VARCHAR(200), Nullable

        public long? CreatedBy { get; set; } // Nullable bigint

        public DateTime? CreatedDate { get; set; } // Nullable datetime

        public long? ModifiedBy { get; set; } // Nullable bigint

        public DateTime? ModifiedDate { get; set; } // Nullable datetime

        public bool? IsDelete { get; set; } // Nullable bit (boolean)
        public string ScreenName { get; set; }
        public string FormData { get; set; }

        [NotMapped]
        public List<FormMetaData> FormBuilderData { get; set; }

        [NotMapped]
        public int ModuleId { get; set; }

        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }

        [NotMapped]
        public string FacilityName { get; set; }

        [NotMapped]
        public string AddedEditedBy { get; set; }

        [NotMapped]
        public DateTime? AddedEditedDate { get; set; }

        [NotMapped]
        public string DepartmentName { get; set; }

        public DesignationMaster Clone()
        {
            return (DesignationMaster)this.MemberwiseClone();
        }
    }

    public class DesignationListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public int DesignationId { get; set; }
        public int DepartmentId { get; set; }
        public string FacilityIds { get; set; }
    }
}
