using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace businessKyrsBack.Database.Migrations
{
    /// <inheritdoc />
    public partial class Update_UserCourse_UserRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "UserQuestionTests",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "UserQuestionTestAnswers",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "UserQuestionFrees",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "UserModules",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "PlanSteps",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_UserQuestionTests_UserId",
                table: "UserQuestionTests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserQuestionTestAnswers_UserId",
                table: "UserQuestionTestAnswers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserQuestionFrees_UserId",
                table: "UserQuestionFrees",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserModules_UserId",
                table: "UserModules",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanSteps_UserId",
                table: "PlanSteps",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_PlanSteps_Users_UserId",
                table: "PlanSteps",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserModules_Users_UserId",
                table: "UserModules",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserQuestionFrees_Users_UserId",
                table: "UserQuestionFrees",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserQuestionTestAnswers_Users_UserId",
                table: "UserQuestionTestAnswers",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserQuestionTests_Users_UserId",
                table: "UserQuestionTests",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlanSteps_Users_UserId",
                table: "PlanSteps");

            migrationBuilder.DropForeignKey(
                name: "FK_UserModules_Users_UserId",
                table: "UserModules");

            migrationBuilder.DropForeignKey(
                name: "FK_UserQuestionFrees_Users_UserId",
                table: "UserQuestionFrees");

            migrationBuilder.DropForeignKey(
                name: "FK_UserQuestionTestAnswers_Users_UserId",
                table: "UserQuestionTestAnswers");

            migrationBuilder.DropForeignKey(
                name: "FK_UserQuestionTests_Users_UserId",
                table: "UserQuestionTests");

            migrationBuilder.DropIndex(
                name: "IX_UserQuestionTests_UserId",
                table: "UserQuestionTests");

            migrationBuilder.DropIndex(
                name: "IX_UserQuestionTestAnswers_UserId",
                table: "UserQuestionTestAnswers");

            migrationBuilder.DropIndex(
                name: "IX_UserQuestionFrees_UserId",
                table: "UserQuestionFrees");

            migrationBuilder.DropIndex(
                name: "IX_UserModules_UserId",
                table: "UserModules");

            migrationBuilder.DropIndex(
                name: "IX_PlanSteps_UserId",
                table: "PlanSteps");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "UserQuestionTests");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "UserQuestionTestAnswers");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "UserQuestionFrees");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "UserModules");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "PlanSteps");
        }
    }
}
