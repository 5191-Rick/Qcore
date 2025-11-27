namespace QCore.QM.Dto
{
    public class KioskCreateQueueDto
    {
        /// <summary>
        /// The GUID of the service point creating queue.
        /// </summary>
        public required Guid KioskGuid { get; init; }

        /// <summary>
        /// The GUID of the service to create queue for.
        /// </summary>
        public required Guid ServiceGuid { get; init; }
    }

    public class EKioskCreateQueueDto
    {
        /// <summary>
        /// The GUID of the service to create queue for.
        /// </summary>
        public required Guid ServiceGuid { get; init; }
    }

    public class AndroidKioskCreateQueueDto
    {
        /// <summary>
        /// The GUID of the service to create queue for.
        /// </summary>
        public required Guid ServiceGuid { get; init; }
    }
}
