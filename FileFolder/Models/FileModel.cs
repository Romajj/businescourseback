namespace businessKyrsBack.FileFolder.Models;

public enum FileStatusEnum
{
    Created,
    Updated,
    Deleted
}
public class FileModel
{
    public string? Base64 { get; set; }
    public string Name { get; set; }
    public FileStatusEnum? FileStatus { get; set; }
}
