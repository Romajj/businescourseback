using businessKyrsBack.Database;
using businessKyrsBack.Endpoints;
using businessKyrsBack.Extensions;
using MediatR;

namespace businessKyrsBack.AdminFolder.CoursesFolder.Queries.GetCourses;

public record GetCoursesPaginated
    : GetPaginatedRequest,
        IHttpRequestInterface<PaginationModel<CourseResponseModel>>;

public class CourseResponseModel
{
    public string Id { get; set; } = string.Empty;
    public double Price { get; set; }
    public string PreviewImageName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public bool isDeleted { get; set; }
    public double AverageRating { get; set; }
    public int TotalRatings { get; set; }
}

public class Handler
    : IRequestHandler<GetCoursesPaginated, Response<PaginationModel<CourseResponseModel>>>
{
    private readonly ApplicationDbContext _context;

    public Handler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Response<PaginationModel<CourseResponseModel>>> Handle(
        GetCoursesPaginated request,
        CancellationToken cancellationToken
    )
    {        var response = await _context.Courses.GetPaginationResponse(
            request,
            x => new CourseResponseModel
            {
                Id = x.Id,
                Price = x.Price,
                PreviewImageName = x.PreviewImageNameKey,
                Title = x.TitleKey,
                ShortDescription = x.ShortDescriptionKey,
                isDeleted = x.isDeleted,
                AverageRating = x.AverageRating,
                TotalRatings = x.TotalRatings
            },
            cancellationToken
        );

        return SuccessResponses.Ok(response);
    }
}
