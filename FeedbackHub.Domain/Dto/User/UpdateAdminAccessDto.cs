namespace FeedbackHub.Domain.Dto.User
{
    public class UpdateAdminAccessDto
    {
        public int UserId { get; set; }
        public bool CanViewAllTickets { get; set; }
        public List<AdminUserApplicationAccessDto> Accesses { get; set; } = new();
    }
}
