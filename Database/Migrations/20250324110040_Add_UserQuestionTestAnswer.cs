using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace businessKyrsBack.Database.Migrations
{
    /// <inheritdoc />
    public partial class Add_UserQuestionTestAnswer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnswerIds",
                table: "UserQuestionTests");

            migrationBuilder.AddColumn<int>(
                name: "Result",
                table: "UserQuestionTests",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "UserQuestionTestAnswers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    AnswerId = table.Column<string>(type: "text", nullable: false),
                    IsRight = table.Column<bool>(type: "boolean", nullable: false),
                    UserQuestionTestId = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserQuestionTestAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserQuestionTestAnswers_UserQuestionTests_UserQuestionTestId",
                        column: x => x.UserQuestionTestId,
                        principalTable: "UserQuestionTests",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserQuestionTestAnswers_UserQuestionTestId",
                table: "UserQuestionTestAnswers",
                column: "UserQuestionTestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserQuestionTestAnswers");

            migrationBuilder.DropColumn(
                name: "Result",
                table: "UserQuestionTests");

            migrationBuilder.AddColumn<List<string>>(
                name: "AnswerIds",
                table: "UserQuestionTests",
                type: "text[]",
                nullable: true);
        }
    }
}
