using businessKyrsBack.Endpoints;

namespace businessKyrsBack.FileFolder.Queries.GetFile;

public class Register : IEndpoint
{
    public void MapEndpoint(RouteGroupBuilder app)
    {
        app.MediateGet<GetFileByNameRequest, FileNameResponse>("file")
            .WithTags(EndpointTagEnum.Files)
            .AllowAnonymous();
    }
}
