using businessKyrsBack.AdminFolder.CoursesFolder.Commands.CreateOrUpdateCourseCategory;
using businessKyrsBack.Database;
using businessKyrsBack.Endpoints;
using businessKyrsBack.Translation.Entity;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace businessKyrsBack.AdminFolder.CoursesFolder.Queries.GetCoursesCategories;

public record GetCoursesCategoriesRequest() : IHttpRequest<List<GetCoursesCategoriesResponse>>;

public record GetCoursesCategoriesResponse(string Id, string TranslationKey);

public class Handler
    : IRequestHandler<GetCoursesCategoriesRequest, Response<List<GetCoursesCategoriesResponse>>>
{
    private readonly ApplicationDbContext _context;

    public Handler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Response<List<GetCoursesCategoriesResponse>>> Handle(
        GetCoursesCategoriesRequest request,
        CancellationToken cancellationToken
    )
    {
        var categoriesCourseDto = await _context
            .CourseCategories.Select(category => new GetCoursesCategoriesResponse(
                category.Id,
                category.NameKey
            ))
            .ToListAsync(cancellationToken);

        return SuccessResponses.Ok(categoriesCourseDto);
    }
}
