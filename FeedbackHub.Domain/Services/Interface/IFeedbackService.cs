using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Dto.Feedback;

namespace FeedbackHub.Domain.Services.Interface
{
    public interface IFeedbackService
    {
        /// <summary>Raises a ticket and returns its id.</summary>
        Task<int> SaveAsync(GenericDto<SaveFeedbackDto> dto);
        /// <summary>Raises a ticket on behalf of a client user and returns its id. For admins who may see that client's tickets.</summary>
        Task<int> SaveForClientAsync(GenericDto<SaveClientFeedbackDto> dto);
        /// <summary>Whom the admin can raise tickets for.</summary>
        Task<List<TicketRaiserDto>> GetRaisersAsync(int userId);
        Task UpdateAsync(GenericDto<FeedbackUpdateDto> dto);

        Task<PaginatedDataResponseDto<FeedbackBasicDetailDto>> GetAsync<TFilterDto>(GenericDto<TFilterDto> request) where TFilterDto: FeedbackFilterDto;

        /// <summary>Tickets matching a typed search. Clients search within the selected application.</summary>
        Task<PaginatedDataResponseDto<FeedbackBasicDetailDto>> SearchAsync(GenericDto<TicketSearchDto> request);

        /// <summary>The client user's own tickets, in any application, that wait for their reply or confirmation. The longest waiting come first.</summary>
        Task<PaginatedDataResponseDto<TicketToAnswerDto>> GetNeedsAttentionAsync(int userId);

        /// <summary>Tickets the user can see in the application with a title like the given one. The best matches come first.</summary>
        Task<List<FeedbackBasicDetailDto>> GetSimilarAsync(string? title, int? applicationId, int userId);

        Task<FeedbackDetailDto> GetByIdAsync(int id, int userId);
        Task<FeedbackBasicDetailDto> GetByTicketIdAsync(int ticketId, int userId);

        /// <summary>Active admins who can be assigned: to the given ticket, or to any ticket when none is given.</summary>
        Task<List<GenericDropdownDto<int, string>>> GetAssigneeOptionsAsync(int? feedbackId, int userId);

        Task AddCommentAsync(GenericDto<AddFeedbackCommentDto> dto);
        Task<List<BoardFeedbackDto>> GetBoardFeedbacksAsync(GenericDto<BoardFeedbackFilterDto> dto);
        Task<List<BoardFeedbackDto>> GetBoardBacklogsAsync(GenericDto<BoardFeedbackFilterDto> dto);

        Task<List<FeedbackCommentDto>> GetCommentsAsync(int feedbackId, int userId);
        Task<List<FeedbackAttachmentDto>> GetAttachmentsAsync(int feedbackId, int userId);

        Task AddAttachmentsAsync(GenericDto<SaveFeedbackAttachmentDto> dto);
        Task<List<FeedbackCountResponseDto>> GetFeedbackCountAsync(GenericDto<FeedbackCountFilterDto> request);
        Task<FeedbackSummaryDto> GetSummaryAsync(GenericDto<FeedbackCountFilterDto> request);

        Task<List<FeedbackRevisionDto>> GetRevisionsAsync(int feedbackId, int userId);

        Task UpdateStatusAsync(GenericDto<FeedbackStatusUpdateDto> dto);

        /// <summary>For admins. Tickets that cannot be changed as asked are skipped and reported; the others are changed.</summary>
        Task<FeedbackBulkUpdateResultDto> BulkUpdateAsync(GenericDto<FeedbackBulkUpdateDto> dto);

        Task LinkFeedbackAsync(GenericDto<LinkFeedbackDto> dto);
        Task UnlinkFeedbackAsync(int linkId, int userId);

        Task<List<LinkedFeedbackDto>> GetLinkedFeedbacks(int feedbackId, int userId);
    }
}
