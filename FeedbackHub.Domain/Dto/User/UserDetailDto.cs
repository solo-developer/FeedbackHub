namespace FeedbackHub.Domain.Dto.User
{
    public class UserDetailDto
    {
        public int Id { get; set; }
        public required string Fullname { get; set; }
        public required string Email { get; set; }
        public int? ClientId { get; set; }
        public string? Client { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsClientDisabled { get; set; }

        /// <summary>False when the user, or the client they belong to, is disabled.</summary>
        public bool CanSignIn => !IsDeleted && !IsClientDisabled;
        public bool CanViewAllTickets { get; set; }
        public List<AdminUserApplicationAccessDto> Accesses { get; set; } = new();
        public List<ApplicationDto> Applications { get; set; } = new();
    }
}
