using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.AuditModule
{
    public class Category
    {
        [Table("am_MainCategory")]
        public class MainCategory
        {

            [Key]
            public int MainCategoryID { get; set; }
            public string Name { get; set; }
            public string TypeFlag { get; set; }
            public string Description { get; set; }
            public bool IsActive { get; set; }
            public DateTime CreatedDate { get; set; }
            public DateTime UpdatedDate { get; set; }
            public bool IsDeleted { get; set; } = false;
            public int? UpdatedBy { get; set; }
            public int? CreatedBy { get; set; }
            [NotMapped]
            public long LoginUserId { get; set; }
            [NotMapped]
            public int ModuleId { get; set; }

            [NotMapped]
            public int MenuId { get; set; }
            public MainCategory Clone()
            {
                return (MainCategory)this.MemberwiseClone();
            }

        }

        [Table("am_SubCategory")]
        public class SubCategory
        {
            [Key]

            public int SubCategoryID { get; set; }
            public int MainCategoryID { get; set; }
            public string Name { get; set; }
            public string TypeFlag { get; set; }
            public string Description { get; set; }
            public bool IsActive { get; set; }
            public DateTime CreatedDate { get; set; }
            public DateTime UpdatedDate { get; set; }
            public bool IsDeleted { get; set; } = false;
            public int? UpdatedBy { get; set; }
            public int? CreatedBy { get; set; }
            [NotMapped]
            public long LoginUserId { get; set; }
            [NotMapped]
            public int ModuleId { get; set; }

            [NotMapped]
            public int MenuId { get; set; }

            public SubCategory Clone()
            {
                return (SubCategory)this.MemberwiseClone();
            }


        }
    }
}
