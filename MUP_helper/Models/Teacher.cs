namespace MUP_helper.Models;

public sealed class Teacher : EditableObject
{
    private string _fullName = "";

    public string FullName
    {
        get => _fullName;
        set => SetField(ref _fullName, value);
    }

    protected override string[] CaptureValues() => new[] { FullName };

    protected override void RestoreValues(string[] values) => FullName = values[0];
}
