using businessKyrsBack.Endpoints;

namespace businessKyrsBack.FeedbackFolder.Commands.AddFeedback
{
    public class Register : IEndpoint
    {
        public void MapEndpoint(RouteGroupBuilder app)
        {
            app.MediatePost<CreateFeedbackRequest, EmptyValue>("users/feedback")
                .WithTags(EndpointTagEnum.Feedback);
        }
    }
}
