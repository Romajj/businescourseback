using businessKyrsBack.Endpoints;

namespace businessKyrsBack.AdminFolder.CoursesFolder.Commands.DeleteCourseCategory;

public class Register : IEndpoint
{
    public void MapEndpoint(RouteGroupBuilder app)
    {
        app.MediateDelete<DeleteCourseCategoryRequest, EmptyValue>("/admin/courses/categories/{id}")
            .WithTags(EndpointTagEnum.Admin);
    }
}
