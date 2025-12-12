using businessKyrsBack.FileFolder.Services;

namespace businessKyrsBack.CourseFolder.Services;

public class CourseFileService : FileService
{
    public CourseFileService(IWebHostEnvironment environment)
        : base(environment) { }

    protected override string _folderName => "Courses";
}
