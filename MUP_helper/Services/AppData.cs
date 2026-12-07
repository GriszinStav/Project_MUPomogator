using System.Collections.ObjectModel;
using System.ComponentModel;
using MUP_helper.Models;

namespace MUP_helper.Services;

public sealed class AppData : ObservableObject
{
    public AppData()
    {
        Groups.Add(new StudyGroup
        {
            Name = "9/1-РПО-25/1",
            Specialty = "09.02.07 Информационные системы и программирование",
            StudyForm = "Очная"
        });

        Disciplines.Add(new Discipline { Name = "Основы информационных технологий", TotalHours = "18" });
        Teachers.Add(new Teacher { FullName = "Кузнецов Андрей Викторович" });

        Students.Add(new Student { FullName = "Иванов Иван Иванович", RecordBookNumber = "2500001", GroupName = "9/1-РПО-25/1" });
        Students.Add(new Student { FullName = "Петрова Анна Сергеевна", RecordBookNumber = "2500002", GroupName = "9/1-РПО-25/1" });
        Students.Add(new Student { FullName = "Сидоров Алексей Дмитриевич", RecordBookNumber = "2500003", GroupName = "9/1-РПО-25/1" });

        Track(Students, () => OnPropertyChanged(nameof(StudentNames)));
        Track(Groups, () => OnPropertyChanged(nameof(GroupNames)));
        Track(Disciplines, () => OnPropertyChanged(nameof(DisciplineNames)));
        Track(Teachers, () => OnPropertyChanged(nameof(TeacherNames)));
    }

    public ObservableCollection<StudyGroup> Groups { get; } = new();
    public ObservableCollection<Student> Students { get; } = new();
    public ObservableCollection<Discipline> Disciplines { get; } = new();
    public ObservableCollection<Teacher> Teachers { get; } = new();

    public IReadOnlyList<string> StudentNames => Names(Students.Select(student => student.FullName));
    public IReadOnlyList<string> GroupNames => Names(Groups.Select(group => group.Name));
    public IReadOnlyList<string> DisciplineNames => Names(Disciplines.Select(discipline => discipline.Name));
    public IReadOnlyList<string> TeacherNames => Names(Teachers.Select(teacher => teacher.FullName));

    private static IReadOnlyList<string> Names(IEnumerable<string> source) =>
        source.Where(name => !string.IsNullOrWhiteSpace(name))
              .Select(name => name.Trim())
              .Distinct()
              .OrderBy(name => name)
              .ToArray();

    private static void Track<T>(ObservableCollection<T> list, Action changed)
        where T : INotifyPropertyChanged
    {
        PropertyChangedEventHandler handler = (_, _) => changed();

        foreach (var item in list)
            item.PropertyChanged += handler;

        list.CollectionChanged += (_, e) =>
        {
            if (e.OldItems is not null)
                foreach (var item in e.OldItems.OfType<T>())
                    item.PropertyChanged -= handler;

            if (e.NewItems is not null)
                foreach (var item in e.NewItems.OfType<T>())
                    item.PropertyChanged += handler;

            changed();
        };
    }
}
