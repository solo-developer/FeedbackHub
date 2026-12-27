namespace FeedbackHub.Domain.Exceptions
{
    /// <summary>Someone else changed the same data first.</summary>
    public class ConflictException : CustomException
    {
        public ConflictException(string message = "Someone else changed this ticket in the meantime. Load the latest version and try again.") : base(message)
        {

        }
    }
}
