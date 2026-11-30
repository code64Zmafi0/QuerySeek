namespace QuerySeek.Searching.WordsSearch;

public readonly record struct SimilarityTreshold(int MinMatches, int MaxMisses);

public readonly record struct WordNgrammSearchState(
    byte Matches,
    byte Misses,
    byte LastQueryWordNgrammPosition,
    byte LastIndexWordNgrammPosition);

/// <summary>
/// Настройки пойска схожих слов
/// </summary>
/// <param name="MaxCheckingWordsCount">Максимальное количетсво проверяемых схожих слов для слова из запроса</param>
/// <param name="SimilarityTresholdCalculator">Калькулятор трешхолда поиска схожих слов в зависисмости от слова из запроса</param>
/// <param name="WordScoreCalculator">Определяет как просчитывается скор совпадения слов по данным из совпавших нграмм</param>
/// <param name="AlternativesCount">Сколько взять похожих для каждого альтернативного слова</param>
/// <param name="WordsSearchDictionaryPreallocate">Преаллокация словаря для поиска схожих слов</param>
public record WordsSearchSimilaritySettings(
    Func<Word, int> MaxCheckingWordsCount,
    Func<Word, SimilarityTreshold> SimilarityTresholdCalculator,
    Func<Word, WordNgrammSearchState, byte> WordScoreCalculator,
    int AlternativesCount = 1,
    int WordsSearchDictionaryPreallocate = 300_000)
{
    public static readonly int SimilarsCountToStopProcess = 45;

    public static readonly WordsSearchSimilaritySettings Default = new(
        MaxCheckingWordsCount: (word) =>
            word.WordText.Length < 4 ? 1000 : 500,
        SimilarityTresholdCalculator: (word) => word.IsDigit
            ? NgrammsWordsSearcher.CalculateDigitSimilarityTreshold(word)
            : NgrammsWordsSearcher.CalculateWordSimilarityTreshold(word, 0.4),
        WordScoreCalculator: (word, searchState) =>
            (byte)(searchState.Matches - Math.Round(searchState.Misses * 0.4)));
}
