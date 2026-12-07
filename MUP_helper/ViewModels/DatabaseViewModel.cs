using System.Collections.ObjectModel;
using MUP_helper.Models;
using MUP_helper.Services;

namespace MUP_helper.ViewModels;

public sealed class DatabaseViewModel : BaseViewModel
{
    public const int StudentsTab = 0;
    public const int GroupsTab = 1;
    public const int DisciplinesTab = 2;
    public const int TeachersTab = 3;

    private int _selectedTabIndex;

    public DatabaseViewModel(AppData data)
    {
        Data = data;

        // Новые записи сразу открыты для редактирования, сохранённые - заблокированы.
        AddStudentCommand = new RelayCommand(() =>
        {
            var student = new Student { GroupName = Data.Groups.LastOrDefault()?.Name ?? "" };
            student.StartNew();
            Data.Students.Add(student);
        });
        RemoveStudentCommand = new RelayCommand<Student>(async student =>
        {
            if (student is not null && await ConfirmDeleteAsync())
                Data.Students.Remove(student);
        });

        AddGroupCommand = new RelayCommand(() =>
        {
            var group = new StudyGroup();
            group.StartNew();
            Data.Groups.Add(group);
        });
        RemoveGroupCommand = new RelayCommand<StudyGroup>(async group =>
        {
            if (group is not null && await ConfirmDeleteAsync())
                Data.Groups.Remove(group);
        });

        AddDisciplineCommand = new RelayCommand(() =>
        {
            var discipline = new Discipline();
            discipline.StartNew();
            Data.Disciplines.Add(discipline);
        });
        RemoveDisciplineCommand = new RelayCommand<Discipline>(async discipline =>
        {
            if (discipline is not null && await ConfirmDeleteAsync())
                Data.Disciplines.Remove(discipline);
        });

        AddTeacherCommand = new RelayCommand(() =>
        {
            var teacher = new Teacher();
            teacher.StartNew();
            Data.Teachers.Add(teacher);
        });
        RemoveTeacherCommand = new RelayCommand<Teacher>(async teacher =>
        {
            if (teacher is not null && await ConfirmDeleteAsync())
                Data.Teachers.Remove(teacher);
        });

        // Карандаш, галочка и крестик при редактировании работают сразу для всех четырёх справочников.
        BeginEditCommand = new RelayCommand<EditableObject>(item => item?.BeginEdit());
        CommitEditCommand = new RelayCommand<EditableObject>(item => item?.CommitEdit());
        CancelEditCommand = new RelayCommand<EditableObject>(CancelEdit);
    }

    /// <summary>Отменяет правку; только что созданную и неподтверждённую запись убирает совсем.</summary>
    private void CancelEdit(EditableObject? item)
    {
        if (item is null)
            return;

        if (!item.IsNew)
        {
            item.CancelEdit();
            return;
        }

        switch (item)
        {
            case Student student: Data.Students.Remove(student); break;
            case StudyGroup group: Data.Groups.Remove(group); break;
            case Discipline discipline: Data.Disciplines.Remove(discipline); break;
            case Teacher teacher: Data.Teachers.Remove(teacher); break;
        }
    }

    private static Task<bool> ConfirmDeleteAsync() =>
        MessageDialog.ConfirmAsync(MessageDialog.MainWindow, "Удаление записи", "Вы точно хотите удалить запись?");

    public AppData Data { get; }

    public ObservableCollection<Student> Students => Data.Students;
    public ObservableCollection<StudyGroup> Groups => Data.Groups;
    public ObservableCollection<Discipline> Disciplines => Data.Disciplines;
    public ObservableCollection<Teacher> Teachers => Data.Teachers;

    /// <summary>Какая вкладка открыта: студенты, группы, дисциплины или преподаватели.</summary>
    public int SelectedTabIndex
    {
        get => _selectedTabIndex;
        set => SetProperty(ref _selectedTabIndex, value);
    }

    public RelayCommand<EditableObject> BeginEditCommand { get; }
    public RelayCommand<EditableObject> CommitEditCommand { get; }
    public RelayCommand<EditableObject> CancelEditCommand { get; }
    public RelayCommand AddStudentCommand { get; }
    public RelayCommand<Student> RemoveStudentCommand { get; }
    public RelayCommand AddGroupCommand { get; }
    public RelayCommand<StudyGroup> RemoveGroupCommand { get; }
    public RelayCommand AddDisciplineCommand { get; }
    public RelayCommand<Discipline> RemoveDisciplineCommand { get; }
    public RelayCommand AddTeacherCommand { get; }
    public RelayCommand<Teacher> RemoveTeacherCommand { get; }
}
