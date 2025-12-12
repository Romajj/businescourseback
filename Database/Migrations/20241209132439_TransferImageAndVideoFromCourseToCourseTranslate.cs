using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace businessKyrsBack.Database.Migrations
{
    /// <inheritdoc />
    public partial class TransferImageAndVideoFromCourseToCourseTranslate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PreviewImageName",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "PreviewVideoName",
                table: "Courses");

            migrationBuilder.AddColumn<string>(
                name: "PreviewImageName",
                table: "CourseTranslations",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PreviewVideoName",
                table: "CourseTranslations",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PreviewImageName",
                table: "CourseTranslations");

            migrationBuilder.DropColumn(
                name: "PreviewVideoName",
                table: "CourseTranslations");

            migrationBuilder.AddColumn<string>(
                name: "PreviewImageName",
                table: "Courses",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PreviewVideoName",
                table: "Courses",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
