namespace MyManager.Common.Extensions;

public static class NonEmptyListExtensions
{
    extension<T>(T value) where T : notnull
    {
        public NonEmptyList<T> ToNonEmptyList() => NonEmptyList<T>.One(value);
    }

    extension<T>(IList<T> list) where T : notnull
    {
        public Option<NonEmptyList<T>> ToNonEmptyList() => NonEmptyList<T>.FromList(list);
    }

    extension<T>(IReadOnlyList<T> list) where T : notnull
    {
        public Option<NonEmptyList<T>> ToNonEmptyList() => NonEmptyList<T>.FromReadOnlyList(list);
    }

    extension<T>(T[] array) where T : notnull
    {
        public Option<NonEmptyList<T>> ToNonEmptyList() => NonEmptyList<T>.FromArray(array);
    }
}
