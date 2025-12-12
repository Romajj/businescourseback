using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace businessKyrsBack.Database.Migrations
{
    /// <inheritdoc />
    public partial class Update_UserModule_Workbook : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserModules_WorkBooks_WorkBookId",
                table: "UserModules");

            migrationBuilder.DropTable(
                name: "WorkBooks");

            migrationBuilder.DropIndex(
                name: "IX_UserModules_WorkBookId",
                table: "UserModules");

            migrationBuilder.DropColumn(
                name: "WorkBookId",
                table: "UserModules");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WorkBookId",
                table: "UserModules",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "WorkBooks",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Comment = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FilesNames = table.Column<List<string>>(type: "text[]", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkBooks", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserModules_WorkBookId",
                table: "UserModules",
                column: "WorkBookId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserModules_WorkBooks_WorkBookId",
                table: "UserModules",
                column: "WorkBookId",
                principalTable: "WorkBooks",
                principalColumn: "Id");
        }
    }
}
