namespace FeedbackHub.Domain.Dto.Feedback
{
    public class AddFeedbackCommentDto
    {
        public int FeedbackId { get; set; }

        public string Comment { get; set; }
        public bool IsInternal { get; set; }
    }
}
