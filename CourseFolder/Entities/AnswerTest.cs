using businessKyrsBack.Database.Entities;
using businessKyrsBack.Translation.Entity;

namespace businessKyrsBack.CourseFolder.Entities;

public class AnswerTest : BaseEntity
{
    public bool IsRight { get; set; }
    public string TextKey { get; set; } = Guid.NewGuid().ToString();
    public string QuestionTestId { get; set; }
    public QuestionTest QuestionTest { get; set; }
}
