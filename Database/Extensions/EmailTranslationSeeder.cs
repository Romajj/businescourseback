using businessKyrsBack.Localization;
using businessKyrsBack.Translation.Entity;
using Microsoft.EntityFrameworkCore;

namespace businessKyrsBack.Database.Extensions
{
    public class EmailTranslationSeeder : IEntitySeeder
    {
        public void Seed(ModelBuilder modelBuilder)
        {
            var fixedDate = new DateTime(2025, 4, 25, 19, 15, 40, 467, DateTimeKind.Utc);
            var emailTranslations = new List<Translations>
            {
                // English translations - Footer
                new()
                {
                    Id = "email.seeOur.en",
                    Key = LocalizationKeys.Email.SeeOur,
                    Value = "See our",
                    Language = LanguageEnum.en,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.termsOfUse.en",
                    Key = LocalizationKeys.Email.TermsOfUse,
                    Value = "Terms of Use",
                    Language = LanguageEnum.en,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.and.en",
                    Key = LocalizationKeys.Email.And,
                    Value = "and",
                    Language = LanguageEnum.en,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.privacyPolicy.en",
                    Key = LocalizationKeys.Email.PrivacyPolicy,
                    Value = "Privacy Policy",
                    Language = LanguageEnum.en,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.ifUnfamiliar.en",
                    Key = LocalizationKeys.Email.IfUnfamiliar,
                    Value = "If this email is unfamiliar, please contact",
                    Language = LanguageEnum.en,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.bestRegards.en",
                    Key = LocalizationKeys.Email.BestRegards,
                    Value = "Best regards, Tetiana Verbitska's team!",
                    Language = LanguageEnum.en,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.copyright.en",
                    Key = LocalizationKeys.Email.Copyright,
                    Value = "Tetiana Verbitska",
                    Language = LanguageEnum.en,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                // English translations - Content
                new()
                {
                    Id = "email.hi.en",
                    Key = LocalizationKeys.Email.Hi,
                    Value = "Hi",
                    Language = LanguageEnum.en,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.thankYouJoining.en",
                    Key = LocalizationKeys.Email.ThankYouJoining,
                    Value = "Thank you for joining the Tetiana Verbitska's business courses!",
                    Language = LanguageEnum.en,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.accountCreated.en",
                    Key = LocalizationKeys.Email.AccountCreated,
                    Value = "Your account has been successfully created!",
                    Language = LanguageEnum.en,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.verifyEmail.en",
                    Key = LocalizationKeys.Email.VerifyEmail,
                    Value = "Verify your email so we can be sure it's you.",
                    Language = LanguageEnum.en,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.helloGreeting.en",
                    Key = LocalizationKeys.Email.HelloGreeting,
                    Value = "Hello, it's great that you are with us 🎉",
                    Language = LanguageEnum.en,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.recoveryCodeRequest.en",
                    Key = LocalizationKeys.Email.RecoveryCodeRequest,
                    Value = "Recovery Code Request",
                    Language = LanguageEnum.en,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.enterCodeToVerify.en",
                    Key = LocalizationKeys.Email.EnterCodeToVerify,
                    Value = "Please, enter this code to verify change of password",
                    Language = LanguageEnum.en,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.codeValidFor.en",
                    Key = LocalizationKeys.Email.CodeValidFor,
                    Value = "This code is valid for",
                    Language = LanguageEnum.en,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.fiveMinutes.en",
                    Key = LocalizationKeys.Email.FiveMinutes,
                    Value = "5 minutes",
                    Language = LanguageEnum.en,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                // Ukrainian translations - Footer
                new()
                {
                    Id = "email.seeOur.uk",
                    Key = LocalizationKeys.Email.SeeOur,
                    Value = "Дивіться наші",
                    Language = LanguageEnum.uk,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.termsOfUse.uk",
                    Key = LocalizationKeys.Email.TermsOfUse,
                    Value = "Умови використання",
                    Language = LanguageEnum.uk,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.and.uk",
                    Key = LocalizationKeys.Email.And,
                    Value = "та",
                    Language = LanguageEnum.uk,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.privacyPolicy.uk",
                    Key = LocalizationKeys.Email.PrivacyPolicy,
                    Value = "Політика конфіденційності",
                    Language = LanguageEnum.uk,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.ifUnfamiliar.uk",
                    Key = LocalizationKeys.Email.IfUnfamiliar,
                    Value = "Якщо цей лист вам незнайомий, будь ласка, зв'яжіться з",
                    Language = LanguageEnum.uk,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.bestRegards.uk",
                    Key = LocalizationKeys.Email.BestRegards,
                    Value = "З найкращими побажаннями, команда Тетяни Вербицької!",
                    Language = LanguageEnum.uk,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.copyright.uk",
                    Key = LocalizationKeys.Email.Copyright,
                    Value = "Тетяна Вербицька",
                    Language = LanguageEnum.uk,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                // Ukrainian translations - Content
                new()
                {
                    Id = "email.hi.uk",
                    Key = LocalizationKeys.Email.Hi,
                    Value = "Привіт",
                    Language = LanguageEnum.uk,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.thankYouJoining.uk",
                    Key = LocalizationKeys.Email.ThankYouJoining,
                    Value = "Дякуємо, що приєдналися до бізнес-курсів Тетяни Вербицької!",
                    Language = LanguageEnum.uk,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.accountCreated.uk",
                    Key = LocalizationKeys.Email.AccountCreated,
                    Value = "Ваш обліковий запис успішно створено!",
                    Language = LanguageEnum.uk,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.verifyEmail.uk",
                    Key = LocalizationKeys.Email.VerifyEmail,
                    Value =
                        "Підтвердьте свою електронну пошту, щоб ми могли переконатися, що це ви.",
                    Language = LanguageEnum.uk,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.helloGreeting.uk",
                    Key = LocalizationKeys.Email.HelloGreeting,
                    Value = "Привіт, чудово, що ви з нами 🎉",
                    Language = LanguageEnum.uk,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.recoveryCodeRequest.uk",
                    Key = LocalizationKeys.Email.RecoveryCodeRequest,
                    Value = "Запит на код відновлення",
                    Language = LanguageEnum.uk,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.enterCodeToVerify.uk",
                    Key = LocalizationKeys.Email.EnterCodeToVerify,
                    Value = "Будь ласка, введіть цей код для підтвердження зміни пароля",
                    Language = LanguageEnum.uk,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.codeValidFor.uk",
                    Key = LocalizationKeys.Email.CodeValidFor,
                    Value = "Цей код дійсний протягом",
                    Language = LanguageEnum.uk,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.fiveMinutes.uk",
                    Key = LocalizationKeys.Email.FiveMinutes,
                    Value = "5 хвилин",
                    Language = LanguageEnum.uk,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                // Polish translations - Footer
                new()
                {
                    Id = "email.seeOur.pl",
                    Key = LocalizationKeys.Email.SeeOur,
                    Value = "Zobacz nasze",
                    Language = LanguageEnum.pl,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.termsOfUse.pl",
                    Key = LocalizationKeys.Email.TermsOfUse,
                    Value = "Warunki użytkowania",
                    Language = LanguageEnum.pl,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.and.pl",
                    Key = LocalizationKeys.Email.And,
                    Value = "i",
                    Language = LanguageEnum.pl,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.privacyPolicy.pl",
                    Key = LocalizationKeys.Email.PrivacyPolicy,
                    Value = "Polityka prywatności",
                    Language = LanguageEnum.pl,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.ifUnfamiliar.pl",
                    Key = LocalizationKeys.Email.IfUnfamiliar,
                    Value = "Jeśli ten e-mail jest Ci nieznany, skontaktuj się z",
                    Language = LanguageEnum.pl,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.bestRegards.pl",
                    Key = LocalizationKeys.Email.BestRegards,
                    Value = "Z najlepszymi życzeniami, zespół Tetiany Verbitskiej!",
                    Language = LanguageEnum.pl,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.copyright.pl",
                    Key = LocalizationKeys.Email.Copyright,
                    Value = "Tetiana Verbitska",
                    Language = LanguageEnum.pl,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                // Polish translations - Content
                new()
                {
                    Id = "email.hi.pl",
                    Key = LocalizationKeys.Email.Hi,
                    Value = "Cześć",
                    Language = LanguageEnum.pl,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.thankYouJoining.pl",
                    Key = LocalizationKeys.Email.ThankYouJoining,
                    Value = "Dziękujemy za dołączenie do kursów biznesowych Tetiany Verbitskiej!",
                    Language = LanguageEnum.pl,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.accountCreated.pl",
                    Key = LocalizationKeys.Email.AccountCreated,
                    Value = "Twoje konto zostało pomyślnie utworzone!",
                    Language = LanguageEnum.pl,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.verifyEmail.pl",
                    Key = LocalizationKeys.Email.VerifyEmail,
                    Value = "Zweryfikuj swój e-mail, abyśmy mogli upewnić się, że to Ty.",
                    Language = LanguageEnum.pl,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.helloGreeting.pl",
                    Key = LocalizationKeys.Email.HelloGreeting,
                    Value = "Cześć, świetnie, że jesteś z nami 🎉",
                    Language = LanguageEnum.pl,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.recoveryCodeRequest.pl",
                    Key = LocalizationKeys.Email.RecoveryCodeRequest,
                    Value = "Żądanie kodu odzyskiwania",
                    Language = LanguageEnum.pl,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.enterCodeToVerify.pl",
                    Key = LocalizationKeys.Email.EnterCodeToVerify,
                    Value = "Proszę wprowadzić ten kod, aby zweryfikować zmianę hasła",
                    Language = LanguageEnum.pl,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.codeValidFor.pl",
                    Key = LocalizationKeys.Email.CodeValidFor,
                    Value = "Ten kod jest ważny przez",
                    Language = LanguageEnum.pl,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
                new()
                {
                    Id = "email.fiveMinutes.pl",
                    Key = LocalizationKeys.Email.FiveMinutes,
                    Value = "5 minut",
                    Language = LanguageEnum.pl,
                    Namespace = NamespaceEnum.email,
                    CreatedAt = fixedDate,
                },
            };

            modelBuilder.Entity<Translations>().HasData(emailTranslations);
        }
    }
}
