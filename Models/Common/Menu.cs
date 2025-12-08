using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Common
{
    [Table("tbl_Menu")]
    public class Menu
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MenuId { get; set; }
        public string MenuName { get; set; }
        public Nullable<int> MenuIcon { get; set; }
        public Nullable<int> ParentMenuId { get; set; }
        public Nullable<int> MenuLevel { get; set; }
        public string MenuOrder { get; set; }
        public string MenuLink { get; set; }
        public string SubPageLinks { get; set; }
        public Nullable<long> CreatedBy { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
        public Nullable<bool> IsDelete { get; set; }
        public Nullable<bool> IsDeployed { get; set; }
        public Nullable<int> ModuleId { get; set; }
        public string TranslationId { get; set; }
        public string ArabicLabel { get; set; }
        public string DependentMenuIds { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }

        [NotMapped]
        public int PageModuleId { get; set; }

        [NotMapped]
        public int PageMenuId { get; set; }

        [NotMapped]
        public long HeaderFacilityId { get; set; }


        public Menu Clone()
        {
            return (Menu)this.MemberwiseClone();
        }
    }

    public class MenuListParams
    {
        //Given below params are default which must come with values
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public int PageModuleId { get; set; }
        public int PageMenuId { get; set; }
        public long HeaderFacilityId { get; set; }
    }

    public class UserMenu
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MenuId { get; set; }
        public string MenuName { get; set; }
        public Nullable<int> ParentMenuId { get; set; }
        public string MenuLink { get; set; }
        public string MenuOrder { get; set; }
        public string TranslationId { get; set; }
        [NotMapped]
        public string FieldEnglishLabel { get; set; }
        [NotMapped]
        public string FieldArabicLabel { get; set; }
        public Nullable<int> ModuleId { get; set; }
        public Nullable<bool> IsView { get; set; }
    }
}
