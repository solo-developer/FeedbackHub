namespace FeedbackHub.Domain.Dto.Feedback
{
    /// <summary>How satisfied a client is with the way a ticket was handled.</summary>
    public class SatisfactionDto
    {
        public const int BestScore = 5;

        /// <summary>From 1, very poor, to 5, excellent.</summary>
        public int Score { get; set; }
        public string? Comment { get; set; }
    }
}
