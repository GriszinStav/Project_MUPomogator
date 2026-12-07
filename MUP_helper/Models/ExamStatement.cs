using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using MUP_helper.ViewModels;

namespace MUP_helper.Models;

public sealed class ExamStatement : ObservableObject
{
    public const int MinPrintRows = 10;

    private readonly HashSet<StatementRow> _tracked = new();

    private string _organizationName =
        "Автономная некоммерческая организация профессиональная образовательная организация Московский Международный Колледж Цифровых Технологий «Академия ТОП»";
    private string _academicYear = "";
    private string _semester = "I";
    private string _groupName = "";
    private string _specialty = "";
    private string _discipline = "";
    private string _totalHours = "";
    private string _teacherName = "";
    private DateTimeOffset? _date = DateTimeOffset.Now;
    private string _notAdmitted = "0";

    public ExamStatement()
    {
        AddRowCommand = new RelayCommand(() => Rows.Add(new StatementRow()));
        RemoveRowCommand = new RelayCommand<StatementRow>(row =>
        {
            if (row is not null)
                Rows.Remove(row);
        });

        Rows.CollectionChanged += OnRowsChanged;
    }

    public static IReadOnlyList<string> SemesterOptions { get; } =
        new[] { "I", "II", "III", "IV", "V", "VI", "VII", "VIII" };

    public string OrganizationName
    {
        get => _organizationName;
        set => SetField(ref _organizationName, value);
    }

    public string AcademicYear
    {
        get => _academicYear;
        set => SetField(ref _academicYear, value);
    }

    public string Semester
    {
        get => _semester;
        set => SetField(ref _semester, value);
    }

    /// <summary>
    /// Выбора нет: в ведомости печатаются оба варианта, нужный подчёркивают вручную после печати.
    /// </summary>
    public string AttestationForm => "дифференцированный зачет / экзамен";

    public string GroupName
    {
        get => _groupName;
        set
        {
            if (SetField(ref _groupName, value))
                OnPropertyChanged(nameof(DisplayTitle));
        }
    }

    public string Specialty
    {
        get => _specialty;
        set => SetField(ref _specialty, value);
    }

    public string Discipline
    {
        get => _discipline;
        set
        {
            if (SetField(ref _discipline, value))
                OnPropertyChanged(nameof(DisplayTitle));
        }
    }

    public string TotalHours
    {
        get => _totalHours;
        set => SetField(ref _totalHours, value);
    }

    public string TeacherName
    {
        get => _teacherName;
        set
        {
            if (SetField(ref _teacherName, value))
                OnPropertyChanged(nameof(TeacherShortName));
        }
    }

    public string TeacherShortName => NameFormatter.Short(TeacherName);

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

    public string NotAdmitted
    {
        get => _notAdmitted;
        set
        {
            if (SetField(ref _notAdmitted, value))
                OnPropertyChanged(nameof(CriteriaRows));
        }
    }

    public string DisplayTitle
    {
        get
        {
            var discipline = string.IsNullOrWhiteSpace(Discipline) ? "Дисциплина не указана" : Discipline;
            return string.IsNullOrWhiteSpace(GroupName) ? discipline : $"{discipline} — {GroupName}";
        }
    }

    public ObservableCollection<StatementRow> Rows { get; } = new();

    public IReadOnlyList<StatementRow> PrintRows
    {
        get
        {
            var list = new List<StatementRow>(Rows);
            for (var number = list.Count + 1; number <= MinPrintRows; number++)
                list.Add(new StatementRow { Number = number });
            return list;
        }
    }

    public int ExcellentCount => Rows.Count(row => row.Grade == "5");
    public int GoodCount => Rows.Count(row => row.Grade == "4");
    public int SatisfactoryCount => Rows.Count(row => row.Grade == "3");
    public int UnsatisfactoryCount => Rows.Count(row => row.Grade == "2");
    public int PresentCount => ExcellentCount + GoodCount + SatisfactoryCount + UnsatisfactoryCount;
    public int AbsentCount => Rows.Count(row => row.Grade == GradeScale.Absent);

    public string AbsentNames => string.Join(", ",
        Rows.Where(row => row.Grade == GradeScale.Absent)
            .Select(row => NameFormatter.Short(row.FullName)));

    public IReadOnlyList<StatementCriterion> CriteriaRows => new[]
    {
        new StatementCriterion("Количество обучающихся, присутствовавших на аттестации", PresentCount.ToString(), false),
        new StatementCriterion("Из них, получивших «отлично»", ExcellentCount.ToString(), false),
        new StatementCriterion("«хорошо»", GoodCount.ToString(), true),
        new StatementCriterion("«удовлетворительно»", SatisfactoryCount.ToString(), true),
        new StatementCriterion("«неудовлетворительно»", UnsatisfactoryCount.ToString(), true),
        new StatementCriterion("Количество неявившихся студентов", AbsentCount.ToString(), false),
        new StatementCriterion("Фамилия, инициалы студентов, не явившихся на аттестацию", AbsentNames, false),
        new StatementCriterion("Количество обучающихся, не допущенных к аттестации", NotAdmitted, false)
    };

    public RelayCommand AddRowCommand { get; }
    public RelayCommand<StatementRow> RemoveRowCommand { get; }

    public void ReplaceRows(IEnumerable<(string FullName, string RecordBookNumber)> students)
    {
        Rows.Clear();
        foreach (var (fullName, recordBookNumber) in students)
            Rows.Add(new StatementRow { FullName = fullName, RecordBookNumber = recordBookNumber });
    }

    private void OnRowsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        var current = Rows.ToHashSet();

        foreach (var removed in _tracked.Except(current).ToArray())
        {
            removed.PropertyChanged -= OnRowPropertyChanged;
            _tracked.Remove(removed);
        }

        foreach (var added in current.Except(_tracked).ToArray())
        {
            added.PropertyChanged += OnRowPropertyChanged;
            _tracked.Add(added);
        }

        for (var i = 0; i < Rows.Count; i++)
            Rows[i].Number = i + 1;

        OnPropertyChanged(nameof(PrintRows));
        RefreshStatistics();
    }

    private void OnRowPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(StatementRow.Grade) or nameof(StatementRow.FullName))
            RefreshStatistics();
    }

    private void RefreshStatistics()
    {
        OnPropertyChanged(nameof(ExcellentCount));
        OnPropertyChanged(nameof(GoodCount));
        OnPropertyChanged(nameof(SatisfactoryCount));
        OnPropertyChanged(nameof(UnsatisfactoryCount));
        OnPropertyChanged(nameof(PresentCount));
        OnPropertyChanged(nameof(AbsentCount));
        OnPropertyChanged(nameof(AbsentNames));
        OnPropertyChanged(nameof(CriteriaRows));
    }
}
