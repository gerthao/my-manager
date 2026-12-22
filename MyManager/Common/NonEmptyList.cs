using System.Collections;

namespace MyManager.Common;

public sealed record NonEmptyList<T>(T Head, IReadOnlyList<T> Tail) : IReadOnlyList<T> where T : notnull
{
    public NonEmptyList(T head) : this(head, [])
    {
    }

    public int Count => 1 + Tail.Count;

    public T this[int index] => index == 0 ? Head : Tail[index - 1];

    public IEnumerator<T> GetEnumerator()
    {
        yield return Head;
        foreach (var item in Tail)
            yield return item;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public NonEmptyList<T> Append(T item) => new(Head, [.. Tail, item]);

    public NonEmptyList<T> Concat(NonEmptyList<T> other)
    {
        List<T> newTail = [.. Tail, other.Head, .. other.Tail];
        return new NonEmptyList<T>(Head, newTail);
    }

    public Option<NonEmptyList<T>> Filter(Func<T, bool> fn)
    {
        var list = new List<T>(Count);

        if (fn(Head))
            list.Add(Head);

        list.AddRange(Tail.Where(fn));

        if (list.Count == 0)
            return new None();

        return new Some<NonEmptyList<T>>(new NonEmptyList<T>(list[0], list[1..]));
    }

    public NonEmptyList<TA> Map<TA>(Func<T, TA> fn) where TA : notnull
    {
        var array = new TA[Count];
        array[0] = fn(Head);

        for (var i = 1; i < Count; i++)
            array[i] = fn(Tail[i]);

        return new NonEmptyList<TA>(array[0], array[1..]);
    }

    public NonEmptyList<TA> FlatMap<TA>(Func<T, NonEmptyList<TA>> fn) where TA : notnull
    {
        var list = new List<TA>(Count);
        var first = fn(Head);

        list.Add(first.Head);
        list.AddRange(first.Tail);

        foreach (var element in Tail)
        {
            var next = fn(element);

            list.Add(next.Head);
            list.AddRange(next.Tail);
        }

        return new NonEmptyList<TA>(list[0], list[1..]);
    }

    public static Option<NonEmptyList<T>> FromArray(T[] array) => array.Length != 0 ? new NonEmptyList<T>(array[0], [.. array.Skip(1)]) : new None();


    public static Option<NonEmptyList<T>> FromList(IList<T> list) => list.Count != 0 ? new NonEmptyList<T>(list[0], [.. list.Skip(1)]) : new None();

    public static Option<NonEmptyList<T>> FromReadOnlyList(IReadOnlyList<T> list) => list.Count != 0 ? new NonEmptyList<T>(list[0], [.. list.Skip(1)]) : new None();

    public static NonEmptyList<T> Of(T head, params T[] tail) => new(head, tail);

    public static NonEmptyList<T> OfInitLast(List<T> list, T lastItem) => new(list[0], [.. list.Skip(1), lastItem]);

    public static NonEmptyList<T> One(T item) => new(item);

    public NonEmptyList<T> Prepend(T item) => new(item, [Head, .. Tail]);

    public T[] ToArray() => ToList().ToArray();

    public List<T> ToList()
    {
        List<T> list = [with(Count), Head, .. Tail];
        return list;
    }
}
