using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_Department")]
    public class DepartmentMaster
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public long? FacilityId { get; set; }
        public string Description { get; set; }
        public Nullable<long> HodId { get; set; }
        public int? LocationId { get; set; }
        public string InCharge { get; set; }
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
        public string HODName { get; set; }

        [NotMapped]
        public string InchargeName { get; set; }

        [NotMapped]
        public string LocationType { get; set; }

        [NotMapped]
        public string AddedEditedBy { get; set; }

        [NotMapped]
        public DateTime? AddedEditedDate { get; set; }

        [NotMapped]
        public string FacilityCode { get; set; }

        [NotMapped]
        public string LocationName { get; set; }

        public DepartmentMaster Clone()
        {
            return (DepartmentMaster)this.MemberwiseClone();
        }
    }

    public class DepartmentListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public int DepartmentId { get; set; }
        public int LocationId { get; set; }
        public long HODId { get; set; }
        public string FacilityIds { get; set; }
    }
}
