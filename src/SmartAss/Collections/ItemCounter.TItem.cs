namespace SmartAss.Collections;

[DebuggerTypeProxy(typeof(Diagnostics.CollectionDebugView))]
[DebuggerDisplay("Count: {Count}, Total: {Total}")]
public sealed class ItemCounter<TItem> : IEnumerable<ItemCount<TItem>> where TItem : notnull
{
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly Dictionary<TItem, long> lookup = [];

    public long this[TItem key]
    {
        get => lookup.TryGetValue(key, out var count) ? count : 0;
        set => lookup[key] = value;
    }

    public int Count => Iterate().Count();

    public IReadOnlyCollection<TItem> Items => lookup.Keys;

    public IReadOnlyCollection<long> Counts => lookup.Values;

    public long Total => lookup.Values.Sum();

    public void Add(TItem item) => this[item]++;

    [Impure]
    public ItemCounter<TItem> Clear()
    {
        lookup.Clear();
        return this;
    }

    public bool HasAny => Iterate().GetEnumerator().MoveNext();

    [Pure]
    public ItemCount<TItem> Max() => Iterate().Max();

    [Pure]
    public ItemCount<TItem> Min() => Iterate().Min();

    /// <inheritdoc />
    [Pure]
    public IEnumerator<ItemCount<TItem>> GetEnumerator()
        => Iterate().GetEnumerator();

    /// <inheritdoc />
    [Pure]
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<ItemCount<TItem>> Iterate()
        => lookup.Select(ItemCounts).Where(item => item.HasAny);

    [Pure]
    private static ItemCount<TItem> ItemCounts(KeyValuePair<TItem, long> kvp) => new(kvp.Key, kvp.Value);
}
