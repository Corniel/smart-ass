namespace SmartAss.Collections;

public static class ItemCount
{
    [Pure]
    public static ItemCount<TItem> Create<TItem>(TItem item, long count) => new(item, count);

    [Pure]
    public static ItemCount<TItem> Create<TItem>(KeyValuePair<TItem, long> kvp) => new(kvp.Key, kvp.Value);

    [Pure]
    public static ItemCount<TItem> Create<TItem>(KeyValuePair<TItem, int> kvp) => new(kvp.Key, kvp.Value);
}
