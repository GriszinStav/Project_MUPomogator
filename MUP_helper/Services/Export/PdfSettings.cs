using QuestPDF.Infrastructure;

namespace MUP_helper.Services.Export;

internal static class PdfSettings
{
    private static bool _applied;

    public static void Apply()
    {
        if (_applied)
            return;

        QuestPDF.Settings.License = LicenseType.Community;

        // С QuestPDF 2026.9.0 системные шрифты отключены по умолчанию.
        // Включаем их, чтобы находился Times New Roman из Windows.
        QuestPDF.Settings.UseSystemFonts = true;

        // Если ни одного шрифта из списка нет - не падаем, а берём доступный.
        QuestPDF.Settings.ThrowOnMissingFontFamilies = false;

        _applied = true;
    }
}
