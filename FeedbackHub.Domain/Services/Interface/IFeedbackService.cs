using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Dto.Feedback;

namespace FeedbackHub.Domain.Services.Interface
{
    public interface IFeedbackService
    {
        Task SaveAsync(GenericDto<SaveFeedbackDto> dto);
        Task UpdateAsync(GenericDto<FeedbackUpdateDto> dto);

        Task<PaginatedDataResponseDto<FeedbackBasicDetailDto>> GetAsync<TFilterDto>(GenericDto<TFilterDto> request) where TFilterDto: FeedbackFilterDto;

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

        Task LinkFeedbackAsync(GenericDto<LinkFeedbackDto> dto);
        Task UnlinkFeedbackAsync(int linkId, int userId);

        Task<List<LinkedFeedbackDto>> GetLinkedFeedbacks(int feedbackId, int userId);
    }
}
