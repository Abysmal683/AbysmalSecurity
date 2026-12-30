using Abysmal.Framework.Localization;

namespace Abysmal.Security.UI
{
    /// <summary>Keyed UI text with an English fallback for missing translations.</summary>
    public static class AbysmalSecurityText
    {
        public static string T(string key, string fallback) => AbysmalFrameworkText.T(key, fallback);
    }
}
