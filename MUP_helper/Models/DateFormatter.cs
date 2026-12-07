namespace MUP_helper.Models;

public static class DateFormatter
{
    private static readonly string[] MonthsGenitive =
    {
        "января", "февраля", "марта", "апреля", "мая", "июня",
        "июля", "августа", "сентября", "октября", "ноября", "декабря"
    };

    public static string Format(DateTimeOffset? date) => date is { } d
        ? $"«{d.Day:00}» {MonthsGenitive[d.Month - 1]} {d.Year} г."
        : "«__» ________ 20__ г.";
}
