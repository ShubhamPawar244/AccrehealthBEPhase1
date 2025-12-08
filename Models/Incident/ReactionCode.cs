using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace WebAPI.Models.Incident
{

    [Table("tbl_IM_ReactionCode")]
    public class IM_ReactionCode
    {
        [Key]
        public int ReactionId { get; set; }
        public string ReactionCode { get; set; }
        public string ReactionName { get; set; }
        public bool IsDelete { get; set; }
    }
}
