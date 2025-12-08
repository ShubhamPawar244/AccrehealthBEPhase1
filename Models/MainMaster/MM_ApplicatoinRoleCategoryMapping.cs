using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_ApplicationRoleCategoryMapping")]
    public class MM_ApplicatoinRoleCategoryMapping
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long RoleCategoryMappingId { get; set; }
        public string RoleId { get; set; }
        public int StaffCategoryId { get; set; }
        public int FacilityId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; } 
        public bool IsDelete { get; set; }

        [NotMapped]
        public int LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }
        [NotMapped]
        public string StaffCategoryName { get; set; }
        public MM_ApplicatoinRoleCategoryMapping Clone()
        {
            return (MM_ApplicatoinRoleCategoryMapping)this.MemberwiseClone();
        }
    }
}
