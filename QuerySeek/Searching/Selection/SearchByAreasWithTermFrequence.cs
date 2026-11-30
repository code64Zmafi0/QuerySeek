using QuerySeek.Helpers;
using QuerySeek.Models;
using QuerySeek.Searching.WordsSearch;

namespace QuerySeek.Searching.Selection;

/// <summary>
/// Выполняет поиск сущностей целевого типа по поисковым областям и поисковым токенам приоритизируя более редкие и добавляет в <see cref="SearchContextBase.SearchResult"/>
/// </summary>
/// <param name="targetType">Целевой тип сущности</param>
/// <param name="areasSelector">Выборка поисковых областей</param>
/// <param name="similarsCountToStopProcess">Количество совпавших схожих слов для остановки поиска определнной сущности по текущему слову из запроса</param>
/// <param name="searchByMatchedTokens">Искать ли уже по совпавшим словам в родителе</param>
public class SearchByAreasWithTermFrequence(
    byte targetType,
    Func<IEnumerable<EntitySearchResult>> areasSelector,
    Func<QueryTokenContainer, int>? similarsCountToStopProcess = null,
    bool searchByMatchedTokens = true) : SearchByAreas(targetType, areasSelector, similarsCountToStopProcess, searchByMatchedTokens)
{
    protected override IEnumerable<(int WordId, byte WordScore, WordMatchMeta[] WordMatches)> OrderSimilarsMatches(
        IEnumerable<(int WordId, byte WordScore, WordMatchMeta[] WordMatches)> values)
        => values.OrderByDescending(i => i.WordScore)
                 .ThenBy(i => i.WordMatches.Length);
}
