namespace FeedbackHub.Domain.Dto.User
{
    public class RegistrationRequestSaveDto
    {
        /// <summary>Name or code, as typed. Whether it is known is not told, because anyone can send this.</summary>
        public string CompanyName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
    }
}
