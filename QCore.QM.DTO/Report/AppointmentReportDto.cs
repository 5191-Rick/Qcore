namespace QCore.QM.DTO.QueueReportByServiceServingTimeDto
{
    public class AppointmentReportInput
    {
        public required DateOnly StartDate {  get; set; }
        public required DateOnly EndDate {  get; set; }
        public List<Guid> ServiceList {  get; set; } = new List<Guid>();
        public string ContactFilter { get; set; } = null!;
    }

    public class AppointmentReportDto
    {
        public void FillReport(DateTime startingDate, DateTime endingDate, List<AppointmentReportAppointmentDto> data)
        {
            List = data;

            StartDate = startingDate;
            EndDate = endingDate;
        }

        public List<AppointmentReportAppointmentDto> List { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class AppointmentReportAppointmentDto
    {
        public string Contact { get; set; } = null!;
        public string ServiceName { get; set; } = null!;
        public DateTime CreatedTimestamp { get; set; }
        public DateTime Timeslot { get; set; }
        public bool IsCheckedIn { get; set; }
        public DateTime? CheckInTimestamp { get; set; }
        public bool IsCanceled { get; set; }
        public DateTime? CanceledTimestamp { get; set; }
        public string? QueueNumber { get; set; } = string.Empty;
    }
}
