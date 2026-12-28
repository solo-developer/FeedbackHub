using Ardalis.ApiEndpoints;
using FeedbackHub.Domain;
using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Repositories.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.FeedbackType
{
    [Authorize(Roles = Constants.ADMIN_ROLE)]
    public class UpdateEndpoint : EndpointBaseAsync.WithRequest<FeedbackTypeDto>.WithResult<IActionResult>
    {
        private readonly IBaseRepository<Domain.Entities.FeedbackType> _feedbackTypeRepo;

        public UpdateEndpoint(IBaseRepository<Domain.Entities.FeedbackType> feedbackTypeRepo)
        {
            _feedbackTypeRepo = feedbackTypeRepo;
        }

        [HttpPut("/feedback-type")]
        public override Task<IActionResult> HandleAsync([FromBody] FeedbackTypeDto request, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(async () =>
            {
                var feedbackType = await _feedbackTypeRepo.GetByIdAsync(request.Id);
                if (feedbackType == null || feedbackType.IsDeleted) throw new ItemNotFoundException("Feedback type not found");

                feedbackType.Update(request.Type, request.Color, request.DescriptionTemplate);
                await _feedbackTypeRepo.UpdateAsync(feedbackType, feedbackType.Id);

                return "Feedback Type saved successfully.";
            }, "Failed to save feedback type.");
        }
    }
}
