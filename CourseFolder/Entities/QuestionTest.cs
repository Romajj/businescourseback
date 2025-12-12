using businessKyrsBack.Database.Entities;
using businessKyrsBack.Translation.Entity;

namespace businessKyrsBack.CourseFolder.Entities;

public class QuestionTest : BaseEntity
{
    public string QuestionKey { get; set; } = Guid.NewGuid().ToString();
    public List<AnswerTest> AnswerTests { get; set; } = [];
    public string ModuleId { get; set; }
    public Module Module { get; set; }
}
