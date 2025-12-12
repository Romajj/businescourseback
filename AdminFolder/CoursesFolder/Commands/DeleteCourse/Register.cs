using businessKyrsBack.Endpoints;

namespace businessKyrsBack.AdminFolder.CoursesFolder.Commands.DeleteCourse;

public class Register : IEndpoint
{
    public void MapEndpoint(RouteGroupBuilder app)
    {
        app.MediateDelete<DeleteCourseRequest, EmptyValue>("/admin/courses/{id}")
            .WithTags(EndpointTagEnum.Admin);
    }
}
