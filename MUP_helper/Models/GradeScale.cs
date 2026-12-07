namespace MUP_helper.Models;

public static class GradeScale
{
    public const string None = "—";
    public const string Absent = "Н";

    public static IReadOnlyList<string> Options { get; } =
        new[] { None, "5", "4", "3", "2", Absent };

    public static string Digit(string? grade) =>
        string.IsNullOrEmpty(grade) || grade == None ? "" : grade;

    public static string Word(string? grade) => grade switch
    {
        "5" => "Отл.",
        "4" => "Хор.",
        "3" => "Удовл.",
        "2" => "Неуд.",
        Absent => "Н",
        _ => ""
    };
}
