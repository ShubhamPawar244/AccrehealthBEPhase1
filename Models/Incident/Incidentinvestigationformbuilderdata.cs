using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models.Incident
{
    [Table("tbl_im_incidentinvestigationformbuilderdata")]
    public class Incidentinvestigationformbuilderdata
    {
        [Key]
        public int FormBuilderId { get; set; }
        public long IncidentInvestigationId { get; set; } // BIGINT in SQL
        public long IncidentId { get; set; }
        public string MainCategoryFormData { get; set; }
        public string MainCategoryFormValue { get; set; }
        public string SubCategoryFormData { get; set; }
        public string SubCategoryFormValue { get; set; }
        public string IncidentDetailFormData { get; set; }
        public string IncidentDetailFormValue { get; set; }
    }
}
