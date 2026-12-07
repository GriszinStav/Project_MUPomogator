namespace MUP_helper.Models;

/// <summary>
/// Сколько вопросов можно добавить в билет. Максимумы меняются в настройках,
/// минимумы заданы требованиями к билету.
/// </summary>
public static class TicketLimits
{
    public const int MinTheory = 2;
    public const int MinPractice = 1;

    /// <summary>Верхние границы: больше этого вопросов в билете быть не может.</summary>
    public const int MaxTheoryCeiling = 64;
    public const int MaxPracticeCeiling = 32;

    public static int MaxTheory { get; private set; } = 5;
    public static int MaxPractice { get; private set; } = 3;

    public static event Action? Changed;

    public static void Set(int maxTheory, int maxPractice)
    {
        // Минимумы больше нуля, поэтому 0 и отрицательные значения невозможны.
        maxTheory = Math.Clamp(maxTheory, MinTheory, MaxTheoryCeiling);
        maxPractice = Math.Clamp(maxPractice, MinPractice, MaxPracticeCeiling);

        if (maxTheory == MaxTheory && maxPractice == MaxPractice)
            return;

        MaxTheory = maxTheory;
        MaxPractice = maxPractice;
        Changed?.Invoke();
    }
}
