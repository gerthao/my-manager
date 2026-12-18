using System.Diagnostics.Contracts;

namespace MyManager.Common;

public readonly record struct Unit
{
    public static readonly Unit Default = default;
    public override string ToString() => "()";
    public static implicit operator ValueTuple(Unit _) => default;
    public static implicit operator Unit(ValueTuple _) => default;
}
