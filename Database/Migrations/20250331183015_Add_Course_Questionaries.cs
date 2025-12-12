using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace businessKyrsBack.Database.Migrations
{
    /// <inheritdoc />
    public partial class Add_Course_Questionaries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<List<string>>(
                name: "CompletedQuestionaryAnswers",
                table: "UserCourses",
                type: "text[]",
                nullable: true);

            migrationBuilder.AddColumn<List<string>>(
                name: "StartQuestionaryAnswers",
                table: "UserCourses",
                type: "text[]",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletedQuestionaryAnswers",
                table: "UserCourses");

            migrationBuilder.DropColumn(
                name: "StartQuestionaryAnswers",
                table: "UserCourses");
        }
    }
}
