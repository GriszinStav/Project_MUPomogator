using System.Collections.ObjectModel;
using MUP_helper.ViewModels;

namespace MUP_helper.Models;

public sealed class ExamTicket : ObservableObject
{
    public const int MinTheory = TicketLimits.MinTheory;
    public const int MinPractice = TicketLimits.MinPractice;

    // Максимумы задаются в настройках программы.
    public static int MaxTheory => TicketLimits.MaxTheory;
    public static int MaxPractice => TicketLimits.MaxPractice;

    private int _number = 1;
    private string _organizationName =
        "Автономная некоммерческая организация профессиональная образовательная организация Московский Международный Колледж Цифровых Технологий «Академия ТОП»";
    // Всё, кроме дат и ФИО, заполнено по умолчанию, как в реальных билетах.
    private string _reviewedBy = "на заседании ПЦК профильных дисциплин";
    private string _protocolNumber = "2";
    private DateTimeOffset? _reviewDate;
    private string _approvedBy = "Руководитель учебной части";
    private string _approverName = "";
    private string _discipline = "";
    private string _topic = "";
    private DateTimeOffset? _date;
    private string _teacherName = "";

    public ExamTicket()
    {
        AddTheoryCommand = new RelayCommand(
            () => TheoryQuestions.Add(new TicketQuestion()),
            () => TheoryQuestions.Count < MaxTheory);

        AddPracticeCommand = new RelayCommand(
            () => PracticeQuestions.Add(new TicketQuestion()),
            () => PracticeQuestions.Count < MaxPractice);

        RemoveQuestionCommand = new RelayCommand<TicketQuestion>(question =>
        {
            if (question is null) return;
            if (!TheoryQuestions.Remove(question))
                PracticeQuestions.Remove(question);
        });

        TheoryQuestions.CollectionChanged += (_, _) => OnQuestionsChanged();
        PracticeQuestions.CollectionChanged += (_, _) => OnQuestionsChanged();
    }

    public int Number
    {
        get => _number;
        set => SetField(ref _number, value);
    }

    public string OrganizationName
    {
        get => _organizationName;
        set => SetField(ref _organizationName, value);
    }

    public string ReviewedBy
    {
        get => _reviewedBy;
        set => SetField(ref _reviewedBy, value);
    }

    public string ProtocolNumber
    {
        get => _protocolNumber;
        set
        {
            if (SetField(ref _protocolNumber, value))
                OnPropertyChanged(nameof(ProtocolText));
        }
    }

    public string ProtocolText =>
        $"Протокол № {(string.IsNullOrWhiteSpace(ProtocolNumber) ? "___" : ProtocolNumber.Trim())}";

    /// <summary>Дата заседания комиссии («Рассмотрено»).</summary>
    public DateTimeOffset? ReviewDate
    {
        get => _reviewDate;
        set
        {
            if (SetField(ref _reviewDate, value))
                OnPropertyChanged(nameof(ReviewDateText));
        }
    }

    public string ReviewDateText => "от " + DateFormatter.Format(ReviewDate);

    public string ChairmanLine => "Председатель ______________";

    public string ApprovedBy
    {
        get => _approvedBy;
        set => SetField(ref _approvedBy, value);
    }

    /// <summary>ФИО того, кто согласовал (подпись справа внизу блока «Согласовано»).</summary>
    public string ApproverName
    {
        get => _approverName;
        set
        {
            if (SetField(ref _approverName, value))
                OnPropertyChanged(nameof(ApproverLine));
        }
    }

    public string ApproverLine => string.IsNullOrWhiteSpace(ApproverName)
        ? "______________"
        : $"______________ {ApproverName.Trim()}";

    public string Discipline
    {
        get => _discipline;
        set
        {
            if (SetField(ref _discipline, value))
                OnPropertyChanged(nameof(DisplayDiscipline));
        }
    }

    public string DisplayDiscipline =>
        string.IsNullOrWhiteSpace(Discipline) ? "Дисциплина не указана" : Discipline;

    public string Topic
    {
        get => _topic;
        set => SetField(ref _topic, value);
    }

    /// <summary>Дата согласования («Согласовано»).</summary>
    public DateTimeOffset? Date
    {
        get => _date;
        set
        {
            if (SetField(ref _date, value))
                OnPropertyChanged(nameof(DateText));
        }
    }

    public string DateText => DateFormatter.Format(Date);

    public string TeacherName
    {
        get => _teacherName;
        set => SetField(ref _teacherName, value);
    }

    public ObservableCollection<TicketQuestion> TheoryQuestions { get; } = new();
    public ObservableCollection<TicketQuestion> PracticeQuestions { get; } = new();

    public string TheoryCountText => $"{TheoryQuestions.Count} из {MaxTheory} (минимум {MinTheory})";
    public string PracticeCountText => $"{PracticeQuestions.Count} из {MaxPractice} (минимум {MinPractice})";

    public bool HasTheory => TheoryQuestions.Count > 0;
    public bool HasPractice => PracticeQuestions.Count > 0;

    public bool IsComplete =>
        TheoryQuestions.Count >= MinTheory && PracticeQuestions.Count >= MinPractice;

    public RelayCommand AddTheoryCommand { get; }
    public RelayCommand AddPracticeCommand { get; }
    public RelayCommand<TicketQuestion> RemoveQuestionCommand { get; }

    private void OnQuestionsChanged()
    {
        var n = 1;
        foreach (var q in TheoryQuestions) q.Number = n++;
        foreach (var q in PracticeQuestions) q.Number = n++;

        OnPropertyChanged(nameof(TheoryCountText));
        OnPropertyChanged(nameof(PracticeCountText));
        OnPropertyChanged(nameof(IsComplete));
        OnPropertyChanged(nameof(HasTheory));
        OnPropertyChanged(nameof(HasPractice));
        AddTheoryCommand.NotifyCanExecuteChanged();
        AddPracticeCommand.NotifyCanExecuteChanged();
    }

    /// <summary>Вызывается, когда в настройках изменили максимум вопросов.</summary>
    public void RefreshLimits()
    {
        OnPropertyChanged(nameof(TheoryCountText));
        OnPropertyChanged(nameof(PracticeCountText));
        AddTheoryCommand.NotifyCanExecuteChanged();
        AddPracticeCommand.NotifyCanExecuteChanged();
    }

    public override string ToString() => $"Билет №{Number}";
}
