using DocumentFormat.OpenXml.Presentation;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Common
{
    [Table("tbl_AzureADConfiguration")]
    public class AzureADConfiguration
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AzureADConfigurationId { get; set; }
        public int ADConfigurationId { get; set; }
        public int CompanyId { get; set; }
        public string TenantId { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
    }
}
