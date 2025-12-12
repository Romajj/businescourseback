using businessKyrsBack.Localization;
using businessKyrsBack.Razor;
using businessKyrsBack.Razor.Models;
using businessKyrsBack.Razor.Templates;
using businessKyrsBack.Translation.Entity;
using businessKyrsBack.Translation.Services;

namespace businessKyrsBack.EmailSender
{
    public class EmailVerificationService
    {
        private readonly EmailSender _emailSender;
        private readonly RazorRenderer _razorRenderer;
        private readonly TranslationService _translationService;

        public EmailVerificationService(EmailSender emailSender, RazorRenderer razorRenderer, TranslationService translationService)
        {
            _emailSender = emailSender;
            _razorRenderer = razorRenderer;
            _translationService = translationService;
        }

        public async Task SendVerificationRegistrationEmailAsync(string email, string code, LanguageEnum language = LanguageEnum.en)
        {
            var translations = await GetEmailTranslations(language);

            var emailModel = await CreateEmailModel(
                translations[LocalizationKeys.Email.ThankYouJoining],
                $"{translations[LocalizationKeys.Email.AccountCreated]} {translations[LocalizationKeys.Email.VerifyEmail]}",
                code,
                language,
                translations
            );

            SendEmailAsync(emailModel, email, translations[LocalizationKeys.Email.HelloGreeting]);
        }

        public async Task SendEmailRecoveryCodeAsync(string email, string code, string fullName, LanguageEnum language = LanguageEnum.en)
        {
            var translations = await GetEmailTranslations(language);

            var emailModel = await CreateEmailModel(
                $"{translations[LocalizationKeys.Email.Hi]}, {fullName}",
                translations[LocalizationKeys.Email.EnterCodeToVerify],
                code,
                language,
                translations,
                $"{translations[LocalizationKeys.Email.CodeValidFor]} {translations[LocalizationKeys.Email.FiveMinutes]}"
            );

            SendEmailAsync(emailModel, email, translations[LocalizationKeys.Email.RecoveryCodeRequest]);
        }

        public async Task SendVerificationEmailAsync(string email, string code, LanguageEnum language = LanguageEnum.en)
        {
            var translations = await GetEmailTranslations(language);

            var emailModel = await CreateEmailModel(
                translations[LocalizationKeys.Email.ThankYouJoining],
                $"{translations[LocalizationKeys.Email.AccountCreated]} {translations[LocalizationKeys.Email.VerifyEmail]}",
                code,
                language,
                translations
            );

            SendEmailAsync(emailModel, email, translations[LocalizationKeys.Email.HelloGreeting]);
        }

        private async Task<Dictionary<string, string>> GetEmailTranslations(LanguageEnum language)
        {
            var translationKeys = new List<string>
            {
                LocalizationKeys.Email.SeeOur,
                LocalizationKeys.Email.TermsOfUse,
                LocalizationKeys.Email.And,
                LocalizationKeys.Email.PrivacyPolicy,
                LocalizationKeys.Email.IfUnfamiliar,
                LocalizationKeys.Email.BestRegards,
                LocalizationKeys.Email.Copyright,
                LocalizationKeys.Email.Hi,
                LocalizationKeys.Email.ThankYouJoining,
                LocalizationKeys.Email.AccountCreated,
                LocalizationKeys.Email.VerifyEmail,
                LocalizationKeys.Email.HelloGreeting,
                LocalizationKeys.Email.RecoveryCodeRequest,
                LocalizationKeys.Email.EnterCodeToVerify,
                LocalizationKeys.Email.CodeValidFor,
                LocalizationKeys.Email.FiveMinutes
            };

            return await _translationService.GetTranslations(translationKeys, language);
        }

        private async Task<EmailModel> CreateEmailModel(string title, string subtitle, string code, LanguageEnum language, Dictionary<string, string> translations, string? body = null)
        {
            return new EmailModel
            {
                Title = title,
                Subtitle = subtitle,
                Code = code,
                Body = body,
                Language = language,
                SeeOurText = translations[LocalizationKeys.Email.SeeOur],
                TermsOfUseText = translations[LocalizationKeys.Email.TermsOfUse],
                AndText = translations[LocalizationKeys.Email.And],
                PrivacyPolicyText = translations[LocalizationKeys.Email.PrivacyPolicy],
                IfUnfamiliarText = translations[LocalizationKeys.Email.IfUnfamiliar],
                BestRegardsText = translations[LocalizationKeys.Email.BestRegards],
                CopyrightText = translations[LocalizationKeys.Email.Copyright]
            };
        }

        private async Task SendEmailAsync(EmailModel emailModel, string email, string subject)
        {
            var parameters = new Dictionary<string, object?> { { "Model", emailModel } };

            Task.Run(async () =>
            {
                var html = await _razorRenderer.RenderAsync<EmailTemplate>(parameters);
                _emailSender.SendEmailAsync(new EmailMessage(To: email, Subject: subject, Html: html));
            });
        }
    }
}