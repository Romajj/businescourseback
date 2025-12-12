using businessKyrsBack.Database;
using businessKyrsBack.Endpoints;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace businessKyrsBack.AdminFolder.CoursesFolder.Commands.DeleteCourseCategory;

public record DeleteCourseCategoryRequest(string Id) : IHttpRequest<EmptyValue>;

public class Handler : IRequestHandler<DeleteCourseCategoryRequest, Response<EmptyValue>>
{
    private readonly ApplicationDbContext _context;

    public Handler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Response<EmptyValue>> Handle(
        DeleteCourseCategoryRequest request,
        CancellationToken cancellationToken
    )
    {
        await _context
            .CourseCategories.Where(x => x.Id == request.Id)
            .ExecuteDeleteAsync(cancellationToken);

        return SuccessResponses.Ok();
    }
}
