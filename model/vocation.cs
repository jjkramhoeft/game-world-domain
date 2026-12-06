using System.Text.Json.Serialization;

namespace JJK.GW.Model;

public enum VocationId
{
    Farmer,
    Gardener,
    Herder,
    Fisher,
    Hunter,
    Forester,
    Miner,
    Quarryman,
    Salter,
    Miller,
    Baker,
    Brewer,
    Butcher,
    CharcoalBurner,
    Smelter,
    Tanner,
    Weaver,
    Smith,
    Carpenter,
    Shipwright,
    Mason,
    Potter,
    Glassmaker,
    Leatherworker,
    Tailor,
    Jeweller,
    Artist,
    Artificer,
    Merchant,
    Shopkeeper,
    Carter,
    Sailor,
    Innkeeper,
    Healer,
    Servant,
    Entertainer,
    Courtesan,
    Noble,
    Official,
    Soldier,
    Guard,
    Priest,
    Scribe,
    Scholar,
    Mage,
    Alchemist,
    Seer,
    Labourer,
    Beggar,
    Thief,
    Bandit,
}

public enum VocationSector
{
    LandAndWater,
    Processing,
    Craft,
    TradeAndTransport,
    Service,
    GovernanceAndWar,
    FaithAndLearning,
    Supernatural,
    Margins,
}

