using STranslate.Core;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace STranslate.Tests;

public class ShortcutSettingsMigrationTests
{
    private static readonly JsonSerializerOptions Options = new()
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    [Theory]
    [InlineData(true, SelectionTranslationGesture.CtrlSameC)]
    [InlineData(false, SelectionTranslationGesture.Off)]
    public void MigratesLegacyCtrlCSetting(bool enabled, SelectionTranslationGesture expected)
    {
        var json = JsonSerializer.Serialize(new { CrosswordTranslateByCtrlSameC = enabled });
        using var settings = JsonSerializer.Deserialize<HotkeySettings>(json, Options)!;
        Assert.Equal(expected, settings.SelectionGesture);
        Assert.False(settings.CrosswordTranslateByCtrlSameC);
    }

    [Fact]
    public void MigratesVisibleTrayActionsInTheirOriginalOrder()
    {
        const string json = """
            {
              "ShowScreenshotItemInNotifyIconMenu": true,
              "ShowImageTranslateItemInNotifyIconMenu": true,
              "ShowOcrItemInNotifyIconMenu": true,
              "ShowQrCodeItemInNotifyIconMenu": true
            }
            """;

        var settings = JsonSerializer.Deserialize<Settings>(json, Options)!;
        Assert.Equal(
            [
                new TrayShortcut(TrayShortcutAction.ScreenshotTranslate),
                new TrayShortcut(TrayShortcutAction.ImageTranslate),
                new TrayShortcut(TrayShortcutAction.Ocr),
                new TrayShortcut(TrayShortcutAction.QrCode)
            ],
            settings.TrayShortcuts);
    }

    [Fact]
    public void ExplicitlyClearedTrayMenuDoesNotRestoreOldActions()
    {
        const string json = """{"TrayShortcuts":[],"ShowOcrItemInNotifyIconMenu":true}""";
        var settings = JsonSerializer.Deserialize<Settings>(json, Options)!;

        Assert.Empty(settings.TrayShortcuts!);
        Assert.False(settings.ShowOcrItemInNotifyIconMenu);
    }

    [Fact]
    public void MultipleShortcutBindingsDeserializeWithoutChangingEitherService()
    {
        const string json = """
            {
              "TrayShortcuts": [
                { "Action":"ocr", "Name":"Local OCR", "OcrServiceId":"local-instance" },
                { "Action":"ocr", "Name":"Cloud OCR", "OcrServiceId":"cloud-instance" },
                { "Action":"imageTranslate", "OcrServiceId":"box-instance", "TranslateServiceId":"translation-instance" }
              ]
            }
            """;

        var settings = JsonSerializer.Deserialize<Settings>(json, Options)!;
        Assert.Equal(
            [
                new TrayShortcut(TrayShortcutAction.Ocr, "Local OCR", "local-instance"),
                new TrayShortcut(TrayShortcutAction.Ocr, "Cloud OCR", "cloud-instance"),
                new TrayShortcut(TrayShortcutAction.ImageTranslate, OcrServiceId: "box-instance", TranslateServiceId: "translation-instance")
            ],
            settings.TrayShortcuts);
    }
}
