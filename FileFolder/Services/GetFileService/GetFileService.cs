using businessKyrsBack.Database;
using businessKyrsBack.Endpoints;
using businessKyrsBack.Translation.Entity;
using Microsoft.AspNetCore.StaticFiles;

namespace businessKyrsBack.FileFolder.Services.GetFileService
{
    public enum FileNameEnum
    {
        Url,
        Id
    }
    public abstract class GetFileService : IGetFileService
    {
        protected readonly IWebHostEnvironment _environment;
        protected readonly ApplicationDbContext _context;
        public GetFileService(IWebHostEnvironment environment, ApplicationDbContext context)
        {
            _environment = environment;
            _context = context;
        }
        public virtual FileNameEnum FileNameType { get; }
        public virtual async Task<string> GetPath(string url, LanguageEnum? language = null)
        {
            return Path.Combine(_environment.WebRootPath, url);
        }

        public virtual async Task<string> GetContentType(string url)
        {
            var contentTypeProvider = new FileExtensionContentTypeProvider();
            if (!contentTypeProvider.TryGetContentType(url, out var contentType))
                contentType = "application/octet-stream"; // Fallback content type
            return contentType;
        }
        public virtual async Task<FileNameResponse> GetFile(string url, LanguageEnum? language)
        {
            var path = await GetPath(url, language);
            var file = new FileNameResponse()
            {
                Url = path,
                ContentType = await GetContentType(url),
                Name = path,
            };
            return file;
        }
    }
}
