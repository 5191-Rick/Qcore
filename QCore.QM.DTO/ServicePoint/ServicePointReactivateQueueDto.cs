namespace QCore.QM.DTO.ServicePoint
{
    public class ServicePointReactivateQueueDto
    {
        /// <summary>
        /// The GUID of the service point.
        /// </summary>
        public required Guid ServicePointGuid { get; init; }

        /// <summary>
        /// The GUID of the queue to reactivate.
        /// </summary>
        public required Guid QueueGuid { get; init; }
    }
}
