using MUP_helper.Services;

namespace MUP_helper.ViewModels;

public sealed class MainViewModel : BaseViewModel
{
    private object _currentPage;

    public AppData Data { get; } = new();

    public HomeViewModel HomePage { get; }
    public TicketsViewModel TicketsPage { get; }
    public StatementsViewModel StatementsPage { get; }
    public DatabaseViewModel DatabasePage { get; }
    public SettingsViewModel SettingsPage { get; } = new();

    public object CurrentPage
    {
        get => _currentPage;
        private set => SetProperty(ref _currentPage, value);
    }

    public RelayCommand ShowHomeCommand { get; }
    public RelayCommand ShowTicketsCommand { get; }
    public RelayCommand ShowStatementsCommand { get; }
    public RelayCommand ShowDatabaseCommand { get; }
    public RelayCommand ShowSettingsCommand { get; }

    public MainViewModel()
    {
        TicketsPage = new TicketsViewModel(Data);
        StatementsPage = new StatementsViewModel(Data);
        DatabasePage = new DatabaseViewModel(Data);

        HomePage = new HomeViewModel(
            openTickets: () => CurrentPage = TicketsPage,
            openStatements: () => CurrentPage = StatementsPage,
            openStudents: () => OpenDatabaseTab(DatabaseViewModel.StudentsTab),
            openDisciplines: () => OpenDatabaseTab(DatabaseViewModel.DisciplinesTab));

        _currentPage = HomePage;

        ShowHomeCommand = new RelayCommand(() => CurrentPage = HomePage);
        ShowTicketsCommand = new RelayCommand(() => CurrentPage = TicketsPage);
        ShowStatementsCommand = new RelayCommand(() => CurrentPage = StatementsPage);
        ShowDatabaseCommand = new RelayCommand(() => CurrentPage = DatabasePage);
        ShowSettingsCommand = new RelayCommand(() => CurrentPage = SettingsPage);
    }

    private void OpenDatabaseTab(int tabIndex)
    {
        DatabasePage.SelectedTabIndex = tabIndex;
        CurrentPage = DatabasePage;
    }
}
