using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace businessKyrsBack.Database.Migrations
{
    /// <inheritdoc />
    public partial class Add_Course_isCompleted : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isStarted",
                table: "UserCourses",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isStarted",
                table: "UserCourses");
        }
    }
}
