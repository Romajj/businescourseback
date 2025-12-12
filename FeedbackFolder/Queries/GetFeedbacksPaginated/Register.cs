using businessKyrsBack.Endpoints;
using businessKyrsBack.Extensions;
using businessKyrsBack.FeedbackFolder.Entities;

namespace businessKyrsBack.FeedbackFolder.Queries.GetFeedbacksPaginated
{
    public class Register : IEndpoint
    {
        public void MapEndpoint(RouteGroupBuilder app)
        {
            app.MediateGet<GetFeedbacksPaginated, PaginationModel<Feedback>>("admin/feedback")
                .WithTags(EndpointTagEnum.Feedback);
        }
    }
}
