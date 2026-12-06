namespace JJK.GW.Model;

public enum WealthLevel
{
    Destitute,
    Poor,
    Common,
    Comfortable,
    Rich,
}

public enum Sex
{
    Male,
    Female,
}

public sealed record WornBy
{
    public Sex? Sex { get; init; }
    public IReadOnlyList<string> Races { get; init; } = [];
    public WealthLevel LowestWealth { get; init; } = WealthLevel.Destitute;
    public WealthLevel HighestWealth { get; init; } = WealthLevel.Rich;
    public IReadOnlyList<string> Vocations { get; init; } = [];
    public int? LowestAge { get; init; }
    public int? HighestAge { get; init; }
    public bool? Married { get; init; }
}
