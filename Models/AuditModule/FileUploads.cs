using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.AuditModule
{
    [Table("FileUploads")]
    public class FileUploads
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FileName { get; set; }

        [Required]
        public string ContentType { get; set; }

       // public string Name { get; set; }
        //public string Department { get; set; }

        [NotMapped]
        public DateTime UploadedDateTime { get; set; } = DateTime.UtcNow;

        public long Size { get; set; } = 0; //Default size 0    
        public byte[] Content { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        //public long UploadedBy { get; set; }
    }
}
