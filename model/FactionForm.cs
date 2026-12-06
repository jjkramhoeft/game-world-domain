namespace JJK.GW.Model;

public sealed record FactionForm(
    string Id,
    string Name,
    string Description,
    string Lore)
{
    public static IReadOnlyList<FactionForm> All { get; } =
    [
        Crown,
        House,
        Horde,
        Clan,
        Hold,
        Enclave,
        MerchantRepublic,
        Guild,
        TempleState,
        Sect,
        Order,
        Magocracy,
        Cabal,
        Circle,
        FreeCity,
        Commune,
        CharteredTown,
    ];

    public static class Ids
    {
        public const string Crown = "crown";
        public const string House = "house";
        public const string Horde = "horde";
        public const string Clan = "clan";
        public const string Hold = "hold";
        public const string Enclave = "enclave";
        public const string MerchantRepublic = "merchantRepublic";
        public const string Guild = "guild";
        public const string TempleState = "templeState";
        public const string Sect = "sect";
        public const string Order = "order";
        public const string Magocracy = "magocracy";
        public const string Cabal = "cabal";
        public const string Circle = "circle";
        public const string FreeCity = "freeCity";
        public const string Commune = "commune";
        public const string CharteredTown = "charteredTown";
    }

    public static FactionForm Crown => new(
        Ids.Crown, "Crown",
        Description: "A ruling house.",
        Lore: "Each kingdom is sure that it is the heir of an Old Realm. A crown reaches as far as its court can ride, and is disputed at every death.");
    public static FactionForm House => new(
        Ids.House, "House",
        Description: "A rival house in opposition, or a great house under the ruler.",
        Lore: "A great house keeps its own hall, its own colours and its own list of wrongs. It serves the crown until the day it sees a better claim, which is often its own.");
    public static FactionForm Horde => new(
        Ids.Horde, "Horde",
        Description: "A herding people of open land.",
        Lore: "The herding peoples are a scatter of camps until one khan is raised over all. Then they are a single army, and the settled lands learn its name.");
    public static FactionForm Clan => new(
        Ids.Clan, "Clan",
        Description: "A people under its chiefs.",
        Lore: "Everyone in it is kin, and the chief is the first among cousins. He rules by the consent of the elders, and they remind him of it.");
    public static FactionForm Hold => new(
        Ids.Hold, "Hold",
        Description: "A people in rough land with ore.",
        Lore: "A gate, a granary and a ledger. The hold keeps seven years of grain and every contract it ever signed, and has never yet opened to a siege.");
    public static FactionForm Enclave => new(
        Ids.Enclave, "Enclave",
        Description: "A people that lives under the ruler of another.",
        Lore: "A people living by its own law inside another's land, by an old grant. It pays for the grant in each reign, and keeps the parchment safe.");
    public static FactionForm MerchantRepublic => new(
        Ids.MerchantRepublic, "Merchant republic",
        Description: "Rule by the guilds of the trading towns.",
        Lore: "Ruled by those with ships and warehouses, who elect one of themselves and watch him closely. It fights its wars with hired soldiers and its ledgers.");
    public static FactionForm Guild => new(
        Ids.Guild, "Guild",
        Description: "A guild of one trade, in opposition or under the ruler.",
        Lore: "The masters of one trade, sworn together. They fix the price, the wage and the number of shops, bury their dead and feast their saint.");
    public static FactionForm TempleState => new(
        Ids.TempleState, "Temple state",
        Description: "Rule by a faith.",
        Lore: "The god is the ruler and the high priest the steward. The tithe is the tax, the temple granary is the treasury, and heresy is treason.");
    public static FactionForm Sect => new(
        Ids.Sect, "Sect",
        Description: "A faith of the poor against the ruler.",
        Lore: "It begins with a preacher and the poor. The temple calls it heresy and the crown calls it rebellion, and it thinks little of either.");
    public static FactionForm Order => new(
        Ids.Order, "Order",
        Description: "A faith with a rule of its own, in opposition or under the ruler.",
        Lore: "Sworn men and women under a rule and a master, with houses in many lands. An order answers to its own head and outlives the kings who gave it land.");
    public static FactionForm Magocracy => new(
        Ids.Magocracy, "Magocracy",
        Description: "Rule by the mages.",
        Lore: "The sorcerer-kings come again, its neighbours say. The mages answer that those who understand the world should govern it, as they said the last time.");
    public static FactionForm Cabal => new(
        Ids.Cabal, "Cabal",
        Description: "The mages against the ruler.",
        Lore: "Mages who took no oath to a college or broke the one they took. They meet masked, and want what the sorcerer-kings had.");
    public static FactionForm Circle => new(
        Ids.Circle, "Circle",
        Description: "The mages under the ruler.",
        Lore: "The licensed mages of a realm, sworn to the ruler and to each other. They police their own, which is the price of being left alone.");
    public static FactionForm FreeCity => new(
        Ids.FreeCity, "Free city",
        Description: "Towns that rule themselves, as the ruler or against it.",
        Lore: "It owes no lord anything but a yearly gift. The citizens man the walls themselves, ring the great bell in danger, and shut the gates on princes.");
    public static FactionForm Commune => new(
        Ids.Commune, "Commune",
        Description: "Free farmers that rule themselves, as the ruler or against it.",
        Lore: "Farmers who swore an oath together and kept it. They meet under a tree, vote by raised hands, and have beaten armies of knights with pikes.");
    public static FactionForm CharteredTown => new(
        Ids.CharteredTown, "Chartered town",
        Description: "A town with a charter of its own under the ruler.",
        Lore: "Its freedoms are written in a charter kept in a chest with three locks. Each new ruler confirms it, for a fee.");
}
