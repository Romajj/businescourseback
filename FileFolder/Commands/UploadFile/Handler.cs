using businessKyrsBack.Endpoints;
using businessKyrsBack.FileFolder.Services;
using MediatR;

namespace businessKyrsBack.FileFolder.Commands.UploadFile
{
    public record UploadFileRequest(IFormFile File, string path) : IHttpRequest<EmptyValue>;

    public class Handler : IRequestHandler<UploadFileRequest, Response<EmptyValue>>
    {
        private IWebHostEnvironment _environment;
        private FileService _fileService;

        public Handler(IWebHostEnvironment environment, FileService fileService)
        {
            _environment = environment;
            _fileService = fileService;
        }

        public async Task<Response<EmptyValue>> Handle(
            UploadFileRequest request,
            CancellationToken cancellationToken
        )
        {
            var path = _fileService.CreatePath(request.path);

            var filePath = Path.Combine(path, request.File.FileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
                await request.File.CopyToAsync(stream);

            return SuccessResponses.Ok();
        }
    }
}
