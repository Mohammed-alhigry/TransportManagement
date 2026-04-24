using System.Drawing;

namespace TransportManagement.Helpers
{
    public static class AppTheme
    {
        // Dark Mode State
        public static bool IsDarkMode { get; set; } = false;

        // Primary Branding Colors
        public static Color PrimaryColor = ColorTranslator.FromHtml("#2563EB"); // Modern Blue
        public static Color SecondaryColor = ColorTranslator.FromHtml("#10B981"); // Emerald
        public static Color AccentColor = ColorTranslator.FromHtml("#F59E0B"); // Amber

        // Background & Surface
        public static Color Background => IsDarkMode ? ColorTranslator.FromHtml("#0F172A") : ColorTranslator.FromHtml("#F8FAFC");
        public static Color Surface => IsDarkMode ? ColorTranslator.FromHtml("#1E293B") : Color.White;
        
        // Text Colors
        public static Color TextPrimary => IsDarkMode ? ColorTranslator.FromHtml("#F8FAFC") : ColorTranslator.FromHtml("#0F172A");
        public static Color TextSecondary => IsDarkMode ? ColorTranslator.FromHtml("#94A3B8") : ColorTranslator.FromHtml("#64748B");

        // Status Colors
        public static Color Success = ColorTranslator.FromHtml("#10B981");
        public static Color Error = ColorTranslator.FromHtml("#EF4444");
        public static Color Warning = ColorTranslator.FromHtml("#F59E0B");
        public static Color Info = ColorTranslator.FromHtml("#3B82F6");

        public static void ToggleTheme()
        {
            IsDarkMode = !IsDarkMode;
        }
    }
}
