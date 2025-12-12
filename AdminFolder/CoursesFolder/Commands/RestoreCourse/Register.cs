using businessKyrsBack.Endpoints;

namespace businessKyrsBack.AdminFolder.CoursesFolder.Commands.RestoreCourse;

public class Register : IEndpoint
{
    public void MapEndpoint(RouteGroupBuilder app)
    {
        app.MediatePost<RestoreCourseRequest, EmptyValue>("/admin/courses/{id}")
            .WithTags(EndpointTagEnum.Admin);
    }
}
