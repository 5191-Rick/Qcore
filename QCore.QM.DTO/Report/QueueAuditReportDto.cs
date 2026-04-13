namespace QCore.QM.DTO.QueueReportByServiceServingTimeDto
{
    public class QueueReportAuditReportInput
    {
        public required DateOnly StartDate {  get; set; }
        public required DateOnly EndDate {  get; set; }
    }

    public class QueueAuditReportDto
    {
        public void FillReport(DateTime startingDate, DateTime endingDate, List<QueueAuditReportQueueDto> data)
        {
            List = data;

            StartDate = startingDate;
            EndDate = endingDate;
        }

        public List<QueueAuditReportQueueDto> List { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class QueueAuditReportQueueDto
    {
        public string QueueNumber { get; set; } = null!;
        //public string Remarks { get; set; } = null!;
        public List<QueueAuditReportQueueJourneyDto> Journeys { get; set; } = null!;
    }

    public class QueueAuditReportQueueJourneyDto
    {
        public string Action { get; set; } = null!;
        public DateTime Timestamp { get; set; } 
        public string Status { get; set; } = null!;
        public string Service { get; set; } = null!;
        public string User { get; set; } = null!;
        public string ServicePoint { get; set; } = null!;
    }
}
