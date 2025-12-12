using businessKyrsBack.Endpoints;

namespace businessKyrsBack.AdminFolder.CoursesFolder.Commands.CreateOrUpdateCourseCategory;

public class Register : IEndpoint
{
    public void MapEndpoint(RouteGroupBuilder app)
    {
        app.MediatePost<CreateCourseCategoryRequest, EmptyValue>("/admin/courses/categories")
            .WithTags(EndpointTagEnum.Admin);
    }
}
