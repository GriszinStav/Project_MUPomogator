using System.Collections.ObjectModel;
using MUP_helper.Models;
using MUP_helper.Services;

namespace MUP_helper.ViewModels;

public sealed class TicketsViewModel : BaseViewModel
{
    private readonly AppData _data;
    private ExamTicket? _selectedTicket;
    private int _nextNumber = 1;

    public IReadOnlyList<string> ReviewerOptions { get; } = new[]
    {
        "на заседании ПЦК профильных дисциплин",
        "на заседании ПЦК общеобразовательных дисциплин",
        "на заседании ПЦК информационных технологий",
        "на заседании методического совета"
    };

    public IReadOnlyList<string> ApproverOptions { get; } = new[]
    {
        "Руководитель учебной части",
        "Заместитель директора по учебной работе",
        "Заведующий отделением"
    };

    public IReadOnlyList<string> DisciplineOptions => _data.DisciplineNames;

    public ObservableCollection<ExamTicket> Tickets { get; } = new();

    public ExamTicket? SelectedTicket
    {
        get => _selectedTicket;
        set
        {
            if (SetProperty(ref _selectedTicket, value))
                DeleteTicketCommand.NotifyCanExecuteChanged();
        }
    }

    public RelayCommand AddTicketCommand { get; }
    public RelayCommand DeleteTicketCommand { get; }

    public TicketsViewModel(AppData data)
    {
        _data = data;
        _data.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(AppData.DisciplineNames))
                OnPropertyChanged(nameof(DisciplineOptions));
        };

        AddTicketCommand = new RelayCommand(AddTicket);
        DeleteTicketCommand = new RelayCommand(
            async () => await DeleteSelectedTicketAsync(),
            () => SelectedTicket is not null);

        // Изменили максимум вопросов в настройках - обновляем уже созданные билеты.
        TicketLimits.Changed += () =>
        {
            foreach (var ticket in Tickets)
                ticket.RefreshLimits();
        };
    }

    private void AddTicket()
    {
        var previous = Tickets.LastOrDefault();

        var ticket = new ExamTicket { Number = _nextNumber++ };

        if (previous is not null)
        {
            ticket.OrganizationName = previous.OrganizationName;
            ticket.ReviewedBy = previous.ReviewedBy;
            ticket.ProtocolNumber = previous.ProtocolNumber;
            ticket.ReviewDate = previous.ReviewDate;
            ticket.ApprovedBy = previous.ApprovedBy;
            ticket.ApproverName = previous.ApproverName;
            ticket.Discipline = previous.Discipline;
            ticket.Topic = previous.Topic;
            ticket.Date = previous.Date;
            ticket.TeacherName = previous.TeacherName;
        }

        Tickets.Add(ticket);
        SelectedTicket = ticket;
    }

    private async Task DeleteSelectedTicketAsync()
    {
        var ticket = SelectedTicket;
        if (ticket is null)
            return;

        var confirmed = await MessageDialog.ConfirmAsync(
            MessageDialog.MainWindow,
            "Удаление билета",
            $"Вы точно хотите удалить билет №{ticket.Number}?");

        if (!confirmed)
            return;

        Tickets.Remove(ticket);

        if (ReferenceEquals(SelectedTicket, ticket))
            SelectedTicket = null;
    }
}
