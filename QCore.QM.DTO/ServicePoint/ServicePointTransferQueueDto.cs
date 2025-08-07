namespace QCore.QM.DTO.ServicePoint
{
    public class ServicePointTransferQueueDto
    {
        /// <summary>
        /// The GUID of the service point.
        /// </summary>
        public required Guid ServicePointGuid { get; init; }

        /// <summary>
        /// The GUID of the service to create queue for.
        /// </summary>
        public required Guid ServiceGuid { get; init; }
    }
}
