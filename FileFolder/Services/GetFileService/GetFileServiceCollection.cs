
namespace businessKyrsBack.FileFolder.Services.GetFileService
{
    public class GetFileServiceCollection
    {
        private readonly IEnumerable<IGetFileService> _services;

        public GetFileServiceCollection(IEnumerable<IGetFileService> services)
        {
            _services = services;
        }

        public IGetFileService GetService(FileNameEnum type)
        {
            var service = _services.FirstOrDefault(x => x.FileNameType == type);

            return service;
        }
    }
}
