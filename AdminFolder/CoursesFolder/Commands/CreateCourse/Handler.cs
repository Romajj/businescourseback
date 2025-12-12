using businessKyrsBack.AdminFolder.CoursesFolder.Models;
using businessKyrsBack.CourseFolder.Entities;
using businessKyrsBack.Database;
using businessKyrsBack.Database.Entities;
using businessKyrsBack.Endpoints;
using businessKyrsBack.FileFolder.Models;
using businessKyrsBack.FileFolder.Services;
using businessKyrsBack.Translation.Entity;
using businessKyrsBack.Translation.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static businessKyrsBack.Translation.Models.TranslationModels;

namespace businessKyrsBack.AdminFolder.CoursesFolder.Commands.CreateCourse;

public record CreateCourseRequest([FromBody] CreateCourseBody Body) : IHttpRequest<EmptyValue>;

public record CreateCourseBody(
    string? Id,
    string Title,
    string ShortDescription,
    double Price,
    int TotalMinutes,
    string CategoryId,
    FileModel Video,
    FileModel Image,
    List<FileModel> PreviewImages,
    List<ModuleModel> Modules,
    List<CourseAdvantageModel> Advantages,
    List<CourseFormatModel> Formats,
    FileModel Certificate,
    LanguageEnum Language
);
public class CourseAdvantageModel : BaseModel
{
    public string Title { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
}

public class CourseFormatModel : BaseModel
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public FileModel Image { get; set; } = null!;
}
public class Handler : IRequestHandler<CreateCourseRequest, Response<EmptyValue>>
{
    private readonly ApplicationDbContext _context;
    private readonly TranslationService _translationService;
    private readonly FileService _fileService;

    public Handler(
        ApplicationDbContext context,
        TranslationService translationService,
        FileService fileService
    )
    {
        _context = context;
        _translationService = translationService;
        _fileService = fileService;
    }

