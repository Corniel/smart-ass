using System.ComponentModel;

namespace SmartAss.Collections;

public readonly struct ItemCount<TItem>(TItem item, long count)
    : IEquatable<ItemCount<TItem>>
    , IComparable<ItemCount<TItem>>
    , IComparable
{
    public readonly TItem Item = item;
    public readonly long Count = count;

    public int IntCount => checked((int)Count);

    public bool HasAny => Count != 0;

    /// <summary>Deconstructs the item count.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void Deconstruct(out TItem item, out long count)
    {
        item = Item;
        count = Count;
    }

    /// <inheritdoc />
    [Pure]
    public override bool Equals(object? obj) => obj is ItemCount<TItem> other && Equals(other);

    /// <inheritdoc />
    [Pure]
    public bool Equals(ItemCount<TItem> other)
        => Count == other.Count
        && EqualityComparer<TItem>.Default.Equals(Item, other.Item);

    /// <inheritdoc />
    [Pure]
    public override int GetHashCode()
        => unchecked((Count.GetHashCode() * 15) + (Item is { } ? Item.GetHashCode() : 0));

    /// <inheritdoc />
    [Pure]
    public int CompareTo(ItemCount<TItem> other) => Count.CompareTo(other.Count);

    /// <inheritdoc />
    [Pure]
    public int CompareTo(object? obj)
        => obj is ItemCount<TItem> other
            ? CompareTo(other)
            : throw new ArgumentException($"Object must be of type {nameof(ItemCount<>)}");

    [Pure]
    public override string ToString() => $"{Item}, Count = {Count}";
}
