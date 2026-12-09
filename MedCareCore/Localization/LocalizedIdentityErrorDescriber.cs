using Microsoft.AspNetCore.Identity;

namespace MedCareCore.Localization
{
    /// <summary>ترجمة أكثر رسائل أخطاء الحسابات (Identity) شيوعاً</summary>
    public class LocalizedIdentityErrorDescriber : IdentityErrorDescriber
    {
        private static string T(string s) => JsonStringLocalizer.Translate(s);

        public override IdentityError DuplicateUserName(string userName) =>
            new() { Code = nameof(DuplicateUserName), Description = string.Format(T("The email '{0}' is already registered."), userName) };

        public override IdentityError DuplicateEmail(string email) =>
            new() { Code = nameof(DuplicateEmail), Description = string.Format(T("The email '{0}' is already registered."), email) };

        public override IdentityError InvalidEmail(string? email) =>
            new() { Code = nameof(InvalidEmail), Description = string.Format(T("The email '{0}' is invalid."), email) };

        public override IdentityError InvalidUserName(string? userName) =>
            new() { Code = nameof(InvalidUserName), Description = string.Format(T("The email '{0}' is invalid."), userName) };

        public override IdentityError PasswordTooShort(int length) =>
            new() { Code = nameof(PasswordTooShort), Description = string.Format(T("Password must be at least {0} characters."), length) };

        public override IdentityError PasswordRequiresDigit() =>
            new() { Code = nameof(PasswordRequiresDigit), Description = T("Password must contain at least one digit (0-9).") };
    }
}
