namespace MUP_helper.Models;

public sealed record StatementCriterion(string Label, string Value, bool IsSubItem)
{
    public bool IsMain => !IsSubItem;
}
