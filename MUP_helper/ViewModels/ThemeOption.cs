using Avalonia.Media;
using Avalonia.Styling;

namespace MUP_helper.ViewModels;

public sealed record ThemeOption(
    string Title,
    string Description,
    ThemeVariant Variant,
    IBrush PreviewBackground,
    IBrush PreviewAccent);