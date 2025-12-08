using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_HomePageSetting_Organization")]
    public class MM_HomePageSetting_Organization
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long HPS_OrganizationId { get; set; }
        public int MenuId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]
        public int ModuleId { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
    }
    public class OrganizationMenuListParams
    {
        //Given below params are default which must come with values            
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
    }
}
