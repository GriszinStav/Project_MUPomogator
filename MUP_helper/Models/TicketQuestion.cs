namespace MUP_helper.Models;

public sealed class TicketQuestion : ObservableObject
{
    private int _number;
    private string _text = "";

    public int Number
    {
        get => _number;
        set => SetField(ref _number, value);
    }

    public string Text
    {
        get => _text;
        set => SetField(ref _text, value);
    }
}
