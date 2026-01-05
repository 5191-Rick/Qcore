namespace QCore.QM.DTO.Identity
{
    public sealed class ChangePasswordDto
    {
        /// <summary>
        /// The user's previous password.
        /// </summary>
        public required string OldPassword { get; init; }

        /// <summary>
        /// The user's new password.
        /// </summary>
        public required string NewPassword { get; init; }

    }
}
