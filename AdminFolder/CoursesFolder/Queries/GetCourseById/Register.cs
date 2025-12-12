using businessKyrsBack.Endpoints;

namespace businessKyrsBack.AdminFolder.CoursesFolder.Queries.GetCourseById;

public class Register : IEndpoint
{
    public void MapEndpoint(RouteGroupBuilder app)
    {
        app.MediateGet<GetCourseByIdRequest, GetCourseByIdResponse>(
                "/admin/courses/{id}/{language}"
            )
            .WithTags(EndpointTagEnum.Admin);
    }
}
