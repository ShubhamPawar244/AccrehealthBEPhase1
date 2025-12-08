using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentSearchDataAccess")]
    public class IncidentSearchDataAccess
    {
        [Key]
        public int IncidentSearchDataId { get; set; }
        public string UserAccessType { get; set; }
        public Nullable<long> FacilityId { get; set; }
        public Nullable<int> DesignationId { get; set; }
        public Nullable<long> UserId { get; set; }
        public string ListingRights { get; set; }
        public string DetailRights { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]
        public string CreatedByName { get; set; }
        [NotMapped]
        public string ModifiedByName { get; set; }
        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }
        public IncidentSearchDataAccess Clone()
        {
            return (IncidentSearchDataAccess)this.MemberwiseClone();
        }
    }
}
