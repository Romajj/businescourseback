using businessKyrsBack.Database;
using businessKyrsBack.Endpoints;
using businessKyrsBack.Extensions;
using businessKyrsBack.FeedbackFolder.Entities;
using MediatR;

namespace businessKyrsBack.FeedbackFolder.Queries.GetFeedbacksPaginated
{
    public record GetFeedbacksPaginated
        : GetPaginatedRequest,
            IHttpRequestInterface<PaginationModel<Feedback>>;

    public class Handler
        : IRequestHandler<GetFeedbacksPaginated, Response<PaginationModel<Feedback>>>
    {
        private readonly ApplicationDbContext _context;

        public Handler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Response<PaginationModel<Feedback>>> Handle(
            GetFeedbacksPaginated request,
            CancellationToken cancellationToken
        )
        {
            var response = await _context.Feedbacks.GetPaginationResponse(
                request,
                cancellationToken
            );

            return SuccessResponses.Ok(response);
        }
    }
}
