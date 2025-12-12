using businessKyrsBack.Endpoints;

namespace businessKyrsBack.FileFolder.Queries.GetToken
{
    public class Register : IEndpoint
    {
        public void MapEndpoint(RouteGroupBuilder app)
        {
            app.MediateGet<GetTokenRequest, string>("file/token")
                .WithTags(EndpointTagEnum.Files)
                .AllowAnonymous();
        }
    }
}
