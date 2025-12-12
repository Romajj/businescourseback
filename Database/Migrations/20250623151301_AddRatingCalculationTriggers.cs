using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace businessKyrsBack.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddRatingCalculationTriggers : Migration
    {        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "AverageRating",
                table: "Courses",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "TotalRatings",
                table: "Courses",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // Create function to update course ratings
            migrationBuilder.Sql(@"
                CREATE OR REPLACE FUNCTION update_course_ratings()
                RETURNS TRIGGER AS $$
                BEGIN
                    IF TG_OP = 'DELETE' THEN
                        UPDATE ""Courses""
                        SET 
                            ""AverageRating"" = COALESCE((
                                SELECT AVG(""Rating"") 
                                FROM ""CourseReviews"" 
                                WHERE ""CourseId"" = OLD.""CourseId""
                            ), 0.0),
                            ""TotalRatings"" = COALESCE((
                                SELECT COUNT(*) 
                                FROM ""CourseReviews"" 
                                WHERE ""CourseId"" = OLD.""CourseId""
                            ), 0)
                        WHERE ""Id"" = OLD.""CourseId"";
                        RETURN OLD;
                    ELSE
                        UPDATE ""Courses""
                        SET 
                            ""AverageRating"" = COALESCE((
                                SELECT AVG(""Rating"") 
                                FROM ""CourseReviews"" 
                                WHERE ""CourseId"" = NEW.""CourseId""
                            ), 0.0),
                            ""TotalRatings"" = COALESCE((
                                SELECT COUNT(*) 
                                FROM ""CourseReviews"" 
                                WHERE ""CourseId"" = NEW.""CourseId""
                            ), 0)
                        WHERE ""Id"" = NEW.""CourseId"";
                        RETURN NEW;
                    END IF;
                END;
                $$ LANGUAGE plpgsql;
            ");

            // Create triggers for INSERT, UPDATE, and DELETE operations
            migrationBuilder.Sql(@"
                CREATE TRIGGER trigger_update_course_ratings_insert
                    AFTER INSERT ON ""CourseReviews""
                    FOR EACH ROW EXECUTE FUNCTION update_course_ratings();
            ");

            migrationBuilder.Sql(@"
                CREATE TRIGGER trigger_update_course_ratings_update
                    AFTER UPDATE ON ""CourseReviews""
                    FOR EACH ROW EXECUTE FUNCTION update_course_ratings();
            ");

            migrationBuilder.Sql(@"
                CREATE TRIGGER trigger_update_course_ratings_delete
                    AFTER DELETE ON ""CourseReviews""
                    FOR EACH ROW EXECUTE FUNCTION update_course_ratings();
            ");

            // Initialize existing course ratings
            migrationBuilder.Sql(@"
                UPDATE ""Courses""
                SET 
                    ""AverageRating"" = COALESCE((
                        SELECT AVG(""Rating"") 
                        FROM ""CourseReviews"" 
                        WHERE ""CourseId"" = ""Courses"".""Id""
                    ), 0.0),
                    ""TotalRatings"" = COALESCE((
                        SELECT COUNT(*) 
                        FROM ""CourseReviews"" 
                        WHERE ""CourseId"" = ""Courses"".""Id""
                    ), 0);
            ");
        }        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop triggers
            migrationBuilder.Sql(@"DROP TRIGGER IF EXISTS trigger_update_course_ratings_insert ON ""CourseReviews"";");
            migrationBuilder.Sql(@"DROP TRIGGER IF EXISTS trigger_update_course_ratings_update ON ""CourseReviews"";");
            migrationBuilder.Sql(@"DROP TRIGGER IF EXISTS trigger_update_course_ratings_delete ON ""CourseReviews"";");

            // Drop function
            migrationBuilder.Sql(@"DROP FUNCTION IF EXISTS update_course_ratings();");

            migrationBuilder.DropColumn(
                name: "AverageRating",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "TotalRatings",
                table: "Courses");
        }
    }
}
