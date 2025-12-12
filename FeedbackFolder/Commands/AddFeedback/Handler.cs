using businessKyrsBack.Database;
using businessKyrsBack.Endpoints;
using businessKyrsBack.FeedbackFolder.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace businessKyrsBack.FeedbackFolder.Commands.AddFeedback
{
    public record CreateFeedbackRequest([FromBody] CreateFeedbackBody Body)
    : IHttpRequest<EmptyValue>;

    public record CreateFeedbackBody(string Name, string Email, string Message);
    public class Handler : IRequestHandler<CreateFeedbackRequest, Response<EmptyValue>>
    {
        private readonly ApplicationDbContext _context;

        public Handler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Response<EmptyValue>> Handle(CreateFeedbackRequest request, CancellationToken cancellationToken)
        {
            var feedback = new Feedback
            {
                Name = request.Body.Name,
                Email = request.Body.Email,
                Message = request.Body.Message
            };

            await _context.Feedbacks.AddAsync(feedback);
            await _context.SaveChangesAsync();

            return SuccessResponses.Ok();
        }
    }
}
