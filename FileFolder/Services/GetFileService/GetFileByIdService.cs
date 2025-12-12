using businessKyrsBack.Database;
using businessKyrsBack.Endpoints;
using businessKyrsBack.Translation.Entity;
using Microsoft.EntityFrameworkCore;

namespace businessKyrsBack.FileFolder.Services.GetFileService
{
    public class GetFileByIdService : GetFileService
    {
        public GetFileByIdService(IWebHostEnvironment environment, ApplicationDbContext context) : base(environment, context)
        {
        }

        public override async Task<string> GetPath(string url, LanguageEnum? language)
        {
            var file = await _context.Files.FirstOrDefaultAsync(x => x.Id == url && x.Language == language);
            if (file == null) return String.Empty;
            return file.FileName;
        }

        public override FileNameEnum FileNameType => FileNameEnum.Id;
    }
}
