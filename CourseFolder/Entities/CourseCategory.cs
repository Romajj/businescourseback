using businessKyrsBack.Database.Entities;
using businessKyrsBack.Translation.Entity;

namespace businessKyrsBack.CourseFolder.Entities;

public class CourseCategory : BaseEntity
{
    public string NameKey { get; set; } = Guid.NewGuid().ToString();
    public List<Course> Courses { get; set; }
}
