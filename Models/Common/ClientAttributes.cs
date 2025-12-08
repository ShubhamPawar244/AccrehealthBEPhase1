using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Common
{
    [Table("tbl_ClientAttributes")]
    public class ClientAttributes
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClientAttributesId { get; set; }
        public string ADIdentityProvider { get; set; }
        public string DisplayName { get; set; }
        public bool IsRequiredByClient { get; set; }
        public string AttributesName { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
    }
}
