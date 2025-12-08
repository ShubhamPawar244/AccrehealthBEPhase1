using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_DepartmentGroup")]
    public class DepartmentGroup
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DepartmentGroupId { get; set; }
        public string DepartmentGroupName { get; set; }
        public long? FacilityId { get; set; }
        public string DepartmentIds { get; set; }
        public long? CreatedBy { get; set; } // Nullable bigint
        public DateTime? CreatedDate { get; set; } // Nullable datetime
        public long? ModifiedBy { get; set; } // Nullable bigint
        public DateTime? ModifiedDate { get; set; } // Nullable datetime
        public bool? IsDelete { get; set; } // Nullable bit (boolean)

        [NotMapped]
        public int ModuleId { get; set; }

        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }

        [NotMapped]
        public string FacilityName { get; set; }

        [NotMapped]
        public string DepartmentNames { get; set; }

        [NotMapped]
        public string AddedEditedBy { get; set; }

        [NotMapped]
        public DateTime? AddedEditedDate { get; set; }

        [NotMapped]
        public long HeaderFacility { get; set; }

        public DepartmentGroup Clone()
        {
            return (DepartmentGroup)this.MemberwiseClone();
        }
    }

    public class DepartmentGroupListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public string FacilityIds { get; set; }
        public string Keyword { get; set; }
    }
}
