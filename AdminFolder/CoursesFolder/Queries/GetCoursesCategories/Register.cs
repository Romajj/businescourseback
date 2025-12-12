using businessKyrsBack.Endpoints;

namespace businessKyrsBack.AdminFolder.CoursesFolder.Queries.GetCoursesCategories;

public class Register : IEndpoint
{
    public void MapEndpoint(RouteGroupBuilder app)
    {
        app.MediateGet<GetCoursesCategoriesRequest, List<GetCoursesCategoriesResponse>>(
                "/admin/courses/categories"
            )
            .WithTags(EndpointTagEnum.Admin);
    }
}
