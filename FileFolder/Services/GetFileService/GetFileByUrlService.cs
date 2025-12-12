using businessKyrsBack.Database;

namespace businessKyrsBack.FileFolder.Services.GetFileService
{
    public class GetFileByUrlService : GetFileService
    {
        public GetFileByUrlService(IWebHostEnvironment environment, ApplicationDbContext context) : base(environment, context)
        {
        }
        public override FileNameEnum FileNameType => FileNameEnum.Url;

    }
}
