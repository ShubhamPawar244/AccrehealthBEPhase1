using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Logical;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_Designation_staging")]
    public class DesignationStaging
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long StagingId { get; set; }

        [Required]
        public Guid GUID { get; set; }

        [StringLength(100)]
        public string DesignationName { get; set; }

        public long? FacilityId { get; set; }

        public int? DepartmentId { get; set; }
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
        public string DepartmentName { get; set; }
        public string ErrorMessage { get; set; }

        public long? NoOfRecords { get; set; }

        public long? NoOfErrorRecords { get; set; }
        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
