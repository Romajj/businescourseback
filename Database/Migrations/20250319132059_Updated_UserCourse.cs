using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace businessKyrsBack.Database.Migrations
{
    /// <inheritdoc />
    public partial class Updated_UserCourse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WorkBookId",
                table: "UserModules",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "UserQuestionFrees",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    QuestionFreeId = table.Column<string>(type: "text", nullable: false),
                    Answer = table.Column<string>(type: "text", nullable: true),
                    UserModuleId = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserQuestionFrees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserQuestionFrees_QuestionFrees_QuestionFreeId",
                        column: x => x.QuestionFreeId,
                        principalTable: "QuestionFrees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserQuestionFrees_UserModules_UserModuleId",
                        column: x => x.UserModuleId,
                        principalTable: "UserModules",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserQuestionTests",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    QuestionTestId = table.Column<string>(type: "text", nullable: false),
                    AnswerIds = table.Column<List<string>>(type: "text[]", nullable: true),
                    UserModuleId = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserQuestionTests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserQuestionTests_QuestionTests_QuestionTestId",
                        column: x => x.QuestionTestId,
                        principalTable: "QuestionTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserQuestionTests_UserModules_UserModuleId",
                        column: x => x.UserModuleId,
                        principalTable: "UserModules",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "WorkBooks",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Comment = table.Column<string>(type: "text", nullable: false),
                    FilesNames = table.Column<List<string>>(type: "text[]", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkBooks", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserModules_WorkBookId",
                table: "UserModules",
                column: "WorkBookId");

            migrationBuilder.CreateIndex(
                name: "IX_UserQuestionFrees_QuestionFreeId",
                table: "UserQuestionFrees",
                column: "QuestionFreeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserQuestionFrees_UserModuleId",
                table: "UserQuestionFrees",
                column: "UserModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserQuestionTests_QuestionTestId",
                table: "UserQuestionTests",
                column: "QuestionTestId");

            migrationBuilder.CreateIndex(
                name: "IX_UserQuestionTests_UserModuleId",
                table: "UserQuestionTests",
                column: "UserModuleId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserModules_WorkBooks_WorkBookId",
                table: "UserModules",
                column: "WorkBookId",
                principalTable: "WorkBooks",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserModules_WorkBooks_WorkBookId",
                table: "UserModules");

            migrationBuilder.DropTable(
                name: "UserQuestionFrees");

            migrationBuilder.DropTable(
                name: "UserQuestionTests");

            migrationBuilder.DropTable(
                name: "WorkBooks");

            migrationBuilder.DropIndex(
                name: "IX_UserModules_WorkBookId",
                table: "UserModules");

            migrationBuilder.DropColumn(
                name: "WorkBookId",
                table: "UserModules");
        }
    }
}
