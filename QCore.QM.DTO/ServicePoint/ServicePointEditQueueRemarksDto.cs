namespace QCore.QM.DTO.ServicePoint
{
    public class ServicePointEditQueueRemarksQueueDto
    {
        /// <summary>
        /// The GUID of the service point creating queue.
        /// </summary>
        public required Guid ServicePointGuid { get; set; }

        /// <summary>
        /// The GUID of queue to edit remarks in.
        /// </summary>
        public required Guid QueueGuid { get; set; }

        /// <summary>
        /// New Remarks associated with the queue.
        /// </summary>
        public required string Remarks { get; set; }
    }
}
