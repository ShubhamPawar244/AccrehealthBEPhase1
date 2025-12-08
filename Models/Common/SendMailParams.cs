using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using Elastic.Clients.Elasticsearch.MachineLearning;
using WebAPI.Models.AuditModule;

namespace WebAPI.Models.Common
{
    public class SendMailParams
    {
        public long FacilityId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public int TemplateId { get; set; }
        public string MailSubject { get; set; }
        public List<ToUserList> ToUser { get; set; }
        public List<string> CCMailId { get; set; }
        public string ReferenceNo { get; set; }
        public string ReminderRemarks { get; set; }
        public int LoginUserId { get; set; }
        public string HTMLTemplate { get; set; }

        [NotMapped]
        public CalendarAttachment CalendarAttachment { get; set; }
    }

    public class ToUserList
    {
        public long ToUserId { get; set; }
        public string ToMailId { get; set; }
    }

    public class CalendarAttachment
    {
        public string FileName { get; set; }
        public byte[] Content { get; set; }
        public string ContentType { get; set; } = "text/calendar";
    }
}
