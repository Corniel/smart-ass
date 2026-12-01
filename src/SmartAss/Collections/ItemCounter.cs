namespace SmartAss.Collections;

public static class ItemCounter
{
    [Pure]
    public static ItemCounter<TItem> New<TItem>(params IEnumerable<TItem> items) where TItem : notnull
    {
        var counter = new ItemCounter<TItem>();
        foreach (var item in items) counter.Add(item);
        return counter;
    }
}
