using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_EmployeeSubType")]
    public class MM_EmployeeSubType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EmployeeSubTypeId { get; set; }
        public string EmployeeSubType { get; set; }
        public long? FacilityId { get; set; }
        public long? CreatedBy { get; set; } // Nullable bigint
        public DateTime? CreatedDate { get; set; } // Nullable datetime
        public long? ModifiedBy { get; set; } // Nullable bigint
        public DateTime? ModifiedDate { get; set; } // Nullable datetime
        public bool? IsDelete { get; set; } // Nullable bit (boolean)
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
        public long HeaderFacilityId { get; set; }
        [NotMapped]
        public string FacilityIds { get; set; }

        public MM_EmployeeSubType Clone()
        {
            return (MM_EmployeeSubType)this.MemberwiseClone();
        }
    }

    public class EmployeeSubTypeListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public long HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public string Keyword { get; set; }
    }
}
