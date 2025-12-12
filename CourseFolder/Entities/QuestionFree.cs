using businessKyrsBack.Database.Entities;
using businessKyrsBack.Translation.Entity;

namespace businessKyrsBack.CourseFolder.Entities;

public class QuestionFree : BaseEntity
{
    public string QuestionKey { get; set; } = Guid.NewGuid().ToString();
    public string ModuleId { get; set; }
    public Module Module { get; set; }
}
