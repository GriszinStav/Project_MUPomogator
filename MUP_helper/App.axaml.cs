using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MUP_helper.Services;
using MUP_helper.Services.Storage;
using MUP_helper.ViewModels;
using MUP_helper.Views;

namespace MUP_helper;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var viewModel = new MainViewModel();

            // Загружаем сохранённые данные до показа окна.
            var store = new DataStore(viewModel);
            var error = store.Start();

            var window = new MainWindow(viewModel);
            desktop.MainWindow = window;

            // Окна уже закрыты, диалоги не нужны: просто дописываем последние правки.
            desktop.Exit += (_, _) => store.SaveNow(report: false);

            if (error is not null)
                window.Opened += (_, _) => _ = MessageDialog.ShowAsync(window, "Не удалось открыть базу данных", error);
        }

        base.OnFrameworkInitializationCompleted();
    }
}
