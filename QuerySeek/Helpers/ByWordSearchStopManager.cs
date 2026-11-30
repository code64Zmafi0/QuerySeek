namespace QuerySeek.Helpers;

/// <summary>
/// Ограничитель выборки по схожим словам
/// </summary>
public struct ByWordSearchStopManager(int quantity)
{
    private int _matchesCount = 0;

    public void IncrementMatch()
        => _matchesCount++;

    public readonly bool NeedContinue
        => _matchesCount < quantity;
}
