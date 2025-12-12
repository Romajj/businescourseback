using businessKyrsBack.Endpoints;
using businessKyrsBack.Extensions;

namespace businessKyrsBack.AdminFolder.CoursesFolder.Queries.GetCourses;

public class Register : IEndpoint
{
    public void MapEndpoint(RouteGroupBuilder app)
    {
        app.MediateGet<GetCoursesPaginated, PaginationModel<CourseResponseModel>>("/admin/courses")
            .WithTags(EndpointTagEnum.Admin);
    }
}
