using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace businessKyrsBack.Database.Migrations
{
    /// <inheritdoc />
    public partial class ChangeModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileNames",
                table: "Modules");

            migrationBuilder.DropColumn(
                name: "VideoName",
                table: "Modules");

            migrationBuilder.AddColumn<List<string>>(
                name: "FileNames",
                table: "ModuleTranslations",
                type: "text[]",
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "VideoName",
                table: "ModuleTranslations",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileNames",
                table: "ModuleTranslations");

            migrationBuilder.DropColumn(
                name: "VideoName",
                table: "ModuleTranslations");

            migrationBuilder.AddColumn<List<string>>(
                name: "FileNames",
                table: "Modules",
                type: "text[]",
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "VideoName",
                table: "Modules",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
