using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_ChangePasswordLog")]
    public class ChangePasswordLog
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ChangePasswordId { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
        public long? ChangedBy { get; set; }
        public DateTime? ChangedDate { get; set; }
        public long UserId {  get; set; }

        public ChangePasswordLog Clone()
        {
            return (ChangePasswordLog)this.MemberwiseClone();
        }
    }
}
