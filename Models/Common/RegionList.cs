using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Common
{
    [Table("tbl_RegionList")]
    public class RegionList
    {
        [Key]
        public int RegionId { get;set;}
        public string RegionName { get;set;}
        public string RegionCode { get; set; }
        public bool IsDelete { get;set;}
    }
}
