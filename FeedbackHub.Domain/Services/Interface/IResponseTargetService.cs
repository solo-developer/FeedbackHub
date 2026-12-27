using FeedbackHub.Domain.Dto;

namespace FeedbackHub.Domain.Services.Interface
{
    public interface IResponseTargetService
    {
        Task<ResponseTargetsDto> GetAsync();
        /// <summary>Applies to tickets raised, reopened or given another priority from now on.</summary>
        Task SaveAsync(ResponseTargetsDto targets);
    }
}
