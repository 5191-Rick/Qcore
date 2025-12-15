namespace QCore.QM.DTO.Identity
{
    public sealed class AdminChangePasswordDto
    {
        /// <summary>
        /// The user guid to edit info
        /// </summary>
        public required Guid Guid { get; init; }

        /// <summary>
        /// The user's new password.
        /// </summary>
        public required string NewPassword { get; init; }

    }
}
