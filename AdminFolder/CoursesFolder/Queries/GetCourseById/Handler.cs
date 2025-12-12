using businessKyrsBack.CourseFolder.Entities;
using businessKyrsBack.Database;
using businessKyrsBack.Endpoints;
using businessKyrsBack.Localization;
using businessKyrsBack.Translation.Entity;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace businessKyrsBack.AdminFolder.CoursesFolder.Queries.GetCourseById;

public record GetCourseByIdRequest(string Id, LanguageEnum Language)
    : IHttpRequest<GetCourseByIdResponse>;

public class Handler : IRequestHandler<GetCourseByIdRequest, Response<GetCourseByIdResponse>>
{
    private readonly ApplicationDbContext _context;
    private LanguageEnum _language;

    public Handler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Response<GetCourseByIdResponse>> Handle(
        GetCourseByIdRequest request,
        CancellationToken cancellationToken
    )
    {
        _language = request.Language;
        var course = await _context
            .Courses.Include(c => c.Category)
                    .Include(c => c.Advantages)
                    .Include(c => c.Formats)
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (course == null)
            return FailureResponses.NotFound<GetCourseByIdResponse>(LocalizationKeys.Course.NotFound);

        var modules = await _context
            .Modules.Include(x => x.QuestionTests)
            .ThenInclude(x => x.AnswerTests)
            .Include(x => x.QuestionFrees)
            .Where(x => x.CourseId == request.Id)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        var response = new GetCourseByIdResponse
        {
            Id = course.Id,
            Price = course.Price,
            PreviewImageName = course.PreviewImageNameKey,
            PreviewVideoName = course.PreviewVideoNameKey,
            PreviewImagesNameKeys = course.PreviewImagesNameKeys,
            Certificate = course.Certificate,
            Title = course.TitleKey,
            ShortDescription = course.ShortDescriptionKey,
            CategoryId = course.CategoryId ?? "",
            CategoryName = course.Category != null ? course.Category.NameKey : "",
            TotalMinutes = course.TotalMinutes,
            StudentsCount = course.StudentsCount,
            isDeleted = course.isDeleted,
            Advantages = course.Advantages.Select(a => new CourseAdvantageModel
            {
                Id = a.Id,
                TitleKey = a.TitleKey,
                TextKey = a.TextKey
            }).ToList(),
            Formats = course.Formats.Select(f => new CourseFormatModel
            {
                Id = f.Id,
                TitleKey = f.TitleKey,
                DescriptionKey = f.DescriptionKey,
                ImageKey = f.ImageKey
            }).ToList()
        };        response.Modules = modules.Select(module => new ModuleModel
        {
            Id = module.Id,
            Title = module.TitleKey,
            VideoName = module.VideoNameKey,
            FileNamesKeys = module.FileNamesKeys,
            QuestionTests = AddQuestionTests(module.QuestionTests),
            QuestionFrees = AddQuestionFree(module.QuestionFrees),
            ShortDescriptionKey = module.ShortDescriptionKey,
            LongDescriptionKey = module.LongDescriptionKey,
            ShortDescriptionListItemKeys = module.ShortDescriptionListItemKeys
        }).ToList();

        return SuccessResponses.Ok(response);
    }

    private List<QuestionTestModel> AddQuestionTests(List<QuestionTest> questionTests)
    {
        var response = questionTests.Select(qt => new QuestionTestModel
        {
            Id = qt.Id,
            Question = qt.QuestionKey,
            Answers = AddAnswers(qt.AnswerTests),
        }
        ).ToList();
            
        return response;
    }

    private List<AnswerModel> AddAnswers(List<AnswerTest> answerTests)
    {
        var response = answerTests.Select(at => new AnswerModel
            {
                Id = at.Id,
                IsRight = at.IsRight,
                Text = at.TextKey,
            }
        ).ToList();

        return response;
    }

    private List<QuestionFreeModel> AddQuestionFree(List<QuestionFree> questionFrees)
    {
        var response = questionFrees.Select(qf => new QuestionFreeModel
            {
                Id = qf.Id,
                Question = qf.QuestionKey,
            }
        ).ToList();

        return response;
    }
}
