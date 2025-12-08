using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.MainMaster;

namespace WebAPI.Models.Common
{
    [Table("tbl_MM_User")]
    public class HomePageList
    {
        [Key]
        public long UserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public int LoginUserId { get; set; }
        public Nullable<bool> IsShowPendingHomeDashboard { get; set; }
    }

    public class HomePageDashboardParam
    {
        public int ModuleId { get; set; }
        public int HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public string RoleIds { get; set; }
    }
}