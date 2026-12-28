using Ardalis.ApiEndpoints;
using FeedbackHub.Domain;
using FeedbackHub.Domain.Dto.Feedback;
using FeedbackHub.Domain.Services.Interface;
using FeedbackHub.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.Report
{
    [Authorize(Roles = Constants.ADMIN_ROLE)]
    public class GetPerformanceEndpoint : EndpointBaseAsync.WithRequest<PerformanceFilterDto>.WithResult<IActionResult>
    {
        private readonly IPerformanceService _performanceService;
        private readonly IUserContext _userContext;

        public GetPerformanceEndpoint(IPerformanceService performanceService, IUserContext userContext)
        {
            _performanceService = performanceService;
            _userContext = userContext;
        }

        [HttpGet("/reports/performance")]
        public override Task<IActionResult> HandleAsync([FromQuery] PerformanceFilterDto request, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(
                async () => await _performanceService.GetAsync(_userContext.UserId.GetValueOrDefault(), request),
                "Failed to get the performance report");
        }
    }
}
