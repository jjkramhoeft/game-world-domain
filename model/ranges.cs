namespace JJK.GW.Model;

public sealed record IntRange(
    int Min,
    int Max);

public sealed record PerElevationType<T>(
    T FlatLand,
    T Lowland,
    T Hills,
    T Mountains)
{
    public T this[ElevationType type] => type switch
    {
        ElevationType.FlatLand => FlatLand,
        ElevationType.Lowland => Lowland,
        ElevationType.Hills => Hills,
        ElevationType.Mountains => Mountains,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Only land elevation types carry a value."),
    };
}

public sealed record PerFactionType<T>(
    T Family,
    T Race,
    T Vocation,
    T Belief,
    T Magic,
    T Place)
{
    public T this[FactionType type] => type switch
    {
        FactionType.Family => Family,
        FactionType.Race => Race,
        FactionType.Vocation => Vocation,
        FactionType.Belief => Belief,
        FactionType.Magic => Magic,
        FactionType.Place => Place,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
    };
}
