using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace businessKyrsBack.Database.Migrations
{
    /// <inheritdoc />
    public partial class Update_UserModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WorkBook_Comment",
                table: "UserModules",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<List<string>>(
                name: "WorkBook_FilesNames",
                table: "UserModules",
                type: "text[]",
                nullable: false,
                defaultValueSql: "'{}'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WorkBook_Comment",
                table: "UserModules");

            migrationBuilder.DropColumn(
                name: "WorkBook_FilesNames",
                table: "UserModules");
        }
    }
}
