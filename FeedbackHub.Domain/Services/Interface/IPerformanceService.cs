using FeedbackHub.Domain.Dto.Feedback;

namespace FeedbackHub.Domain.Services.Interface
{
    public interface IPerformanceService
    {
        /// <summary>For admins. Covers the tickets they may see.</summary>
        Task<PerformanceReportDto> GetAsync(int userId, PerformanceFilterDto filter);
    }
}
