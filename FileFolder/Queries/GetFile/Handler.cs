using businessKyrsBack.Database;
using businessKyrsBack.Endpoints;
using businessKyrsBack.FileFolder.Services.GetFileService;
using businessKyrsBack.Translation.Entity;
using businessKyrsBack.Translation.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace businessKyrsBack.FileFolder.Queries.GetFile;

public record GetFileByNameRequest([FromQuery] string Url, LanguageEnum? Language) : IHttpRequest<FileNameResponse>;

public class Handler : IRequestHandler<GetFileByNameRequest, Response<FileNameResponse>>
{
    private readonly GetFileServiceCollection _getFileServiceCollection;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public Handler(
        GetFileServiceCollection getFileServiceCollection,
        IWebHostEnvironment environment,
        ApplicationDbContext context,
        TranslationService translationService,
        IHttpContextAccessor httpContextAccessor
    )
    {
        _getFileServiceCollection = getFileServiceCollection;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Response<FileNameResponse>> Handle(
        GetFileByNameRequest request,
        CancellationToken cancellationToken
    )
    {
        var isId = Guid.TryParse(request.Url, out _);
        var getFileService = _getFileServiceCollection.GetService(
            isId ? FileNameEnum.Id : FileNameEnum.Url
        );

        var response = await getFileService.GetFile(request.Url, request.Language);
        _httpContextAccessor.HttpContext.Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");

        return SuccessResponses.FileName(response);
    }
}
