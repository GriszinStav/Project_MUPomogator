using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;

namespace MUP_helper.Services;

public static class MessageDialog
{
    public static Window? MainWindow =>
        (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;

    /// <summary>Спрашивает «Да / Нет». Закрытие окна крестиком считается ответом «Нет».</summary>
    public static async Task<bool> ConfirmAsync(
        Window? owner,
        string title,
        string message,
        string yesText = "Да",
        string noText = "Нет")
    {
        if (owner is null)
            return false;

        var yesButton = new Button
        {
            Content = yesText,
            MinWidth = 90,
            HorizontalContentAlignment = HorizontalAlignment.Center
        };

        var noButton = new Button
        {
            Content = noText,
            MinWidth = 90,
            HorizontalContentAlignment = HorizontalAlignment.Center
        };

        var dialog = new Window
        {
            Title = title,
            Width = 420,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel
            {
                Margin = new Thickness(20),
                Spacing = 18,
                Children =
                {
                    new TextBlock { Text = message, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                    new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        HorizontalAlignment = HorizontalAlignment.Right,
                        Spacing = 10,
                        Children = { yesButton, noButton }
                    }
                }
            }
        };

        yesButton.Click += (_, _) => dialog.Close(true);
        noButton.Click += (_, _) => dialog.Close(false);

        // Фокус на «Нет», чтобы случайный Enter не удалил запись.
        dialog.Opened += (_, _) => noButton.Focus();

        return await dialog.ShowDialog<bool>(owner);
    }

    public static async Task ShowAsync(Window? owner, string title, string message)
    {
        var okButton = new Button
        {
            Content = "OK",
            MinWidth = 90,
            HorizontalAlignment = HorizontalAlignment.Right,
            HorizontalContentAlignment = HorizontalAlignment.Center
        };

        var dialog = new Window
        {
            Title = title,
            Width = 460,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel
            {
                Margin = new Thickness(20),
                Spacing = 18,
                Children =
                {
                    new TextBlock { Text = message, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                    okButton
                }
            }
        };

        okButton.Click += (_, _) => dialog.Close();

        if (owner is null)
            dialog.Show();
        else
            await dialog.ShowDialog(owner);
    }
}