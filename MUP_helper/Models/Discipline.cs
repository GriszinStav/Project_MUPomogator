namespace MUP_helper.Models;

public sealed class Discipline : EditableObject
{
    private string _name = "";
    private string _totalHours = "";

    public string Name
    {
        get => _name;
        set => SetField(ref _name, value);
    }

    public string TotalHours
    {
        get => _totalHours;
        set => SetField(ref _totalHours, value);
    }

    protected override string[] CaptureValues() => new[] { Name, TotalHours };

    protected override void RestoreValues(string[] values)
    {
        Name = values[0];
        TotalHours = values[1];
    }
}