public sealed record Vocation(
    VocationId Id,
    string Name,
    VocationSector Sector,
    SettlementTier LowestTier)
{
    public static IReadOnlyList<Vocation> All { get; } =
    [
        Farmer,
        Gardener,
        Herder,
        Fisher,
        Hunter,
        Forester,
        Miner,
        Quarryman,
        Salter,
        Miller,
        Baker,
        Brewer,
        Butcher,
        CharcoalBurner,
        Smelter,
        Tanner,
        Weaver,
        Smith,
        Carpenter,
        Shipwright,
        Mason,
        Potter,
        Glassmaker,
        Leatherworker,
        Tailor,
        Jeweller,
        Artist,
        Artificer,
        Merchant,
        Shopkeeper,
        Carter,
        Sailor,
        Innkeeper,
        Healer,
        Servant,
        Entertainer,
        Courtesan,
        Noble,
        Official,
        Soldier,
        Guard,
        Priest,
        Scribe,
        Scholar,
        Mage,
        Alchemist,
        Seer,
        Labourer,
        Beggar,
        Thief,
        Bandit,
    ];

    public static Vocation Farmer => Make(VocationId.Farmer, "Farmer", VocationSector.LandAndWater, SettlementTier.Countryside, 35, 3, 3, false, ["ploughman", "peasant", "free farmer", "tenant", "share-cropper", "paddy farmer", "rice farmer", "millet farmer", "yam farmer"]);
    public static Vocation Gardener => Make(VocationId.Gardener, "Gardener", VocationSector.LandAndWater, SettlementTier.Countryside, 3, 3, 3, false, ["orchard keeper", "vine dresser", "olive grower", "date gardener", "spice grower", "tea grower", "coffee grower", "tobacco grower", "dye-plant grower", "silk grower", "beekeeper", "mushroom grower", "seedsman", "grafter"]);
    public static Vocation Herder => Make(VocationId.Herder, "Herder", VocationSector.LandAndWater, SettlementTier.Countryside, 8, 3, 3, false, ["shepherd", "cowherd", "swineherd", "goatherd", "reindeer herder", "yak herder", "nomad herder", "dairymaid", "cheesemaker", "horse breeder", "horse breaker", "camel breeder"]);
    public static Vocation Fisher => Make(VocationId.Fisher, "Fisher", VocationSector.LandAndWater, SettlementTier.Countryside, 2, 3, 3, false, ["sea fisher", "river fisher", "eel trapper", "shellfish gatherer", "crab catcher", "shrimp catcher", "whaler", "sealer", "pearl diver", "sponge diver", "coral diver", "fish drier"]);
    public static Vocation Hunter => Make(VocationId.Hunter, "Hunter", VocationSector.LandAndWater, SettlementTier.Countryside, 1, 3, 3, false, ["hunter", "trapper", "fowler", "falconer", "forager", "honey hunter", "tracker", "guide", "scout", "ratcatcher", "monster hunter"]);
    public static Vocation Forester => Make(VocationId.Forester, "Forester", VocationSector.LandAndWater, SettlementTier.Countryside, 1.5, 3, 3, false, ["woodcutter", "lumberjack", "sawyer", "forest warden", "grove warden", "resin tapper", "tree shaper", "firewood seller"]);
    public static Vocation Miner => Make(VocationId.Miner, "Miner", VocationSector.LandAndWater, SettlementTier.Countryside, 0.7, 3, 3, false, ["ore miner", "prospector", "gold washer", "tin streamer", "coal miner", "gem miner", "crystal miner"]);
    public static Vocation Quarryman => Make(VocationId.Quarryman, "Quarryman", VocationSector.LandAndWater, SettlementTier.Countryside, 0.4, 2, 3, false, ["quarrier", "stonecutter", "slate splitter", "millstone cutter", "sand digger", "gravel digger", "clay digger"]);
    public static Vocation Salter => Make(VocationId.Salter, "Salter", VocationSector.LandAndWater, SettlementTier.Countryside, 0.2, 3, 3, false, ["salt boiler", "pan master", "salt raker", "rock-salt miner", "brine worker", "soda burner"]);
    public static Vocation Miller => Make(VocationId.Miller, "Miller", VocationSector.Processing, SettlementTier.Countryside, 1, 4, 4, false, ["water miller", "windmill keeper", "horse-mill keeper", "oil presser", "fuller", "sawyer"]);
    public static Vocation Baker => Make(VocationId.Baker, "Baker", VocationSector.Processing, SettlementTier.Town, 0.6, 4, 4, false, ["baker", "keeper of the common oven", "pastry cook", "pie maker", "cook", "cookshop keeper"]);
    public static Vocation Brewer => Make(VocationId.Brewer, "Brewer", VocationSector.Processing, SettlementTier.Countryside, 1.2, 3, 4, false, ["brewer", "alewife", "maltster", "wine maker", "cider maker", "mead maker", "distiller"]);
    public static Vocation Butcher => Make(VocationId.Butcher, "Butcher", VocationSector.Processing, SettlementTier.Town, 0.5, 4, 4, false, ["butcher", "slaughterer", "poulterer", "tripe seller", "fishmonger", "fish salter", "pickler", "renderer", "tallow chandler", "soap boiler"]);
    public static Vocation CharcoalBurner => Make(VocationId.CharcoalBurner, "Charcoal burner", VocationSector.Processing, SettlementTier.Countryside, 0.3, 2, 2, false, ["collier", "tar burner", "pitch boiler", "ash burner", "varnish maker", "lime burner"]);
    public static Vocation Smelter => Make(VocationId.Smelter, "Smelter", VocationSector.Processing, SettlementTier.Countryside, 0.2, 3, 4, false, ["bloomery man", "iron smelter", "furnace master", "copper smelter", "silver refiner", "steel maker", "bronze founder"]);
    public static Vocation Tanner => Make(VocationId.Tanner, "Tanner", VocationSector.Processing, SettlementTier.Town, 0.4, 3, 3, false, ["tanner", "tawyer", "currier", "skinner", "furrier", "parchment maker"]);
    public static Vocation Weaver => Make(VocationId.Weaver, "Weaver", VocationSector.Processing, SettlementTier.Countryside, 3.5, 3, 3, false, ["spinner", "weaver", "linen weaver", "silk weaver", "fuller", "dyer", "shearman", "felt maker", "carpet weaver", "rope maker", "net maker"]);
    public static Vocation Smith => Make(VocationId.Smith, "Smith", VocationSector.Craft, SettlementTier.Countryside, 1, 4, 4, false, ["blacksmith", "farrier", "toolsmith", "nailer", "cutler", "locksmith", "weaponsmith", "armourer", "sword polisher", "bronze founder", "bell caster", "forge hand"]);
    public static Vocation Carpenter => Make(VocationId.Carpenter, "Carpenter", VocationSector.Craft, SettlementTier.Countryside, 1.5, 4, 4, false, ["carpenter", "joiner", "wheelwright", "cartwright", "cooper", "turner", "chest maker", "bowyer", "fletcher", "sled maker", "woodcarver"]);
    public static Vocation Shipwright => Make(VocationId.Shipwright, "Shipwright", VocationSector.Craft, SettlementTier.Town, 0.2, 4, 4, true, ["shipwright", "boatbuilder", "caulker", "hull mender", "sail maker", "barge builder"]);
    public static Vocation Mason => Make(VocationId.Mason, "Mason", VocationSector.Craft, SettlementTier.Town, 1, 4, 4, false, ["stonemason", "bricklayer", "builder", "plasterer", "tiler", "roofer", "thatcher", "steeplejack", "well digger", "bridge builder", "engineer"]);
    public static Vocation Potter => Make(VocationId.Potter, "Potter", VocationSector.Craft, SettlementTier.Town, 0.4, 3, 3, false, ["potter", "brickmaker", "tile maker", "kiln master", "maker of fine ware"]);
    public static Vocation Glassmaker => Make(VocationId.Glassmaker, "Glassmaker", VocationSector.Craft, SettlementTier.City, 0.05, 4, 5, false, ["glassblower", "glazier", "bead maker", "mirror maker", "lens grinder", "vial blower"]);
    public static Vocation Leatherworker => Make(VocationId.Leatherworker, "Leatherworker", VocationSector.Craft, SettlementTier.Town, 1.2, 4, 4, false, ["shoemaker", "cobbler", "saddler", "harness maker", "girdler", "glover", "purse maker", "scabbard maker", "bookbinder"]);
    public static Vocation Tailor => Make(VocationId.Tailor, "Tailor", VocationSector.Craft, SettlementTier.Town, 1.2, 4, 4, false, ["tailor", "seamstress", "robe maker", "hosier", "hatter", "embroiderer", "garment furrier", "old-clothes dealer"]);
    public static Vocation Jeweller => Make(VocationId.Jeweller, "Jeweller", VocationSector.Craft, SettlementTier.City, 0.15, 5, 5, false, ["goldsmith", "silversmith", "gem cutter", "lapidary", "engraver", "enameller", "moneyer", "assayer", "ivory carver", "coral carver", "amber worker"]);
    public static Vocation Artist => Make(VocationId.Artist, "Artist", VocationSector.Craft, SettlementTier.City, 0.1, 4, 4, false, ["painter", "sculptor", "image carver", "illuminator", "glass painter", "temple sculptor", "mosaic maker", "map engraver", "instrument maker"]);
    public static Vocation Artificer => Make(VocationId.Artificer, "Artificer", VocationSector.Craft, SettlementTier.Capital, 0.02, 5, 5, false, ["clockmaker", "fine locksmith", "instrument maker", "lens grinder", "tinker", "automaton maker", "siege engineer", "object enchanter"]);
    public static Vocation Merchant => Make(VocationId.Merchant, "Merchant", VocationSector.TradeAndTransport, SettlementTier.City, 0.5, 5, 5, false, ["long-distance merchant", "wholesaler", "draper", "mercer", "spicer", "grain factor", "broker", "moneychanger", "banker", "moneylender", "insurer"]);
    public static Vocation Shopkeeper => Make(VocationId.Shopkeeper, "Shopkeeper", VocationSector.TradeAndTransport, SettlementTier.Town, 1.5, 3, 3, false, ["retailer", "stallholder", "huckster", "pedlar", "chapman", "market trader"]);
    public static Vocation Carter => Make(VocationId.Carter, "Carter", VocationSector.TradeAndTransport, SettlementTier.Town, 1.2, 3, 3, false, ["carter", "teamster", "muleteer", "caravan driver", "caravan master", "drover", "porter", "water carrier", "courier", "post rider", "elephant driver"]);
    public static Vocation Sailor => Make(VocationId.Sailor, "Sailor", VocationSector.TradeAndTransport, SettlementTier.Town, 1.2, 3, 3, true, ["seaman", "ship's master", "pilot", "rigger", "bargeman", "boatman", "ferryman", "raftsman", "ship's lookout"]);
    public static Vocation Innkeeper => Make(VocationId.Innkeeper, "Innkeeper", VocationSector.TradeAndTransport, SettlementTier.Town, 0.8, 4, 4, false, ["innkeeper", "taverner", "hosteller", "alehouse keeper", "cookshop keeper", "bathhouse keeper", "stable keeper"]);
    public static Vocation Healer => Make(VocationId.Healer, "Healer", VocationSector.Service, SettlementTier.Countryside, 0.5, 3, 5, false, ["physician", "surgeon", "barber-surgeon", "barber", "bonesetter", "tooth puller", "midwife", "nurse", "herbalist"]);
    public static Vocation Servant => Make(VocationId.Servant, "Servant", VocationSector.Service, SettlementTier.Countryside, 7.9, 2, 2, false, ["maid", "manservant", "cook", "groom", "nurse", "wet nurse", "laundress", "valet", "page", "taster", "household steward"]);
    public static Vocation Entertainer => Make(VocationId.Entertainer, "Entertainer", VocationSector.Service, SettlementTier.Town, 0.2, 2, 4, false, ["minstrel", "bard", "harper", "singer", "drummer", "praise-singer", "storyteller", "poet", "actor", "acrobat", "rope dancer", "dancer", "jester", "wrestler"]);
    public static Vocation Courtesan => Make(VocationId.Courtesan, "Courtesan", VocationSector.Service, SettlementTier.Town, 0.1, 1, 5, false, ["courtesan", "companion", "kept mistress", "prostitute", "bathhouse attendant", "brothel keeper"]);
    public static Vocation Noble => Make(VocationId.Noble, "Noble", VocationSector.GovernanceAndWar, SettlementTier.Countryside, 1, 6, 6, false, ["lord", "lady", "knight", "squire", "landholder", "chief", "jarl", "khan", "title-holder", "head of a great house"]);
    public static Vocation Official => Make(VocationId.Official, "Official", VocationSector.GovernanceAndWar, SettlementTier.Countryside, 0.8, 4, 5, false, ["steward", "bailiff", "reeve", "hayward", "magistrate", "judge", "tax collector", "toll keeper", "customs searcher", "weigh-master", "sworn measurer", "surveyor", "mayor", "herald", "town crier", "envoy", "treasurer", "gaoler"]);
    public static Vocation Soldier => Make(VocationId.Soldier, "Soldier", VocationSector.GovernanceAndWar, SettlementTier.Town, 1, 3, 4, false, ["man-at-arms", "archer", "crossbowman", "spearman", "mounted archer", "cavalryman", "sergeant", "captain", "mercenary", "drill master", "marine", "champion"]);
    public static Vocation Guard => Make(VocationId.Guard, "Guard", VocationSector.GovernanceAndWar, SettlementTier.Town, 0.6, 3, 3, false, ["watchman", "town guard", "gate guard", "night watch", "bodyguard", "caravan guard", "road warden", "pass warden", "lookout", "beacon keeper", "granary warden", "vault keeper", "firefighter"]);
    public static Vocation Priest => Make(VocationId.Priest, "Priest", VocationSector.FaithAndLearning, SettlementTier.Countryside, 2.5, 4, 5, false, ["village priest", "temple priest", "chaplain", "shaman", "monk", "nun", "friar", "hermit", "ascetic", "sexton"]);
    public static Vocation Scribe => Make(VocationId.Scribe, "Scribe", VocationSector.FaithAndLearning, SettlementTier.Town, 0.4, 4, 5, false, ["clerk", "copyist", "notary", "bookkeeper", "secretary", "advocate", "records clerk", "printer", "bookbinder", "bookseller", "witness for hire"]);
    public static Vocation Scholar => Make(VocationId.Scholar, "Scholar", VocationSector.FaithAndLearning, SettlementTier.City, 0.15, 5, 5, false, ["teacher", "schoolmaster", "tutor", "professor", "sage", "astronomer", "mathematician", "lore keeper", "chronicler", "librarian", "keeper of genealogies"]);
    public static Vocation Mage => Make(VocationId.Mage, "Mage", VocationSector.Supernatural, SettlementTier.Capital, 0.03, 5, 5, false, ["wizard", "sorcerer", "enchanter", "court mage", "battle mage", "hedge wizard", "rune carver"]);
    public static Vocation Alchemist => Make(VocationId.Alchemist, "Alchemist", VocationSector.Supernatural, SettlementTier.City, 0.05, 4, 5, false, ["apothecary", "alchemist", "potion maker", "antidote maker", "poisoner", "perfumer", "embalmer", "maker of insect smoke"]);
    public static Vocation Seer => Make(VocationId.Seer, "Seer", VocationSector.Supernatural, SettlementTier.Countryside, 0.2, 2, 4, false, ["diviner", "astrologer", "geomancer", "soothsayer", "oracle", "medium", "dowser", "well-finder", "weather watcher", "wise woman", "hedge witch", "cunning man"]);
    public static Vocation Labourer => Make(VocationId.Labourer, "Labourer", VocationSector.Margins, SettlementTier.Countryside, 11, 2, 2, false, ["day labourer", "field hand", "harvest hand", "builder's labourer", "digger", "ditcher", "dock hand", "quarry hand", "peat cutter", "ice cutter", "gravedigger"]);
    public static Vocation Beggar => Make(VocationId.Beggar, "Beggar", VocationSector.Margins, SettlementTier.Town, 1.5, 1, 1, false, ["beggar", "pauper", "vagrant", "almsman", "cripple", "pilgrim", "refugee", "street orphan"]);
    public static Vocation Thief => Make(VocationId.Thief, "Thief", VocationSector.Margins, SettlementTier.Town, 0.3, 1, 1, false, ["cutpurse", "pickpocket", "burglar", "fence", "smuggler", "forger", "swindler", "blackmailer", "enforcer", "poisoner", "hired killer"]);
    public static Vocation Bandit => Make(VocationId.Bandit, "Bandit", VocationSector.Margins, SettlementTier.Countryside, 0.25, 1, 1, false, ["highwayman", "robber", "raider", "rustler", "poacher", "outlaw", "pirate", "wrecker", "rebel"]);

    public double SharePercent { get; init; }

    public IntRange Standing { get; init; } = new(3, 3);

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool OnWater { get; init; }

    public IReadOnlyList<VocationVariant> Variants { get; init; } = [];

    public string Description { get; init; } = DefaultTexts.Missing;

    public string Lore { get; init; } = DefaultTexts.Missing;

    private static Vocation Make(
        VocationId id, string name, VocationSector sector, SettlementTier lowestTier, double sharePercent,
        int lowestStanding, int highestStanding, bool onWater, string[] variants)
    {
        var (description, lore) = DefaultTexts.Of(DefaultTexts.Vocations, id);
        return new(id, name, sector, lowestTier)
        {
            SharePercent = sharePercent,
            Standing = new IntRange(lowestStanding, highestStanding),
            OnWater = onWater,
            Variants = variants.Select(v =>
            {
                var text = DefaultTexts.Of(DefaultTexts.VocationVariants, (id, v));
                return new VocationVariant(v) { Description = text.Description, Lore = text.Lore };
            }).ToArray(),
            Description = description,
            Lore = lore,
        };
    }
}

public sealed record VocationVariant(
    string Name)
{
    public string Description { get; init; } = DefaultTexts.Missing;

    public string Lore { get; init; } = DefaultTexts.Missing;
}
