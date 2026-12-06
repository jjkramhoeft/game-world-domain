namespace JJK.GW.Model;

public sealed record FactionType(
    string Id,
    string Name,
    string Description,
    string Lore)
{
    public static IReadOnlyList<FactionType> All { get; } =
    [
        Family,
        Race,
        Vocation,
        Belief,
        Magic,
        Place,
    ];

    public static class Ids
    {
        public const string Family = "family";
        public const string Race = "race";
        public const string Vocation = "vocation";
        public const string Belief = "belief";
        public const string Magic = "magic";
        public const string Place = "place";
    }

    public static FactionType Family => new(
        Ids.Family, "Family",
        Description: "Bound by blood and marriage: a house and its household.",
        Lore: "The oldest bond, and the one that outlasts every other. A house remembers a slight for five generations and a kindness for two.");
    public static FactionType Race => new(
        Ids.Race, "Race",
        Description: "Bound by a people: one race, its clans and its customs.",
        Lore: "A people looks after its own first. In the Ashen Years each of them learnt who would open a gate to it, and none has forgotten.");
    public static FactionType Vocation => new(
        Ids.Vocation, "Vocation",
        Description: "Bound by work: a trade, its masters and its monopoly.",
        Lore: "A trade is a brotherhood with secrets, dues and a feast day. Its masters decide who may work, and call that protecting the craft.");
    public static FactionType Belief => new(
        Ids.Belief, "Belief",
        Description: "Bound by a faith: a temple, an order, a sect.",
        Lore: "A faith holds what the crown cannot reach: the conscience, the calendar and the dead. It is also the largest landlord in most kingdoms.");
    public static FactionType Magic => new(
        Ids.Magic, "Magic",
        Description: "Bound by the arcane: a college, a circle, a cabal.",
        Lore: "The sorcerer-kings ruled the Old Realms and broke them. Every bond of mages since has been watched for the same ambition, usually with reason.");
    public static FactionType Place => new(
        Ids.Place, "Place",
        Description: "Bound by a home: a town or a valley that rules itself.",
        Lore: "Town air makes free, the saying goes: a year and a day inside the walls, and no lord may claim you. Those who share a wall or a valley defend it together.");
}
