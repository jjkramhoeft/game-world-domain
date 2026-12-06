namespace JJK.GW.Model;

public sealed record SettlementTier(
    string Id,
    string Name,
    string Description,
    string Lore)
{
    public static IReadOnlyList<SettlementTier> All { get; } =
    [
        Countryside,
        Town,
        City,
        Capital,
    ];

    public static class Ids
    {
        public const string Countryside = "countryside";
        public const string Town = "town";
        public const string City = "city";
        public const string Capital = "capital";
    }

    public static SettlementTier Countryside => new(
        Ids.Countryside, "Countryside",
        Description: "The land outside the towns: villages, hamlets and lone farms among fields, pasture and wood, with a mill on the stream, a small shrine and a manor house. Where most people live, and where nearly all of them work the land.",
        Lore: "Nine people in ten live here and are born, wed and buried within sight of one tower. The year is the plough, the scythe and the feast days.");
    public static SettlementTier Town => new(
        Ids.Town, "Town",
        Description: "The life of a small market town: a few streets of craftsmen and shopkeepers round a market square, where the country comes to sell and buy. Everyone knows everyone, and a guild is a dozen masters.",
        Lore: "A townsman is a farmer's grandson with a trade. The guild, the market cross and the council of twelve are the whole of public life.");
    public static SettlementTier City => new(
        Ids.City, "City",
        Description: "The life of a city: whole streets given to one trade, great merchants and their warehouses, schools, courts and temples, and crowds of labourers, servants, beggars and thieves. Here are the rare crafts that a town cannot feed.",
        Lore: "A city has a stranger in every street and a guild for every craft, the thieves and the beggars included. What is new begins here, and what is banned is sold here.");
    public static SettlementTier Capital => new(
        Ids.Capital, "Capital",
        Description: "The seat of a ruler: a city with a court. A palace or a citadel above the roofs, the halls of the officials, the mint and the treasury, the houses of the great families, envoys from other lands, and the finest craftsmen there are, who work for the court.",
        Lore: "Where the court sits, everything is for sale and everyone is a petitioner. The capital lives on the taxes of the realm, and is the first place to riot.");
}
