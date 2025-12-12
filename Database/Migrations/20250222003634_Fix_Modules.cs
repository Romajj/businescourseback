using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace businessKyrsBack.Database.Migrations
{
    /// <inheritdoc />
    public partial class Fix_Modules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnswerTestTranslations");

            migrationBuilder.DropTable(
                name: "CourseCategoryTranslations");

            migrationBuilder.DropTable(
                name: "CourseTranslations");

            migrationBuilder.DropTable(
                name: "ModuleTranslations");

            migrationBuilder.DropTable(
                name: "QuestionFreeTranslations");

            migrationBuilder.DropTable(
                name: "QuestionTestTranslations");

            migrationBuilder.AddColumn<string>(
                name: "Avatar",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QuestionKey",
                table: "QuestionTests",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "QuestionKey",
                table: "QuestionFrees",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<List<string>>(
                name: "FileNamesKeys",
                table: "Modules",
                type: "text[]",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TitleKey",
                table: "Modules",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VideoNameKey",
                table: "Modules",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PreviewImageNameKey",
                table: "Courses",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PreviewVideoNameKey",
                table: "Courses",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ShortDescriptionKey",
                table: "Courses",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TitleKey",
                table: "Courses",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NameKey",
                table: "CourseCategories",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TextKey",
                table: "AnswerTests",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Questionaries",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    LearnFrom = table.Column<string>(type: "text", nullable: true),
                    StrongSides = table.Column<string>(type: "text", nullable: true),
                    ToImprove = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questionaries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Questionaries_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Translations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Key = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: false),
                    Language = table.Column<int>(type: "integer", nullable: false),
                    Namespace = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Translations", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Questionaries_UserId",
                table: "Questionaries",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Questionaries");

            migrationBuilder.DropTable(
                name: "Translations");

            migrationBuilder.DropColumn(
                name: "Avatar",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "QuestionKey",
                table: "QuestionTests");

            migrationBuilder.DropColumn(
                name: "QuestionKey",
                table: "QuestionFrees");

            migrationBuilder.DropColumn(
                name: "FileNamesKeys",
                table: "Modules");

            migrationBuilder.DropColumn(
                name: "TitleKey",
                table: "Modules");

            migrationBuilder.DropColumn(
                name: "VideoNameKey",
                table: "Modules");

            migrationBuilder.DropColumn(
                name: "PreviewImageNameKey",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "PreviewVideoNameKey",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "ShortDescriptionKey",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "TitleKey",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "NameKey",
                table: "CourseCategories");

            migrationBuilder.DropColumn(
                name: "TextKey",
                table: "AnswerTests");

            migrationBuilder.CreateTable(
                name: "AnswerTestTranslations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    AnswerTestId = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Language = table.Column<int>(type: "integer", nullable: false),
                    Text = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnswerTestTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnswerTestTranslations_AnswerTests_AnswerTestId",
                        column: x => x.AnswerTestId,
                        principalTable: "AnswerTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourseCategoryTranslations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    CourseCategoryId = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Language = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseCategoryTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseCategoryTranslations_CourseCategories_CourseCategoryId",
                        column: x => x.CourseCategoryId,
                        principalTable: "CourseCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourseTranslations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    CourseId = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Language = table.Column<int>(type: "integer", nullable: false),
                    PreviewImageName = table.Column<string>(type: "text", nullable: false),
                    PreviewVideoName = table.Column<string>(type: "text", nullable: false),
                    ShortDescription = table.Column<string>(type: "text", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseTranslations_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ModuleTranslations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ModuleId = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FileNames = table.Column<List<string>>(type: "text[]", nullable: false),
                    Language = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    VideoName = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModuleTranslations_Modules_ModuleId",
                        column: x => x.ModuleId,
                        principalTable: "Modules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuestionFreeTranslations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    QuestionFreeId = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Language = table.Column<int>(type: "integer", nullable: false),
                    Question = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionFreeTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuestionFreeTranslations_QuestionFrees_QuestionFreeId",
                        column: x => x.QuestionFreeId,
                        principalTable: "QuestionFrees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuestionTestTranslations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    QuestionTestId = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Language = table.Column<int>(type: "integer", nullable: false),
                    Question = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionTestTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuestionTestTranslations_QuestionTests_QuestionTestId",
                        column: x => x.QuestionTestId,
                        principalTable: "QuestionTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnswerTestTranslations_AnswerTestId",
                table: "AnswerTestTranslations",
                column: "AnswerTestId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseCategoryTranslations_CourseCategoryId",
                table: "CourseCategoryTranslations",
                column: "CourseCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseTranslations_CourseId",
                table: "CourseTranslations",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleTranslations_ModuleId",
                table: "ModuleTranslations",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionFreeTranslations_QuestionFreeId",
                table: "QuestionFreeTranslations",
                column: "QuestionFreeId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionTestTranslations_QuestionTestId",
                table: "QuestionTestTranslations",
                column: "QuestionTestId");
        }
    }
}
