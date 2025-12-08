using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.Common;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_LocationType")]
    public class MM_LocationType
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public long? FacilityId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool? IsDelete { get; set; }
        public string ScreenName { get; set; }
        public string FormData { get; set; }

        [NotMapped]
        public List<FormMetaData> FormBuilderData { get; set; }

        [NotMapped]
        public int ModuleId { get; set; }

        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public long HeaderFacilityId { get; set; }

        [NotMapped]
        public string FacilityName { get; set; }

        [NotMapped]
        public string AddedEditedBy { get; set; }

        [NotMapped]
        public DateTime? AddedEditedDate { get; set; }
        [NotMapped]
        public string FacilityIds { get; set; } // for capture multiple facility id in create


        public MM_LocationType Clone()
        {
            return (MM_LocationType)this.MemberwiseClone();
        }
    }

    public class LocationListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public int LocationId { get; set; }
        public string FacilityIds { get; set; }
    }

    public class ExcelUploadRequest
    {
        public long LoginUserId { get; set; }
        public long FacilityId { get; set; }
        public int MenuId { get; set; }
        public int ModuleId { get; set; }
        public IFormFile File { get; set; }
    }
}