    public async Task<Response<EmptyValue>> Handle(
        CreateCourseRequest request,
        CancellationToken cancellationToken
    )
    {
        var lang = request.Body.Language;

        var course = await _context
            .Courses.Include(c => c.Modules)
            .ThenInclude(m => m.QuestionFrees)
            .Include(c => c.Modules)
            .ThenInclude(m => m.QuestionTests)
            .ThenInclude(q => q.AnswerTests)
            .Include(c => c.Advantages)
            .Include(c => c.Formats)
            .FirstOrDefaultAsync(c => c.Id == request.Body.Id);

        if (course == null)
        {
            course = new Course();
            await _context.Courses.AddAsync(course);
        }

        var translations = await _context.Translations.ToListAsync();

        course.Price = request.Body.Price;
        course.TotalMinutes = request.Body.TotalMinutes;
        course.CategoryId = request.Body.CategoryId;

        var courseTranslations = new Dictionary<string, string>
        {
            [course.TitleKey] = request.Body.Title,
            [course.ShortDescriptionKey] = request.Body.ShortDescription,
        };

        var filesWithTranslations = new List<FileWithTranslation>()
        {
            new() { Key = course.PreviewImageNameKey, NewFile = request.Body.Image },
            new() { Key = course.PreviewVideoNameKey, NewFile = request.Body.Video },
        };

        course.PreviewImagesNameKeys = await _translationService.UpsertFiles(
            course.PreviewImagesNameKeys,
            request.Body.PreviewImages,
            lang
        ); course.Advantages = AddQuestionAnswer(
            course.Advantages,
            request.Body.Advantages ?? new List<CourseAdvantageModel>(),
            (entity, model) =>
            {
                courseTranslations[entity.TitleKey] = model.Title;
                courseTranslations[entity.TextKey] = model.Text;
            }
        );

        var updatedFormats = new List<CourseFormat>();
        foreach (var formatModel in request.Body.Formats ?? new List<CourseFormatModel>())
        {
            var formatEntity = course.Formats.FirstOrDefault(f => f.Id == formatModel.Id);
            if (formatEntity == null)
            {
                formatEntity = new CourseFormat
                {
                    CourseId = course.Id
                };
            }

            courseTranslations[formatEntity.TitleKey] = formatModel.Title;
            courseTranslations[formatEntity.DescriptionKey] = formatModel.Description;

            var formatImageKey = await _translationService.CheckFileWithTranslations(
                translations,
                formatEntity.ImageKey,
                formatModel.Image,
                lang
            );
            courseTranslations[formatEntity.ImageKey] = formatImageKey;

            updatedFormats.Add(formatEntity);
        }
        course.Formats = updatedFormats;

        course.Certificate = await _fileService.CheckFile(course.Certificate, request.Body.Certificate);

        var courseFileTranslations = await _translationService.CheckFilesWithTranslations(
            filesWithTranslations,
            lang,
            cancellationToken
        );
        courseTranslations = courseTranslations
            .Concat(courseFileTranslations)
            .ToDictionary(x => x.Key, x => x.Value);

        var moduleTranslations = new Dictionary<string, string>();
        foreach (var moduleModel in request.Body.Modules)
        {
            var moduleEntity = course.Modules.FirstOrDefault(m => m.Id == moduleModel.Id);
            if (moduleEntity == null)
            {
                moduleEntity = new Module { CourseId = course.Id };
                course.Modules.Add(moduleEntity);
            }
            moduleTranslations[moduleEntity.TitleKey] = moduleModel.Title;
            moduleTranslations[moduleEntity.ShortDescriptionKey] = moduleModel.ShortDescription;
            moduleTranslations[moduleEntity.LongDescriptionKey] = moduleModel.LongDescription;
            moduleEntity.ShortDescriptionListItemKeys = await _translationService.UpsertListTranslations(
                    moduleEntity.ShortDescriptionListItemKeys,
                    moduleModel.ShortDescriptionListItems,
                    lang,
                    moduleTranslations
                );
            var moduleVideo = await _translationService.CheckFileWithTranslations(
                translations,
                moduleEntity.VideoNameKey,
                moduleModel.Video,
                lang
            );
            moduleTranslations[moduleEntity.VideoNameKey] = moduleVideo;

            moduleEntity.FileNamesKeys = await _translationService.UpsertFiles(
                moduleEntity.FileNamesKeys,
                moduleModel.Files,
                lang
            );

            moduleEntity.QuestionFrees = AddQuestionAnswer(
                moduleEntity.QuestionFrees,
                moduleModel.QuestionFrees,
                (entity, qAModel) =>
                {
                    moduleTranslations[entity.QuestionKey] = qAModel.Question;
                }
            );

            moduleEntity.QuestionTests = AddQuestionAnswer(
                moduleEntity.QuestionTests,
                moduleModel.QuestionTests,
                (entity, qAModel) =>
                {
                    moduleTranslations[entity.QuestionKey] = qAModel.Question;
                    entity.AnswerTests = AddQuestionAnswer(
                        entity.AnswerTests,
                        qAModel.Answers,
                        (entity, qAModel) =>
                        {
                            entity.IsRight = qAModel.IsRight;

                            moduleTranslations[entity.TextKey] = qAModel.Text;
                        }
                    );
                }
            );
        }

        await _translationService.UpsertTranslations(
            courseTranslations,
            lang,
            NamespaceEnum.course
        );

        await _translationService.UpsertTranslations(
            moduleTranslations,
            lang,
            NamespaceEnum.module
        );

        await _context.SaveChangesAsync(cancellationToken);
        return SuccessResponses.Ok();
    }

    private List<TEntity> AddQuestionAnswer<TEntity, TRequest>(
        List<TEntity> existingQA,
        List<TRequest> newQA,
        Action<TEntity?, TRequest?> action
    )
        where TEntity : BaseEntity, new()
        where TRequest : BaseModel
    {
        var updatedQA = new List<TEntity>();

        foreach (var qAModel in newQA)
        {
            var entity = existingQA.Find(x => x.Id == qAModel.Id);
            if (entity == null)
            {
                entity = new TEntity();
            }

            action(entity, qAModel);

            updatedQA.Add(entity);
        }

        return updatedQA;
    }
}
