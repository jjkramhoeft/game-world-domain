namespace JJK.GW.Model;

public sealed record SettlementKind(
    string Id,
    string Name,
    string Description,
    string Lore)
{
    public static IReadOnlyList<SettlementKind> All { get; } =
    [
        Village,
        Town,
        City,
    ];

    public static class Ids
    {
        public const string Village = "village";
        public const string Town = "town";
        public const string City = "city";
    }

    public static SettlementKind Village => new(
        Ids.Village, "Village",
        Description: "A cluster of low farmhouses with thatched or turf roofs round a green or along one muddy lane: barns, byres and kitchen gardens, a well, a small shrine and a threshing floor, with a mill or a smithy at the edge. Strip fields, pasture and woodland begin behind the last fence, and there is no wall.",
        Lore: "A village is one harvest, one well and a handful of surnames. Everyone is kin or a neighbour's kin, a stranger is news for a month, and the elders settle what the lord's bailiff does not hear of.");
    public static SettlementKind Town => new(
        Ids.Town, "Town",
        Description: "A small market place: a square with a well, a temple, an inn, a row of workshops and a weekly market, behind a ditch and a palisade or a low wall. Fields and gardens begin at the last house.",
        Lore: "A town is where the country comes on market day. Everyone knows whose daughter you are, and the lord's bailiff lives in the big house by the square.");
    public static SettlementKind City => new(
        Ids.City, "City",
        Description: "A large walled place: stone walls with towers and gates, crowded streets of tall, narrow houses, guild halls, a great temple, markets for every trade, and a castle or a palace. Its smoke is seen from far off, and suburbs spill out along the roads.",
        Lore: "A city eats more people than are born in it, and fills up again from the villages. They come because behind its walls no one asks who their father was.");
}
