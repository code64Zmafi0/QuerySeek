using System.Text.RegularExpressions;
using QuerySeek.Helpers;
using QuerySeek.Models;
using QuerySeek.Searching.WordsSearch;

namespace QuerySeek.Searching.Selection;

/// <summary>
/// Выполняет поиск сущностей целевого типа по поисковым областям и поисковым токенам и добавляет в <see cref="SearchContextBase.SearchResult"/>
/// </summary>
/// <param name="targetType">Целевой тип сущности</param>
/// <param name="areasSelector">Выборка поисковых областей</param>
/// <param name="similarsCountToStopProcess">Количество совпавших схожих слов для остановки поиска определнной сущности по текущему слову из запроса</param>
/// <param name="searchByMatchedTokens">Искать ли по уже совпавшим словам в родителе</param>
public class SearchByAreas(
    byte targetType,
    Func<IEnumerable<EntitySearchResult>> areasSelector,
    Func<QueryTokenContainer, int>? similarsCountToStopProcess = null,
    bool searchByMatchedTokens = true) : EntitiesSelectionOperation(targetType)
{
    public override void Process(SearchContextBase searchContext)
    {
        QueryTokenContainer[] queryWordsBundle = searchContext.SearchTokens;
        KeyValuePair<byte, IReadOnlyDictionary<Key, WordMatchMeta[]>>[][] entitiesSearchMap = searchContext.Index.EntitiesSearchMap;

        EntitySearchResult[] areas = [.. areasSelector()];

        for (byte queryWordPosition = 0; queryWordPosition < queryWordsBundle.Length; queryWordPosition++)
        {
            QueryTokenContainer wordFromQuery = queryWordsBundle[queryWordPosition];

            ByWordSearchStopManager wsm = similarsCountToStopProcess is null
                ? new(WordsSearchSimilaritySettings.SimilarsCountToStopProcess)
                : new(similarsCountToStopProcess(wordFromQuery));

            if (!wsm.NeedContinue) continue;

            IEnumerable<(int WordId, byte WordScore, WordMatchMeta[] WordMatches)> wordsMatches = OrderSimilarsMatches(
                GetMatchesByWordsScores(wordFromQuery, entitiesSearchMap, areas, queryWordPosition));

            foreach ((int WordId, byte WordScore, WordMatchMeta[] WordMatches) in wordsMatches)
            {
                if (!wsm.NeedContinue) break;

                foreach (WordMatchMeta wordMatchMeta in WordMatches)
                {
                    Key entityKey = new(TargetType, wordMatchMeta.EntityId);
                    TokenMatch wordMatch = new(
                        wordMatchMeta.NameWordPosition,
                        wordMatchMeta.NameType,
                        queryWordPosition,
                        WordScore);

                    AddResult(searchContext, entityKey, wordMatch);
                }

                wsm.IncrementMatch();
            }
        }
    }

    private IEnumerable<(int WordId, byte WordScore, WordMatchMeta[] WordMatches)> GetMatchesByWordsScores(
        QueryTokenContainer wordFromQuery,
        KeyValuePair<byte, IReadOnlyDictionary<Key, WordMatchMeta[]>>[][] entitiesSearchMap,
        EntitySearchResult[] areas,
        byte queryWordPosition)
    {
        List<KeyValuePair<int, byte>> similarWords = wordFromQuery.SimilarWords;
        bool searchByMatched = searchByMatchedTokens || wordFromQuery.PositionsInRequest.Length > 1;

        for (int i = 0; i < similarWords.Count; i++)
        {
            KeyValuePair<int, byte> wordInfo = similarWords[i];

            IReadOnlyDictionary<Key, WordMatchMeta[]>? matchesByContainers = entitiesSearchMap.GetMatchesByAreasDict(
                wordInfo.Key,
                TargetType);

            if (matchesByContainers == null) continue;

            foreach (EntitySearchResult entitySearchResult in areas)
            {
                if (!matchesByContainers.TryGetValue(entitySearchResult.Key, out WordMatchMeta[]? matches)
                    || (!searchByMatched && HasSearchTokenIndex(entitySearchResult.Matches, queryWordPosition)))
                    continue;

                yield return (wordInfo.Key, wordInfo.Value, matches);
            }
        }
    }

    private static bool HasSearchTokenIndex(List<TokenMatch> matches, int position)
    {
        for (int i = 0; i < matches.Count; i++)
        {
            if (matches[i].SearchTokenIndex == position)
                return true;
        }

        return false;
    }

    protected virtual IEnumerable<(int WordId, byte WordScore, WordMatchMeta[] WordMatches)> OrderSimilarsMatches(
        IEnumerable<(int WordId, byte WordScore, WordMatchMeta[] WordMatches)> values)
        => values.OrderByDescending(i => i.WordScore);
}
