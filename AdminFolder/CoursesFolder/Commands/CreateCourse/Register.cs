using businessKyrsBack.Endpoints;

namespace businessKyrsBack.AdminFolder.CoursesFolder.Commands.CreateCourse;

public class Register : IEndpoint
{
    public void MapEndpoint(RouteGroupBuilder app)
    {
        app.MediatePost<CreateCourseRequest, EmptyValue>("/admin/courses")
            .WithTags(EndpointTagEnum.Admin);
    }
}
