using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_Department_Staging")]
    public class DepartmentStaging
    {


        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long StagingId { get; set; }

        [Required]
        public Guid GUID { get; set; }

        [StringLength(100)]
        public string DepartmentName { get; set; }

        public long? FacilityId { get; set; }

        public int? LocationId { get; set; }
        public string Description { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        //public long? ModifiedBy { get; set; }

        //public DateTime? ModifiedDate { get; set; }

        public bool? IsDelete { get; set; }

        [StringLength(200)]
        public string FileName { get; set; }


        [NotMapped]
        public string FacilityCode { get; set; }


        [NotMapped]
        public string LocationName { get; set; }
        public string ErrorMessage { get; set; }

        public long? NoOfRecords { get; set; }

        public long? NoOfErrorRecords { get; set; }
        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

    }
}
