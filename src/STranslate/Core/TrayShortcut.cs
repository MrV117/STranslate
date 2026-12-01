namespace STranslate.Core;

public enum TrayShortcutAction
{
    Ocr,
    ImageTranslate,
    ScreenshotTranslate,
    QrCode
}

public sealed record TrayShortcut(
    TrayShortcutAction Action,
    string? Name = null,
    string? OcrServiceId = null,
    string? TranslateServiceId = null)
{
    internal string GetDisplayName(Internationalization i18n)
        => string.IsNullOrWhiteSpace(Name) ? i18n.GetTranslation(GetActionResourceKey(Action)) : Name;

    internal static string GetActionResourceKey(TrayShortcutAction action) => action switch
    {
        TrayShortcutAction.ImageTranslate => "ImageTranslate",
        TrayShortcutAction.ScreenshotTranslate => "Hotkey_ScreenshotTranslate",
        TrayShortcutAction.QrCode => "QrCode",
        _ => "Ocr"
    };
}
