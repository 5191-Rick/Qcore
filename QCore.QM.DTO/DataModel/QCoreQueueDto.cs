namespace QCore.QM.DTO.DataModel
{
    public class QCoreQueueDto
    {
        public Guid Guid { get; set; }

        public string QueueNumber { get; set; } = null!;
        public string Remarks { get; set; } = null!;

        public DateTime CreateTime { get; set; }

        public DateTime? ServingTime { get; set; }

        public DateTime? EndTime { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; } = null!;
        public string? ServicePointGuid { get; set; }

        public bool IsFromAppointment { get; set; }

        public string? ServicePointName { get; set; } = null!;
        public QCoreServiceCompactDto Service { get; set; } = null!;
        public int CurrentPosition { get; set; }
    }
}
