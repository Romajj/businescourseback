using businessKyrsBack.Extensions;
using businessKyrsBack.FileFolder.Models;

namespace businessKyrsBack.FileFolder.Services;

public class FileService
{
    private IWebHostEnvironment _environment;
    protected virtual string _folderName { get; }

    public FileService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> ConvertBase64ToFileAndSave(FileModel file)
    {
        var uniqueFileName = $"{Guid.NewGuid()}_{file.Name}";
        var folderPath = CreatePath(_folderName);
        var fullPath = Path.Combine(folderPath, uniqueFileName);

        var splittedBase64 = file.Base64.Split(";base64,");
        await File.WriteAllBytesAsync(fullPath, Convert.FromBase64String(splittedBase64[1]));
        return Path.Combine(_folderName, uniqueFileName);
    }

    //CHECK BECAUSE USING NEW METHODS OF GETTING FILE
    public Task Delete(string fileName)
    {
        string file = Path.Combine(_environment.WebRootPath, fileName);

        if (!File.Exists(file))
            return Task.CompletedTask;

        File.Delete(file);
        return Task.CompletedTask;
    }

    public string CreatePath(string filePath)
    {
        var wwwrootPath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot");
        if (!Directory.Exists(wwwrootPath))
            Directory.CreateDirectory(wwwrootPath);

        string path = Path.Combine(_environment.WebRootPath ?? wwwrootPath, filePath);
        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);

        return path;
    }

    public async Task<string> CheckFile(string fileNameInDb, FileModel newFile)
    {
        if (newFile.FileStatus == FileStatusEnum.Created)
            return await ConvertBase64ToFileAndSave(newFile);

        if (newFile.FileStatus == FileStatusEnum.Updated)
        {
            await Delete(fileNameInDb);
            return await ConvertBase64ToFileAndSave(newFile);
        }

        if (newFile.FileStatus == FileStatusEnum.Deleted)
        {
            await Delete(fileNameInDb);
            return string.Empty;
        }

        return fileNameInDb;
    }

    public async Task<List<string>> CheckFiles(List<string> savedFiles, List<FileModel> files)
    {
        var resultFiles = new List<string>();

        foreach (var file in files)
        {
            var existingFile = string.Empty;
            if (savedFiles != null)
                existingFile = savedFiles.Find(f => f == file.Name);

            var filePath = await CheckFile(existingFile, file);
            if (!string.IsNullOrEmpty(filePath))
            {
                resultFiles.Add(filePath);
            }
        }
        return resultFiles;
    }
}
