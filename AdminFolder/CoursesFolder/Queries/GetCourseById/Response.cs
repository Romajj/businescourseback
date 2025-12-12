namespace businessKyrsBack.AdminFolder.CoursesFolder.Queries.GetCourseById;

public class GetCourseByIdResponse
{
    public string Id { get; set; } = string.Empty;
    public double Price { get; set; }
    public string PreviewVideoName { get; set; } = string.Empty;
    public string PreviewImageName { get; set; } = string.Empty;
    public string[] PreviewImagesNameKeys { get; set; } = [];
    public string Certificate { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string CategoryId { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public List<ModuleModel> Modules { get; set; } = [];
    public int TotalMinutes { get; set; }
    public int StudentsCount { get; set; }
    public bool isDeleted { get; set; }
    public List<CourseAdvantageModel> Advantages { get; set; } = [];
    public List<CourseFormatModel> Formats { get; set; } = [];
}

public class CourseAdvantageModel
{
    public string Id { get; set; } = string.Empty;
    public string TitleKey { get; set; } = string.Empty;
    public string TextKey { get; set; } = string.Empty;
}

public class CourseFormatModel
{
    public string Id { get; set; } = string.Empty;
    public string TitleKey { get; set; } = string.Empty;
    public string DescriptionKey { get; set; } = string.Empty;
    public string ImageKey { get; set; } = string.Empty;
}

public class ModuleModel
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string VideoName { get; set; } = string.Empty;
    public string[]? FileNamesKeys { get; set; } = [];
    public List<QuestionTestModel> QuestionTests { get; set; } = [];
    public List<QuestionFreeModel> QuestionFrees { get; set; } = [];
    public string ShortDescriptionKey { get; set; } = string.Empty;
    public string LongDescriptionKey { get; set; } = string.Empty;
    public string[] ShortDescriptionListItemKeys { get; set; } = [];
}

public class QuestionTestModel
{
    public string Id { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public List<AnswerModel> Answers { get; set; } = [];
}

public class AnswerModel
{
    public string Id { get; set; } = string.Empty;
    public bool IsRight { get; set; }
    public string Text { get; set; } = string.Empty;
}

public class QuestionFreeModel
{
    public string Id { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
}
