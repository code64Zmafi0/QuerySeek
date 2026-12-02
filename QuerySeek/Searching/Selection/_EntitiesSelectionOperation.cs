using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using QuerySeek.Models;

namespace QuerySeek.Searching.Selection;

/// <summary>
/// Базовое определние для запроса на выборку в индексе
/// </summary>
/// <param name="targetType">Текущий тип отбираемых сущностей</param>
public abstract class EntitiesSelectionOperation(byte targetType)
{
    public byte TargetType { get; } = targetType;

    /// <summary>
    /// Выполняет процесс поиска сущностей в индексе и заполняет результат в SearchContext
    /// После выполенения вызывается Scoring для сущностей текущего типа
    /// </summary>
    /// <param name="searchContext">Контекст поиска</param>
    public abstract void Process(SearchContextBase searchContext);

    /// <summary>
    /// Добавляет в контекст поиска сущность и добавляет совпадение со словом из запроса
    /// </summary>
    public static void AddResult(SearchContextBase searchContext, Key key, TokenMatch wordMatch)
    {
        EntitySearchResult entitySearchResult = AddResult(searchContext, key);
        entitySearchResult.Matches.Add(wordMatch);
    }

    /// <summary>
    /// Добавляет в контекст поиска сущность
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static EntitySearchResult AddResult(SearchContextBase searchContext, Key key)
    {
        Dictionary<byte, Dictionary<Key, EntitySearchResult>> searchResult = searchContext.SearchResult;
        IReadOnlyDictionary<Key, EntityMeta> entities = searchContext.Index.Entities;

        ref var types = ref CollectionsMarshal.GetValueRefOrAddDefault(searchResult, key.Type, out var exists);

        if (!exists)
            types = [];

        ref EntitySearchResult? entitySearchResult = ref CollectionsMarshal.GetValueRefOrAddDefault(types!, key, out exists);

        if (!exists)
            entitySearchResult = new(key, entities[key]);

        return entitySearchResult!;
    }
}
