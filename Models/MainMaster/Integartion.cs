using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_V1V2IntegrationHeaderLog")]
    public class Integartion
    {
        [Key]
        public int IntegrationLogId { get; set; }
        public string? MasterRecord { get; set; } // Nullable
        public string FileName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int TotalRecord { get; set; }
        public int SuccessRecord { get; set; }
        public int FailedRecord { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; } = string.Empty;

        [NotMapped ]

        public DateTime LogDate { get; set; }

        [NotMapped]

        public string Master { get; set; }

        [NotMapped]
        public int RowNo { get; set; }

        [NotMapped]

        public string RecordInfo { get; set; }

        [NotMapped]

        public string ErrorDescription { get; set; }
       
    }
        public class IntegrationListParams
        {
            //Given below params are default which must come with values
            public int PageIndex { get; set; }
            public int PageSize { get; set; }
        public DateTime? LogDate { get; set; }
        public int HeaderFacility { get; set; }
            public long LoginUserId { get; set; }
            public int ModuleId { get; set; }
            public int MenuId { get; set; }
            public int IntegrationLogId { get; set; }

        }
    }

