using businessKyrsBack.Database.Entities;
using businessKyrsBack.Translation.Entity;

namespace businessKyrsBack.CourseFolder.Entities;

public class Module : BaseEntity
{
    public List<QuestionTest> QuestionTests { get; set; } = [];
    public List<QuestionFree> QuestionFrees { get; set; } = [];
    public string VideoNameKey { get; set; } = Guid.NewGuid().ToString();
    public string[] FileNamesKeys { get; set; } = [];
    public string TitleKey { get; set; } = Guid.NewGuid().ToString();
    public string ShortDescriptionKey { get; set; } = Guid.NewGuid().ToString();
    public string LongDescriptionKey { get; set; } = Guid.NewGuid().ToString();
    public string[] ShortDescriptionListItemKeys { get; set; } = [];
    public string CourseId { get; set; }
    public Course Course { get; set; }
}
