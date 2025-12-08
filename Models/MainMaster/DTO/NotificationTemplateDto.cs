using System;

namespace WebAPI.Models.MainMaster.DTO
{
    public class NotificationTemplateDto
    {
        public int TemplateId { get; set; }
        public int MailTaskId { get; set; }
        public int MenuId { get; set; }
        public string MailTask { get; set; }
        public string PageName { get; set; }
        public string Role { get; set; }
        public string Designation { get; set; }
        public string Staff { get; set; }
        public string Added_EditedBy { get; set; }
        public DateTime? Added_EditedDate { get; set; }

    }
}

