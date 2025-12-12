using businessKyrsBack.Endpoints;

namespace businessKyrsBack.FileFolder.Commands.UploadFile
{
    public class Register : IEndpoint
    {
        public void MapEndpoint(RouteGroupBuilder app)
        {
            app.MediatePost<UploadFileRequest, EmptyValue>("file/upload")
                .WithTags(EndpointTagEnum.Files);
        }
    }
}
