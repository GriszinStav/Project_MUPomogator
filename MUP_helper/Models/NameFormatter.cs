namespace MUP_helper.Models;

public static class NameFormatter
{
    public static string Short(string? fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return "";

        var parts = fullName.Split(' ',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (parts.Length == 1)
            return parts[0];

        var initials = parts.Skip(1).Select(part => char.ToUpper(part[0]) + ".");
        return parts[0] + " " + string.Join(" ", initials);
    }
}
