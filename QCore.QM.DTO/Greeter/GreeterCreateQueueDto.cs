namespace QCore.QM.DTO.ServicePoint
{
    public class GreeterCreateQueueDto
    {
        /// <summary>
        /// The GUID of the service to create queue for.
        /// </summary>
        public required Guid ServiceGuid { get; set; }

        /// <summary>
        /// Remarks associated with the queue for.
        /// </summary>
        public required string Remarks { get; set; }
    }
}
