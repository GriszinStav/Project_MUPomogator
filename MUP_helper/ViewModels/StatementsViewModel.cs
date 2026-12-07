using System.Collections.ObjectModel;
using System.ComponentModel;
using MUP_helper.Models;
using MUP_helper.Services;

namespace MUP_helper.ViewModels;

public sealed class StatementsViewModel : BaseViewModel
{
    private ExamStatement? _selectedStatement;

    public StatementsViewModel(AppData data)
    {
        Data = data;

        AddStatementCommand = new RelayCommand(AddStatement);
        DeleteStatementCommand = new RelayCommand(
            async () => await DeleteSelectedStatementAsync(),
            () => SelectedStatement is not null);
        FillFromDatabaseCommand = new RelayCommand(
            FillFromDatabase,
            () => SelectedStatement is not null);
    }

    public AppData Data { get; }

    public ObservableCollection<ExamStatement> Statements { get; } = new();

    public ExamStatement? SelectedStatement
    {
        get => _selectedStatement;
        set
        {
            if (SetProperty(ref _selectedStatement, value))
            {
                DeleteStatementCommand.NotifyCanExecuteChanged();
                FillFromDatabaseCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public RelayCommand AddStatementCommand { get; }
    public RelayCommand DeleteStatementCommand { get; }
    public RelayCommand FillFromDatabaseCommand { get; }

    private void AddStatement()
    {
        var previous = Statements.LastOrDefault();
        var statement = new ExamStatement();

        if (previous is not null)
        {
            statement.OrganizationName = previous.OrganizationName;
            statement.AcademicYear = previous.AcademicYear;
            statement.Semester = previous.Semester;
            statement.TeacherName = previous.TeacherName;
            statement.Date = previous.Date;
        }
        else
        {
            var now = DateTimeOffset.Now;
            statement.AcademicYear = now.Month >= 9
                ? $"{now.Year}-{now.Year + 1}"
                : $"{now.Year - 1}-{now.Year}";
        }

        WatchRows(statement);

        Statements.Add(statement);
        SelectedStatement = statement;
    }

    /// <summary>
    /// Если в строке ведомости ввели (или выбрали из подсказки) ФИО студента из базы,
    /// а номер зачётной книжки пуст, подставляем номер из базы.
    /// </summary>
    private void WatchRows(ExamStatement statement)
    {
        foreach (var row in statement.Rows)
            row.PropertyChanged += OnRowChanged;

        statement.Rows.CollectionChanged += (_, e) =>
        {
            if (e.OldItems is not null)
                foreach (var row in e.OldItems.OfType<StatementRow>())
                    row.PropertyChanged -= OnRowChanged;

            if (e.NewItems is not null)
                foreach (var row in e.NewItems.OfType<StatementRow>())
                    row.PropertyChanged += OnRowChanged;
        };
    }

    private void OnRowChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(StatementRow.FullName)
            || sender is not StatementRow row
            || !string.IsNullOrWhiteSpace(row.RecordBookNumber))
        {
            return;
        }

        var name = row.FullName.Trim();
        if (name.Length == 0)
            return;

        // Подставляем только при однозначном совпадении: двух тёзок не путаем.
        var matches = Data.Students
            .Where(student => !string.IsNullOrWhiteSpace(student.RecordBookNumber)
                              && string.Equals(student.FullName.Trim(), name, StringComparison.OrdinalIgnoreCase))
            .Take(2)
            .ToList();

        if (matches.Count == 1)
            row.RecordBookNumber = matches[0].RecordBookNumber;
    }

    private async Task DeleteSelectedStatementAsync()
    {
        var statement = SelectedStatement;
        if (statement is null)
            return;

        var confirmed = await MessageDialog.ConfirmAsync(
            MessageDialog.MainWindow,
            "Удаление ведомости",
            "Вы точно хотите удалить ведомость?");

        if (!confirmed)
            return;

        Statements.Remove(statement);

        if (ReferenceEquals(SelectedStatement, statement))
            SelectedStatement = null;
    }

    private void FillFromDatabase()
    {
        var statement = SelectedStatement;
        if (statement is null)
            return;

        var groupName = statement.GroupName.Trim();

        var group = Data.Groups.FirstOrDefault(item =>
            string.Equals(item.Name.Trim(), groupName, StringComparison.OrdinalIgnoreCase));

        if (group is not null)
        {
            statement.Specialty = group.Specialty;

            var students = Data.Students
                .Where(student => string.Equals(student.GroupName.Trim(), groupName,
                    StringComparison.OrdinalIgnoreCase))
                .OrderBy(student => student.FullName)
                .Select(student => (student.FullName, student.RecordBookNumber))
                .ToList();

            statement.ReplaceRows(students);
        }

        var disciplineName = statement.Discipline.Trim();

        var discipline = Data.Disciplines.FirstOrDefault(item =>
            string.Equals(item.Name.Trim(), disciplineName, StringComparison.OrdinalIgnoreCase));

        if (discipline is not null)
            statement.TotalHours = discipline.TotalHours;
    }
}
