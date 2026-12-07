namespace MUP_helper.ViewModels;

public sealed class HomeViewModel : BaseViewModel
{
    public HomeViewModel(Action openTickets, Action openStatements, Action openStudents, Action openDisciplines)
    {
        OpenTicketsCommand = new RelayCommand(openTickets);
        OpenStatementsCommand = new RelayCommand(openStatements);
        OpenStudentsCommand = new RelayCommand(openStudents);
        OpenDisciplinesCommand = new RelayCommand(openDisciplines);
    }

    public string WelcomeMessage => "Добро пожаловать!";
    public string Description => "МУПомогатор — рабочее пространство";

    public RelayCommand OpenTicketsCommand { get; }
    public RelayCommand OpenStatementsCommand { get; }
    public RelayCommand OpenStudentsCommand { get; }
    public RelayCommand OpenDisciplinesCommand { get; }
}
