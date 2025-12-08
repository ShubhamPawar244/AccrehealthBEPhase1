using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_CategoryStaticFormBuilder")]
    public class CategoryStaticFormBuilder
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FormBuilderId { get; set; }
        public string FormBuilder { get; set; }
    }
}
