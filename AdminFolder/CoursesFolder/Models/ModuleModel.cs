using businessKyrsBack.FileFolder.Models;

namespace businessKyrsBack.AdminFolder.CoursesFolder.Models;

public class BaseModel
{
    public string? Id { get; set; }
}

public class ModuleModel : BaseModel
{
    public string Title { get; set; }
    public string ShortDescription { get; set; }
    public string LongDescription { get; set; }
    public List<string> ShortDescriptionListItems { get; set; } = [];
    public FileModel Video { get; set; }
    public List<FileModel> Files { get; set; }
    public List<QuestionFreeModel> QuestionFrees { get; set; }
    public List<QuestionTestModel> QuestionTests { get; set; }
}

public class QuestionFreeModel : BaseModel
{
    public string Question { get; set; }
}

public class QuestionTestModel : BaseModel
{
    public string Question { get; set; }
    public List<AnswerTestModel> Answers { get; set; }
}

public class AnswerTestModel : BaseModel
{
    public string Text { get; set; }
    public bool IsRight { get; set; }
}
