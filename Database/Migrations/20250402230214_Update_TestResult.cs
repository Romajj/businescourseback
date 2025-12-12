using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace businessKyrsBack.Database.Migrations
{
    /// <inheritdoc />
    public partial class Update_TestResult : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Result",
                table: "UserQuestionTests");

            migrationBuilder.AddColumn<int>(
                name: "TestResult",
                table: "UserModules",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TestResult",
                table: "UserModules");

            migrationBuilder.AddColumn<int>(
                name: "Result",
                table: "UserQuestionTests",
                type: "integer",
                nullable: true);
        }
    }
}
