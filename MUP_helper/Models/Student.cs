namespace MUP_helper.Models;

public sealed class Student : EditableObject
{
    private string _fullName = "";
    private string _recordBookNumber = "";
    private string _groupName = "";

    public string FullName
    {
        get => _fullName;
        set => SetField(ref _fullName, value);
    }

    public string RecordBookNumber
    {
        get => _recordBookNumber;
        set => SetField(ref _recordBookNumber, value);
    }

    public string GroupName
    {
        get => _groupName;
        set => SetField(ref _groupName, value);
    }

    protected override string[] CaptureValues() => new[] { FullName, RecordBookNumber, GroupName };

    protected override void RestoreValues(string[] values)
    {
        FullName = values[0];
        RecordBookNumber = values[1];
        GroupName = values[2];
    }
}
