namespace MUP_helper.Models;

public sealed class StudyGroup : EditableObject
{
    private string _name = "";
    private string _specialty = "";
    private string _studyForm = "Очная";

    public static IReadOnlyList<string> StudyFormOptions { get; } =
        new[] { "Очная", "Заочная" };

    public string Name
    {
        get => _name;
        set => SetField(ref _name, value);
    }

    public string Specialty
    {
        get => _specialty;
        set => SetField(ref _specialty, value);
    }

    public string StudyForm
    {
        get => _studyForm;
        set => SetField(ref _studyForm, value);
    }

    protected override string[] CaptureValues() => new[] { Name, Specialty, StudyForm };

    protected override void RestoreValues(string[] values)
    {
        Name = values[0];
        Specialty = values[1];
        StudyForm = values[2];
    }
}
