using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace businessKyrsBack.Database.Migrations
{
    /// <inheritdoc />
    public partial class Fix_Migrations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string[]>(
                name: "WorkBook_FilesNames",
                table: "UserModules",
                type: "text[]",
                nullable: false,
                oldClrType: typeof(List<string>),
                oldType: "text[]",
                oldDefaultValueSql: "'{}'");

            migrationBuilder.AlterColumn<string[]>(
                name: "FileNamesKeys",
                table: "Modules",
                type: "text[]",
                nullable: false,
                oldClrType: typeof(List<string>),
                oldType: "text[]",
                oldDefaultValueSql: "'{}'");

            migrationBuilder.AddColumn<string>(
                name: "LongDescriptionKey",
                table: "Modules",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ShortDescriptionKey",
                table: "Modules",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string[]>(
                name: "ShortDescriptionListItemKeys",
                table: "Modules",
                type: "text[]",
                nullable: false,
                defaultValue: new string[0]);

            migrationBuilder.AddColumn<string[]>(
                name: "PreviewImagesNameKeys",
                table: "Courses",
                type: "text[]",
                nullable: false,
                defaultValue: new string[0]);

            migrationBuilder.CreateTable(
                name: "CourseAdvantages",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    TitleKey = table.Column<string>(type: "text", nullable: false),
                    TextKey = table.Column<string>(type: "text", nullable: false),
                    CourseId = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseAdvantages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseAdvantages_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourseFormats",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    TitleKey = table.Column<string>(type: "text", nullable: false),
                    DescriptionKey = table.Column<string>(type: "text", nullable: false),
                    ImageKey = table.Column<string>(type: "text", nullable: false),
                    CourseId = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseFormats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseFormats_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Translations",
                columns: new[] { "Id", "CreatedAt", "Key", "Language", "Namespace", "Value" },
                values: new object[,]
                {
                    { "email.accountCreated.en", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.accountCreated", 0, 3, "Your account has been successfully created!" },
                    { "email.accountCreated.pl", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.accountCreated", 2, 3, "Twoje konto zostało pomyślnie utworzone!" },
                    { "email.accountCreated.uk", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.accountCreated", 1, 3, "Ваш обліковий запис успішно створено!" },
                    { "email.and.en", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.and", 0, 3, "and" },
                    { "email.and.pl", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.and", 2, 3, "i" },
                    { "email.and.uk", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.and", 1, 3, "та" },
                    { "email.bestRegards.en", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.bestRegards", 0, 3, "Best regards, Tetiana Verbitska's team!" },
                    { "email.bestRegards.pl", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.bestRegards", 2, 3, "Z najlepszymi życzeniami, zespół Tetiany Verbitskiej!" },
                    { "email.bestRegards.uk", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.bestRegards", 1, 3, "З найкращими побажаннями, команда Тетяни Вербицької!" },
                    { "email.codeValidFor.en", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.codeValidFor", 0, 3, "This code is valid for" },
                    { "email.codeValidFor.pl", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.codeValidFor", 2, 3, "Ten kod jest ważny przez" },
                    { "email.codeValidFor.uk", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.codeValidFor", 1, 3, "Цей код дійсний протягом" },
                    { "email.copyright.en", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.copyright", 0, 3, "Tetiana Verbitska" },
                    { "email.copyright.pl", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.copyright", 2, 3, "Tetiana Verbitska" },
                    { "email.copyright.uk", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.copyright", 1, 3, "Тетяна Вербицька" },
                    { "email.enterCodeToVerify.en", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.enterCodeToVerify", 0, 3, "Please, enter this code to verify change of password" },
                    { "email.enterCodeToVerify.pl", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.enterCodeToVerify", 2, 3, "Proszę wprowadzić ten kod, aby zweryfikować zmianę hasła" },
                    { "email.enterCodeToVerify.uk", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.enterCodeToVerify", 1, 3, "Будь ласка, введіть цей код для підтвердження зміни пароля" },
                    { "email.fiveMinutes.en", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.fiveMinutes", 0, 3, "5 minutes" },
                    { "email.fiveMinutes.pl", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.fiveMinutes", 2, 3, "5 minut" },
                    { "email.fiveMinutes.uk", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.fiveMinutes", 1, 3, "5 хвилин" },
                    { "email.helloGreeting.en", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.helloGreeting", 0, 3, "Hello, it's great that you are with us 🎉" },
                    { "email.helloGreeting.pl", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.helloGreeting", 2, 3, "Cześć, świetnie, że jesteś z nami 🎉" },
                    { "email.helloGreeting.uk", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.helloGreeting", 1, 3, "Привіт, чудово, що ви з нами 🎉" },
                    { "email.hi.en", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.hi", 0, 3, "Hi" },
                    { "email.hi.pl", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.hi", 2, 3, "Cześć" },
                    { "email.hi.uk", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.hi", 1, 3, "Привіт" },
                    { "email.ifUnfamiliar.en", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.ifUnfamiliar", 0, 3, "If this email is unfamiliar, please contact" },
                    { "email.ifUnfamiliar.pl", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.ifUnfamiliar", 2, 3, "Jeśli ten e-mail jest Ci nieznany, skontaktuj się z" },
                    { "email.ifUnfamiliar.uk", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.ifUnfamiliar", 1, 3, "Якщо цей лист вам незнайомий, будь ласка, зв'яжіться з" },
                    { "email.privacyPolicy.en", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.privacyPolicy", 0, 3, "Privacy Policy" },
                    { "email.privacyPolicy.pl", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.privacyPolicy", 2, 3, "Polityka prywatności" },
                    { "email.privacyPolicy.uk", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.privacyPolicy", 1, 3, "Політика конфіденційності" },
                    { "email.recoveryCodeRequest.en", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.recoveryCodeRequest", 0, 3, "Recovery Code Request" },
                    { "email.recoveryCodeRequest.pl", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.recoveryCodeRequest", 2, 3, "Żądanie kodu odzyskiwania" },
                    { "email.recoveryCodeRequest.uk", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.recoveryCodeRequest", 1, 3, "Запит на код відновлення" },
                    { "email.seeOur.en", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.seeOur", 0, 3, "See our" },
                    { "email.seeOur.pl", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.seeOur", 2, 3, "Zobacz nasze" },
                    { "email.seeOur.uk", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.seeOur", 1, 3, "Дивіться наші" },
                    { "email.termsOfUse.en", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.termsOfUse", 0, 3, "Terms of Use" },
                    { "email.termsOfUse.pl", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.termsOfUse", 2, 3, "Warunki użytkowania" },
                    { "email.termsOfUse.uk", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.termsOfUse", 1, 3, "Умови використання" },
                    { "email.thankYouJoining.en", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.thankYouJoining", 0, 3, "Thank you for joining the Tetiana Verbitska's business courses!" },
                    { "email.thankYouJoining.pl", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.thankYouJoining", 2, 3, "Dziękujemy za dołączenie do kursów biznesowych Tetiany Verbitskiej!" },
                    { "email.thankYouJoining.uk", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.thankYouJoining", 1, 3, "Дякуємо, що приєдналися до бізнес-курсів Тетяни Вербицької!" },
                    { "email.verifyEmail.en", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.verifyEmail", 0, 3, "Verify your email so we can be sure it's you." },
                    { "email.verifyEmail.pl", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.verifyEmail", 2, 3, "Zweryfikuj swój e-mail, abyśmy mogli upewnić się, że to Ty." },
                    { "email.verifyEmail.uk", new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc), "email.verifyEmail", 1, 3, "Підтвердьте свою електронну пошту, щоб ми могли переконатися, що це ви." }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CourseAdvantages_CourseId",
                table: "CourseAdvantages",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseFormats_CourseId",
                table: "CourseFormats",
                column: "CourseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourseAdvantages");

            migrationBuilder.DropTable(
                name: "CourseFormats");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.accountCreated.en");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.accountCreated.pl");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.accountCreated.uk");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.and.en");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.and.pl");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.and.uk");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.bestRegards.en");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.bestRegards.pl");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.bestRegards.uk");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.codeValidFor.en");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.codeValidFor.pl");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.codeValidFor.uk");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.copyright.en");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.copyright.pl");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.copyright.uk");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.enterCodeToVerify.en");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.enterCodeToVerify.pl");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.enterCodeToVerify.uk");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.fiveMinutes.en");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.fiveMinutes.pl");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.fiveMinutes.uk");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.helloGreeting.en");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.helloGreeting.pl");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.helloGreeting.uk");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.hi.en");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.hi.pl");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.hi.uk");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.ifUnfamiliar.en");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.ifUnfamiliar.pl");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.ifUnfamiliar.uk");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.privacyPolicy.en");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.privacyPolicy.pl");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.privacyPolicy.uk");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.recoveryCodeRequest.en");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.recoveryCodeRequest.pl");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.recoveryCodeRequest.uk");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.seeOur.en");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.seeOur.pl");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.seeOur.uk");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.termsOfUse.en");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.termsOfUse.pl");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.termsOfUse.uk");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.thankYouJoining.en");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.thankYouJoining.pl");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.thankYouJoining.uk");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.verifyEmail.en");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.verifyEmail.pl");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "email.verifyEmail.uk");

            migrationBuilder.DropColumn(
                name: "LongDescriptionKey",
                table: "Modules");

            migrationBuilder.DropColumn(
                name: "ShortDescriptionKey",
                table: "Modules");

            migrationBuilder.DropColumn(
                name: "ShortDescriptionListItemKeys",
                table: "Modules");

            migrationBuilder.DropColumn(
                name: "PreviewImagesNameKeys",
                table: "Courses");

            migrationBuilder.AlterColumn<List<string>>(
                name: "WorkBook_FilesNames",
                table: "UserModules",
                type: "text[]",
                nullable: false,
                defaultValueSql: "'{}'",
                oldClrType: typeof(string[]),
                oldType: "text[]");

            migrationBuilder.AlterColumn<List<string>>(
                name: "FileNamesKeys",
                table: "Modules",
                type: "text[]",
                nullable: false,
                defaultValueSql: "'{}'",
                oldClrType: typeof(string[]),
                oldType: "text[]");
        }
    }
}
