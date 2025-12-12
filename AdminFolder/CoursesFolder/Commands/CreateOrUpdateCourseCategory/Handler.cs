using businessKyrsBack.CourseFolder.Entities;
using businessKyrsBack.Database;
using businessKyrsBack.Endpoints;
using businessKyrsBack.Helpers;
using businessKyrsBack.Translation.Entity;
using businessKyrsBack.Translation.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace businessKyrsBack.AdminFolder.CoursesFolder.Commands.CreateOrUpdateCourseCategory;

public record CreateCourseCategoryRequest([FromBody] CreateCourseCategoryBody Body)
    : IHttpRequest<EmptyValue>;

public record CreateCourseCategoryBody(
    string? Id,
    Dictionary<string, TranslationModel> Translations
);

public record TranslationModel(string? Id, string Value);

public class Handler : IRequestHandler<CreateCourseCategoryRequest, Response<EmptyValue>>
{
    private readonly ApplicationDbContext _context;
    private readonly TranslationService _translationService;

    public Handler(ApplicationDbContext context, TranslationService translationService)
    {
        _context = context;
        _translationService = translationService;
    }

    public async Task<Response<EmptyValue>> Handle(
        CreateCourseCategoryRequest request,
        CancellationToken cancellationToken
    )
    {
        var courseCategory = await _context.CourseCategories.FirstOrDefaultAsync(x =>
            x.Id == request.Body.Id
        );

        if (courseCategory == null)
        {
            courseCategory = new CourseCategory();
            await _context.CourseCategories.AddAsync(courseCategory);
        }
        var translationsByLang = request.Body.Translations.ToDictionary(
            kv => EnumHelper.Parse<LanguageEnum>(kv.Key),
            kv => new Dictionary<string, string> { [courseCategory.NameKey] = kv.Value.Value }
        );

        await _translationService.UpsertTranslationsForAllLanguages(
            translationsByLang,
            NamespaceEnum.category
        );

        await _context.SaveChangesAsync();
        return SuccessResponses.Ok();
    }
}
