namespace QCore.QM.DTO.Identity
{
    public sealed class EditUserRequestDto
    {
        /// <summary>
        /// The user's user name used to login.
        /// </summary>
        public required string UserName { get; init; }

        /// <summary>
        /// The user guid to edit info
        /// </summary>
        public required Guid Guid { get; init; }
    }
}
