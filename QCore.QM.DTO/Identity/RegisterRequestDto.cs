namespace QCore.QM.DTO.Identity
{
    public sealed class RegisterRequestDto
    {
        /// <summary>
        /// The user's user name used to login.
        /// </summary>
        public required string UserName { get; init; }

        /// <summary>
        /// The user's email address.
        /// </summary>
        public required string Email { get; init; }

        /// <summary>
        /// The user's password.
        /// </summary>
        public required string Password { get; init; }
    }
}
