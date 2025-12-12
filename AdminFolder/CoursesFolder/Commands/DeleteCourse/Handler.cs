using businessKyrsBack.Database;
using businessKyrsBack.Endpoints;
using businessKyrsBack.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace businessKyrsBack.AdminFolder.CoursesFolder.Commands.DeleteCourse;

public record DeleteCourseRequest(string Id) : IHttpRequest<EmptyValue>;

public class Handler : IRequestHandler<DeleteCourseRequest, Response<EmptyValue>>
{
    private readonly ApplicationDbContext _context;

    public Handler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Response<EmptyValue>> Handle(
        DeleteCourseRequest request,
        CancellationToken cancellationToken
    )
    {
        var course = await _context.Courses.FindAsync(request.Id);
        if ( course == null ) 
            return FailureResponses.NotFound(LocalizationKeys.Course.NotFound);

        course.isDeleted = true;

        await _context.SaveChangesAsync();

        return SuccessResponses.Ok();
    }
}
