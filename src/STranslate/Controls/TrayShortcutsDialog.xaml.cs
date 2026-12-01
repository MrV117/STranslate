using CommunityToolkit.Mvvm.ComponentModel;
using iNKORE.UI.WPF.Modern.Controls;
using STranslate.Core;
using STranslate.Plugin;
using STranslate.Services;
using System.Collections.ObjectModel;
using System.Windows;

namespace STranslate.Controls;

public partial class TrayShortcutsDialog : ContentDialog
{
    private readonly ObservableCollection<TrayShortcutDraft> _shortcuts;
    private readonly OcrService _ocrService;
    private readonly TranslateService _translateService;
    private readonly Internationalization _i18n;

    public TrayShortcutsDialog(Settings settings, OcrService ocrService, TranslateService translateService, Internationalization i18n)
    {
        _ocrService = ocrService;
        _translateService = translateService;
        _i18n = i18n;
        _shortcuts = new((settings.TrayShortcuts ?? []).Select(CreateDraft));

        InitializeComponent();
        ShortcutList.ItemsSource = _shortcuts;
        if (_shortcuts.Count > 0)
            ShortcutList.SelectedIndex = 0;
    }

    internal TrayShortcut[] GetShortcuts() => _shortcuts.Select(shortcut => shortcut.ToShortcut()).ToArray();

    private TrayShortcutDraft CreateDraft(TrayShortcut shortcut)
        => new(shortcut, _ocrService, _translateService, _i18n);

    private void AddShortcut(object sender, RoutedEventArgs e)
    {
        var shortcut = CreateDraft(new(TrayShortcutAction.Ocr));
        _shortcuts.Add(shortcut);
        ShortcutList.SelectedItem = shortcut;
        ShortcutList.ScrollIntoView(shortcut);
    }

    private void RemoveShortcut(object sender, RoutedEventArgs e)
    {
        var index = ShortcutList.SelectedIndex;
        if (index < 0)
            return;

        _shortcuts.RemoveAt(index);
        ShortcutList.SelectedIndex = Math.Min(index, _shortcuts.Count - 1);
    }

    private void MoveShortcutUp(object sender, RoutedEventArgs e) => MoveShortcut(-1);

    private void MoveShortcutDown(object sender, RoutedEventArgs e) => MoveShortcut(1);

    private void MoveShortcut(int offset)
    {
        var index = ShortcutList.SelectedIndex;
        var target = index + offset;
        if (index < 0 || target < 0 || target >= _shortcuts.Count)
            return;

        _shortcuts.Move(index, target);
        ShortcutList.SelectedIndex = target;
        ShortcutList.ScrollIntoView(ShortcutList.SelectedItem);
    }
}

internal sealed partial class TrayShortcutDraft : ObservableObject
{
    private readonly Internationalization _i18n;
    private readonly OcrService _ocrService;

    public TrayShortcutDraft(TrayShortcut shortcut, OcrService ocrService, TranslateService translateService, Internationalization i18n)
    {
        _i18n = i18n;
        _ocrService = ocrService;
        Actions = Enum.GetValues<TrayShortcutAction>()
            .Select(action => new Choice<TrayShortcutAction>(action, i18n.GetTranslation(TrayShortcut.GetActionResourceKey(action))))
            .ToArray();
        Action = shortcut.Action;
        Name = shortcut.Name;
        OcrServiceId = shortcut.OcrServiceId ?? string.Empty;
        TranslateServiceId = shortcut.TranslateServiceId ?? string.Empty;
        OcrChoices = GetOcrChoices(OcrServiceId);
        TranslateChoices = CreateServiceChoices(translateService.Services.Where(service => service.Plugin is ITranslatePlugin), TranslateServiceId);
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplayName), nameof(OcrVisibility), nameof(TranslateVisibility))]
    public partial TrayShortcutAction Action { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplayName))]
    public partial string? Name { get; set; }

    [ObservableProperty] public partial string? OcrServiceId { get; set; }
    [ObservableProperty] public partial string? TranslateServiceId { get; set; }
    [ObservableProperty] public partial IReadOnlyList<Choice<string>> OcrChoices { get; set; } = [];

    public IReadOnlyList<Choice<TrayShortcutAction>> Actions { get; }
    public IReadOnlyList<Choice<string>> TranslateChoices { get; }
    public string DisplayName => ToShortcut().GetDisplayName(_i18n);
    public Visibility OcrVisibility => Action == TrayShortcutAction.QrCode ? Visibility.Collapsed : Visibility.Visible;
    public Visibility TranslateVisibility => Action == TrayShortcutAction.ImageTranslate ? Visibility.Visible : Visibility.Collapsed;

    partial void OnActionChanged(TrayShortcutAction value)
    {
        OcrChoices = GetOcrChoices(null);
        OcrServiceId = string.Empty;
        TranslateServiceId = string.Empty;
    }

    private IReadOnlyList<Choice<string>> GetOcrChoices(string? selectedId)
        => CreateServiceChoices(Action == TrayShortcutAction.ImageTranslate
            ? _ocrService.GetImageTranslateOcrServices()
            : _ocrService.Services, selectedId);

    private IReadOnlyList<Choice<string>> CreateServiceChoices(IEnumerable<Service> services, string? selectedId)
    {
        var choices = new List<Choice<string>> { new(string.Empty, _i18n.GetTranslation("TrayShortcutFollowDefault")) };
        choices.AddRange(services.Select(service => new Choice<string>(service.ServiceID, service.DisplayName)));
        if (!string.IsNullOrEmpty(selectedId) && !choices.Any(choice => choice.Value == selectedId))
            choices.Add(new(selectedId, _i18n.GetTranslation("TrayShortcutUnavailableService")));
        return choices;
    }

    internal TrayShortcut ToShortcut() => new(
        Action,
        string.IsNullOrWhiteSpace(Name) ? null : Name.Trim(),
        Action != TrayShortcutAction.QrCode && !string.IsNullOrEmpty(OcrServiceId) ? OcrServiceId : null,
        Action == TrayShortcutAction.ImageTranslate && !string.IsNullOrEmpty(TranslateServiceId) ? TranslateServiceId : null);

    internal sealed record Choice<T>(T Value, string Display);
}
