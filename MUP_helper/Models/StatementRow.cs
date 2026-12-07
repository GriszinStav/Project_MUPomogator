namespace MUP_helper.Models;

public sealed class StatementRow : ObservableObject
{
    private int _number;
    private string _fullName = "";
    private string _recordBookNumber = "";
    private string _grade = GradeScale.None;

    public int Number
    {
        get => _number;
        set => SetField(ref _number, value);
    }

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

    public string Grade
    {
        get => _grade;
        set
        {
            if (SetField(ref _grade, value))
            {
                OnPropertyChanged(nameof(GradeDigit));
                OnPropertyChanged(nameof(GradeWord));
            }
        }
    }

    public string GradeDigit => GradeScale.Digit(Grade);
    public string GradeWord => GradeScale.Word(Grade);
}
