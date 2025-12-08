using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.MainMaster;

namespace WebAPI.Models.Common
{
    [Table("tbl_GroupConfig")]
    public class GroupConfig
    {
        [Key] 
        public int GroupId { get; set; }
        public string GroupLogo { get; set; }
        public Nullable<bool> IsGroupwiseMailConfig { get; set; }
        public string MailType { get; set; }
        public string MailHost { get; set; }
        public Nullable<int> MailPortNumber { get; set; }
        public Nullable<bool> EnableSSL { get; set; }
        public Nullable<bool> EnableTLS { get; set; }
        public string TenantID { get; set; }
        public string ClientID { get; set; }
        public string ClientSecret { get; set; }
        public string HeaderSkinColor { get; set; }
        public string SidebarSkinColor { get; set; }
        public Nullable<bool> IsGroupwiseMaster { get; set; }
        public string HostedURL { get; set; }
        public string HostedserverPath { get; set; }
        public Nullable<int> SessionIdleTimeInMinutes { get; set; }
        public Nullable<bool> IsEnableStaffDemographic { get; set; }
        public Nullable<bool> IsSameEmail { get; set; }
        public Nullable<long> CreatedBy { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
        public Nullable<bool> IsDelete { get; set; }
        public string ScreenName { get; set; }
        public Nullable<bool> HomePagePendingTile { get; set; }


        [NotMapped]
        public int ModuleId { get; set; }

        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public int LoginUserId { get; set; }
        [NotMapped]
        public List<GroupConfigMasterGrouping> GroupwiseMaster { get; set; }

        public GroupConfig Clone()
        {
            return (GroupConfig)this.MemberwiseClone();
        }
    }
    public class GroupConfigListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }

        public int? GroupId { get; set; } 
        public string GroupLogo { get; set; }


    }
}
