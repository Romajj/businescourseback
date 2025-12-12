using businessKyrsBack.Endpoints;
using businessKyrsBack.Translation.Entity;

namespace businessKyrsBack.FileFolder.Services.GetFileService
{
    public interface IGetFileService
    {
        public FileNameEnum FileNameType { get; }
        public Task<FileNameResponse> GetFile(string fileName, LanguageEnum? language);
    }
}
