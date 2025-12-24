namespace QCore.QM.DTO.Identity
{
    public sealed class RegisterRequestDto
    {
        /// <summary>
        /// The user's user name used to login.
        /// </summary>
        public required string UserName { get; init; }

        /// <summary>
        /// The user's name used to display in reports and the UI.
        /// </summary>
        public required string DisplayName { get; init; }

        /// <summary>
        /// The user's password.
        /// </summary>
        public required string Password { get; init; }

        /// <summary>
        /// The user is SuperAdmin, having access to all modules regardless of mapped permissions
        /// </summary>
        public required bool IsSuperAdmin { get; init; }

        /// <summary>
        /// The user's permissions to modules.
        /// </summary>
        public List<int> MappedModulesIdList { get; set; } = null!;
    }
}
