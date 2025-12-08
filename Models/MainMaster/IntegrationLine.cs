using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_V1V2IntegrationDetailLog")]
    public class IntegartionLine
    {
        [Key]
        public int IntegrationDetailId { get; set; }

        public int? Log_H_Id { get; set; }

        public int RowNo { get; set; }

        public string RecordInfo { get; set; } = string.Empty;

        public string? ErrorDescription { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}

