using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace FeedbackHub.Domain.Entities
{
    public class RegistrationRequest : BaseEntity
    {
        public const int MaxCompanyNameLength = 255;

        private readonly IBaseRepository<RegistrationRequest> _repo;
        protected RegistrationRequest() { }

        public RegistrationRequest(IBaseRepository<RegistrationRequest> repo, Email email, string companyName, string fullname)
        {
            if (string.IsNullOrWhiteSpace(companyName)) throw new InvalidValueException("Enter your company name or code.");
            if (companyName.Trim().Length > MaxCompanyNameLength) throw new InvalidValueException($"The company name is too long. Use at most {MaxCompanyNameLength} characters.");
            this.CompanyName = companyName.Trim();
            this.Email = email;
            this.FullName = fullname;
            this._repo = repo;
            if (this.IsDuplicate().GetAwaiter().GetResult()) throw new DuplicateItemException("Registration request is already submitted.");
        }
        /// <summary>What the person typed, so it need not match a client. Null on requests from when they chose from a list.</summary>
        public string? CompanyName { get;protected set; }
        /// <summary>Chosen by the admin who accepts the request. Every user's request has one.</summary>
        public int? ClientId { get;protected set; }
        public int? ConvertedUserId { get;protected set; }
        public string FullName { get;protected set; }
        public Email Email { get; protected set; }
        public DateTime RequestedAt { get;protected set; } = DateTime.Now;

        public bool IsDeclined { get;protected set; } = false;

        public string? ReasonForDeclination { get;protected set; }
        public DateTime? DateOfDeclination {  get;protected set; }
        public virtual Client? Client { get; set; }
        public virtual UserDetail User { get; set; }

        public void AcceptRegistration(UserDetail user, int clientId)
        {
            if (this.ConvertedUserId.HasValue) throw new InvalidStateTransitionException("The Registration request is already accepted.");
            this.ClientId = clientId;
            this.User = user;
            this.ConvertedUserId = user.Id;
        
        }

        public async Task<bool> IsDuplicate()
        {
            return await _repo.GetQueryableWithNoTracking().Where(a => a.Email.Equals(this.Email)).AnyAsync();
        }

        public void Decline(string reason)
        {
            this.IsDeclined = true;
            this.ReasonForDeclination = reason;
            this.DateOfDeclination = DateTime.Now;
        }

        public void UndoDeclination()
        {
            this.IsDeclined = false;
            this.ReasonForDeclination = string.Empty;
            this.DateOfDeclination = default;
        }
    }
}
