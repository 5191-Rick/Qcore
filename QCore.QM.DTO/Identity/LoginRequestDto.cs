namespace QCore.QM.DTO.Identity
{
    public class LoginRequestDto
    {
        /// <summary>
        /// The user's user name.
        /// </summary>
        public required string UserName { get; init; }

        /// <summary>
        /// The user's password.
        /// </summary>
        public required string Password { get; init; }

    }
}
