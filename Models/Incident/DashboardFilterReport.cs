using System;

namespace WebAPI.Models.Incident
{
    public class DashboardFilterReport
    {

        public long IncidentId { get; set; }
        public string IncidentNo { get; set; }
        public DateTime IncidentDateTime { get; set; }
        public string IncidentDetails { get; set; }
    }

    public class DayWiseIncidentViewModel : DashboardFilterReport
    {
        public string IncidentDay { get; set; }
        public DateTime ReportingDate { get; set; }
    }

    public class OccurrenceTimeViewModel : DashboardFilterReport
    {
        public string ReportingTime { get; set; }
    }

    public class ReportingTATViewModel : DashboardFilterReport
    {
        public int ReportingTAT { get; set; }
    }

}
