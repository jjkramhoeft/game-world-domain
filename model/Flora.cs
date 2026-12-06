namespace JJK.GW.Model;

public enum FloraType
{
    Tree,
    Shrub,
    Flower,
    Herb,
    Fruit,
    Grass,
    Vine,
    Fungus,
    Moss,
    Aquatic,
    Arcane,
}

public sealed record Flora(
    string Id,
    string Name,
    FloraType Type,
    IReadOnlyList<string> Biomes,
    bool Sea,
    double Frequency,
    double MinSupernatural,
    FloraType? StandsInFor,
    string Description,
    string Lore)
{
    public static IReadOnlyList<Flora> All { get; } =
    [
        Spruce,
        ScotsPine,
        Larch,
        Birch,
        PoplarAndAspen,
        Rowan,
        Alder,
        Juniper,
        Willow,
        Oak,
        Beech,
        Ash,
        Elm,
        Lime,
        Fir,
        SugarMaple,
        Yew,
        Mulberry,
        Cedar,
        GiantConifers,
        HemlockTree,
        LacquerTree,
        CorkOak,
        KermesOak,
        Cypress,
        StonePine,
        Saxaul,
        Acacia,
        FrankincenseTree,
        MyrrhTree,
        DragonsBloodTree,
        Baobab,
        Mesquite,
        Teak,
        Sal,
        Sandalwood,
        BanyanAndSacredFig,
        Neem,
        Kapok,
        Mahogany,
        EbonyAndRosewood,
        RubberTree,
        Cinnamon,
        CloveAndNutmeg,
        Agarwood,
        FeverBarkTree,
        Logwood,
        FlameOfTheForest,
        Quebracho,
        Mangrove,
        NipaPalm,
        DwarfWillow,
        LabradorTea,
        BogMyrtle,
        Hawthorn,
        Elder,
        Heather,
        Sagebrush,
        Ephedra,
        Saltbush,
        CamelThorn,
        CreosoteBush,
        Saguaro,
        SisalAndAgave,
        Mastic,
        Oleander,
        Henna,
        Tea,
        Coffee,
        Indigo,
        Cotton,
        Mistletoe,
        ArcticPoppy,
        Fireweed,
        Tulip,
        Sunflower,
        Coneflower,
        Peony,
        Asphodel,
        SaffronCrocus,
        DogRose,
        Lavender,
        RoseOfJericho,
        Rafflesia,
        Roseroot,
        Yarrow,
        Wormwood,
        Liquorice,
        Chamomile,
        Sage,
        ThymeAndRosemary,
        OpiumPoppy,
        Valerian,
        StJohnsWort,
        Foxglove,
        Comfrey,
        Angelica,
        GentianAndArnica,
        Nettle,
        Woad,
        Madder,
        Flax,
        Hemp,
        Ginseng,
        Monkshood,
        DeadlyNightshade,
        Hemlock,
        Rhubarb,
        Glasswort,
        CloverAndLucerne,
        Silphium,
        Dittany,
        Aloe,
        Senna,
        DevilsClaw,
        HolyBasil,
        Ipecac,
        GingerAndTurmeric,
        ThornApple,
        CloudberryAndCrowberry,
        Bilberry,
        RaspberryAndBramble,
        Salmonberry,
        SeaBuckthorn,
        Hazel,
        Apple,
        SweetChestnut,
        Walnut,
        Olive,
        Fig,
        Pomegranate,
        Almond,
        Carob,
        Citron,
        DatePalm,
        PricklyPear,
        Jujube,
        Watermelon,
        Shea,
        Tamarind,
        Mango,
        BananaAndPlantain,
        Coconut,
        Cacao,
        KolaNut,
        OilPalm,
        BrazilNut,
        ArecaPalm,
        SagoPalm,
        PalmyraPalm,
        Cottongrass,
        FeatherGrass,
        Tallgrass,
        WildBarley,
        Esparto,
        ReedAndCattail,
        Papyrus,
        Bamboo,
        ElephantGrass,
        Sorghum,
        SugarCane,
        WildRice,
        Hops,
        GrapeVine,
        BlackPepper,
        Vanilla,
        Rattan,
        CurareVine,
        Yam,
        BottleGourd,
        Colocynth,
        FlyAgaric,
        Cep,
        Truffle,
        DeathCap,
        FairyRing,
        Ergot,
        Foxfire,
        SnowAlgae,
        IceEdgeLichensAndMosses,
        ReindeerLichen,
        IcelandMoss,
        BeardLichen,
        DyeLichen,
        PeatMoss,
        Bracken,
        Kelp,
        Eelgrass,
        Lotus,
        WaterChestnut,
        WaterHyssop,
        Taro,
        FrostLotus,
        Glowcap,
        Elderwood,
        ElvenSapflower,
        Dreamleaf,
        Mandrake,
        Moly,
        FernSeed,
        PerindensTree,
        VegetableLamb,
        SingingMoss,
        MirageLily,
        Stormthorn,
        LanternMangrove,
        SnareVine,
        GiantMushrooms,
    ];

    public static class Ids
    {
        public const string Spruce = "spruce";
        public const string ScotsPine = "scotsPine";
        public const string Larch = "larch";
        public const string Birch = "birch";
        public const string PoplarAndAspen = "poplarAndAspen";
        public const string Rowan = "rowan";
        public const string Alder = "alder";
        public const string Juniper = "juniper";
        public const string Willow = "willow";
        public const string Oak = "oak";
        public const string Beech = "beech";
        public const string Ash = "ash";
        public const string Elm = "elm";
        public const string Lime = "lime";
        public const string Fir = "fir";
        public const string SugarMaple = "sugarMaple";
        public const string Yew = "yew";
        public const string Mulberry = "mulberry";
        public const string Cedar = "cedar";
        public const string GiantConifers = "giantConifers";
        public const string HemlockTree = "hemlockTree";
        public const string LacquerTree = "lacquerTree";
        public const string CorkOak = "corkOak";
        public const string KermesOak = "kermesOak";
        public const string Cypress = "cypress";
        public const string StonePine = "stonePine";
        public const string Saxaul = "saxaul";
        public const string Acacia = "acacia";
        public const string FrankincenseTree = "frankincenseTree";
        public const string MyrrhTree = "myrrhTree";
        public const string DragonsBloodTree = "dragonsBloodTree";
        public const string Baobab = "baobab";
        public const string Mesquite = "mesquite";
        public const string Teak = "teak";
        public const string Sal = "sal";
        public const string Sandalwood = "sandalwood";
        public const string BanyanAndSacredFig = "banyanAndSacredFig";
        public const string Neem = "neem";
        public const string Kapok = "kapok";
        public const string Mahogany = "mahogany";
        public const string EbonyAndRosewood = "ebonyAndRosewood";
        public const string RubberTree = "rubberTree";
        public const string Cinnamon = "cinnamon";
        public const string CloveAndNutmeg = "cloveAndNutmeg";
        public const string Agarwood = "agarwood";
        public const string FeverBarkTree = "feverBarkTree";
        public const string Logwood = "logwood";
        public const string FlameOfTheForest = "flameOfTheForest";
        public const string Quebracho = "quebracho";
        public const string Mangrove = "mangrove";
        public const string NipaPalm = "nipaPalm";
        public const string DwarfWillow = "dwarfWillow";
        public const string LabradorTea = "labradorTea";
        public const string BogMyrtle = "bogMyrtle";
        public const string Hawthorn = "hawthorn";
        public const string Elder = "elder";
        public const string Heather = "heather";
        public const string Sagebrush = "sagebrush";
        public const string Ephedra = "ephedra";
        public const string Saltbush = "saltbush";
        public const string CamelThorn = "camelThorn";
        public const string CreosoteBush = "creosoteBush";
        public const string Saguaro = "saguaro";
        public const string SisalAndAgave = "sisalAndAgave";
        public const string Mastic = "mastic";
        public const string Oleander = "oleander";
        public const string Henna = "henna";
        public const string Tea = "tea";
        public const string Coffee = "coffee";
        public const string Indigo = "indigo";
        public const string Cotton = "cotton";
        public const string Mistletoe = "mistletoe";
        public const string ArcticPoppy = "arcticPoppy";
        public const string Fireweed = "fireweed";
        public const string Tulip = "tulip";
        public const string Sunflower = "sunflower";
        public const string Coneflower = "coneflower";
        public const string Peony = "peony";
        public const string Asphodel = "asphodel";
        public const string SaffronCrocus = "saffronCrocus";
        public const string DogRose = "dogRose";
        public const string Lavender = "lavender";
        public const string RoseOfJericho = "roseOfJericho";
        public const string Rafflesia = "rafflesia";
        public const string Roseroot = "roseroot";
        public const string Yarrow = "yarrow";
        public const string Wormwood = "wormwood";
        public const string Liquorice = "liquorice";
        public const string Chamomile = "chamomile";
        public const string Sage = "sage";
        public const string ThymeAndRosemary = "thymeAndRosemary";
        public const string OpiumPoppy = "opiumPoppy";
        public const string Valerian = "valerian";
        public const string StJohnsWort = "stJohnsWort";
        public const string Foxglove = "foxglove";
        public const string Comfrey = "comfrey";
        public const string Angelica = "angelica";
        public const string GentianAndArnica = "gentianAndArnica";
        public const string Nettle = "nettle";
        public const string Woad = "woad";
        public const string Madder = "madder";
        public const string Flax = "flax";
        public const string Hemp = "hemp";
        public const string Ginseng = "ginseng";
        public const string Monkshood = "monkshood";
        public const string DeadlyNightshade = "deadlyNightshade";
        public const string Hemlock = "hemlock";
        public const string Rhubarb = "rhubarb";
        public const string Glasswort = "glasswort";
        public const string CloverAndLucerne = "cloverAndLucerne";
        public const string Silphium = "silphium";
        public const string Dittany = "dittany";
        public const string Aloe = "aloe";
        public const string Senna = "senna";
        public const string DevilsClaw = "devilsClaw";
        public const string HolyBasil = "holyBasil";
        public const string Ipecac = "ipecac";
        public const string GingerAndTurmeric = "gingerAndTurmeric";
        public const string ThornApple = "thornApple";
        public const string CloudberryAndCrowberry = "cloudberryAndCrowberry";
        public const string Bilberry = "bilberry";
        public const string RaspberryAndBramble = "raspberryAndBramble";
        public const string Salmonberry = "salmonberry";
        public const string SeaBuckthorn = "seaBuckthorn";
        public const string Hazel = "hazel";
        public const string Apple = "apple";
        public const string SweetChestnut = "sweetChestnut";
        public const string Walnut = "walnut";
        public const string Olive = "olive";
        public const string Fig = "fig";
        public const string Pomegranate = "pomegranate";
        public const string Almond = "almond";
        public const string Carob = "carob";
        public const string Citron = "citron";
        public const string DatePalm = "datePalm";
        public const string PricklyPear = "pricklyPear";
        public const string Jujube = "jujube";
        public const string Watermelon = "watermelon";
        public const string Shea = "shea";
        public const string Tamarind = "tamarind";
        public const string Mango = "mango";
        public const string BananaAndPlantain = "bananaAndPlantain";
        public const string Coconut = "coconut";
        public const string Cacao = "cacao";
        public const string KolaNut = "kolaNut";
        public const string OilPalm = "oilPalm";
        public const string BrazilNut = "brazilNut";
        public const string ArecaPalm = "arecaPalm";
        public const string SagoPalm = "sagoPalm";
        public const string PalmyraPalm = "palmyraPalm";
        public const string Cottongrass = "cottongrass";
        public const string FeatherGrass = "featherGrass";
        public const string Tallgrass = "tallgrass";
        public const string WildBarley = "wildBarley";
        public const string Esparto = "esparto";
        public const string ReedAndCattail = "reedAndCattail";
        public const string Papyrus = "papyrus";
        public const string Bamboo = "bamboo";
        public const string ElephantGrass = "elephantGrass";
        public const string Sorghum = "sorghum";
        public const string SugarCane = "sugarCane";
        public const string WildRice = "wildRice";
        public const string Hops = "hops";
        public const string GrapeVine = "grapeVine";
        public const string BlackPepper = "blackPepper";
        public const string Vanilla = "vanilla";
        public const string Rattan = "rattan";
        public const string CurareVine = "curareVine";
        public const string Yam = "yam";
        public const string BottleGourd = "bottleGourd";
        public const string Colocynth = "colocynth";
        public const string FlyAgaric = "flyAgaric";
        public const string Cep = "cep";
        public const string Truffle = "truffle";
        public const string DeathCap = "deathCap";
        public const string FairyRing = "fairyRing";
        public const string Ergot = "ergot";
        public const string Foxfire = "foxfire";
        public const string SnowAlgae = "snowAlgae";
        public const string IceEdgeLichensAndMosses = "iceEdgeLichensAndMosses";
        public const string ReindeerLichen = "reindeerLichen";
        public const string IcelandMoss = "icelandMoss";
        public const string BeardLichen = "beardLichen";
        public const string DyeLichen = "dyeLichen";
        public const string PeatMoss = "peatMoss";
        public const string Bracken = "bracken";
        public const string Kelp = "kelp";
        public const string Eelgrass = "eelgrass";
        public const string Lotus = "lotus";
        public const string WaterChestnut = "waterChestnut";
        public const string WaterHyssop = "waterHyssop";
        public const string Taro = "taro";
        public const string FrostLotus = "frostLotus";
        public const string Glowcap = "glowcap";
        public const string Elderwood = "elderwood";
        public const string ElvenSapflower = "elvenSapflower";
        public const string Dreamleaf = "dreamleaf";
        public const string Mandrake = "mandrake";
        public const string Moly = "moly";
        public const string FernSeed = "fernSeed";
        public const string PerindensTree = "perindensTree";
        public const string VegetableLamb = "vegetableLamb";
        public const string SingingMoss = "singingMoss";
        public const string MirageLily = "mirageLily";
        public const string Stormthorn = "stormthorn";
        public const string LanternMangrove = "lanternMangrove";
        public const string SnareVine = "snareVine";
        public const string GiantMushrooms = "giantMushrooms";
    }

    public static Flora Spruce => new(
        Ids.Spruce, "Spruce",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.TemperateMixedForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast evergreen conifer to about 30 m of northern and central Europe. Timber, paper pulp, pitch, turpentine, tannin and resin. The shoot tips make a tea, and the inner bark is food in need.",
        Lore: "The Northmen roof-tree is a spruce felled at midwinter, and the house stands as long as its stump is left alone.");
    public static Flora ScotsPine => new(
        Ids.ScotsPine, "Scots pine",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateMixedForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen conifer to about 25 m, from Europe into temperate Asia. Timber for building and furniture, resin, turpentine, pitch, fuel and rope fibre. The inner bark is famine food.",
        Lore: "Tar is the Northmen's second export after ships, and every hull is a pine forest boiled down.");
    public static Flora Larch => new(
        Ids.Larch, "Larch",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.BorealForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous conifer to about 30 m, of mountains and lowland taiga. The wood is strong, heavy and durable, for building, bridges and poles, and the bark is a commercial source of tannin.",
        Lore: "The one conifer that goes bare in winter. Amberbloods say it is the tree that remembers being a person.");
    public static Flora Birch => new(
        Ids.Birch, "Birch",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.Tundra, Biome.Ids.BorealForest, Biome.Ids.TemperateMixedForest, Biome.Ids.Volcano],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast deciduous tree to about 20 m of open woodland and heath. Sap and inner bark are eaten. It gives timber, firewood, charcoal, tar oil, bark for thatching, fibre and tannin.",
        Lore: "The first tree back after fire and ice. A Northmen child's cradle is birch, and so is the bark its first letters are scratched on.");
    public static Flora PoplarAndAspen => new(
        Ids.PoplarAndAspen, "Poplar and aspen",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.BorealForest, Biome.Ids.ColdDesert, Biome.Ids.TemperateGrassland, Biome.Ids.TemperateMixedForest, Biome.Ids.HotDesert],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast deciduous trees of 15 to 18 m. Aspen grows in open woodland on poor soils, and its soft wood makes paper and charcoal. The Euphrates poplar stands on ground flooded part of the year and gives building wood and a poor fuel.",
        Lore: "In the deserts a line of poplars is a river seen from a day away, and the only roof beams for a week's ride.");
    public static Flora Rowan => new(
        Ids.Rowan, "Rowan",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous tree to about 15 m of woods, scrub and mountain rocks. The fruit is eaten cooked and is astringent. The wood is turned and makes hoops, and the tree gives a black dye and tannin.",
        Lore: "A rowan growing on another tree guards against witchcraft. A sprig hangs over the door of every byre in the north.");
    public static Flora Alder => new(
        Ids.Alder, "Alder",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest, Biome.Ids.TemperateRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Short-lived deciduous tree to about 25 m of wet ground by streams and lakes. The wood lasts under water. It gives charcoal, dyes, ink and tannin.",
        Lore: "Canal folk drive alder piles under their quays: a town on water stands on a drowned alder wood.");
    public static Flora Juniper => new(
        Ids.Juniper, "Juniper",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.BorealForest, Biome.Ids.ColdDesert, Biome.Ids.TemperateGrassland, Biome.Ids.WoodlandAndShrubland, Biome.Ids.Volcano],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen shrub or small tree, from under 1 m to 9 m, of downs, heaths and moors across the northern temperate zone. The cones flavour food and spirits and are a kidney remedy. Fuel, incense and tinder.",
        Lore: "The smoke cleans a tent after sickness. Grass riders carry a branch from the home camp and burn the last of it on arrival.");
    public static Flora Willow => new(
        Ids.Willow, "Willow",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.TemperateGrassland, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast deciduous tree to about 25 m of streams, marshes and wet fens. The rods make baskets. The bark is taken for pain and fever. Charcoal, poles and turnery.",
        Lore: "The osier beds of a river town are rented by the row, and the rent is paid in eel traps.");
    public static Flora Oak => new(
        Ids.Oak, "Oak",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Slow deciduous tree to about 30 m, dominant on clay soils. Durable timber, fuel and charcoal. The bark tans. The galls make ink and dye. Acorns are eaten leached.",
        Lore: "The Old Realms planted oaks in rows for ships they never built. The rows still stand, and courts are held under them.");
    public static Flora Beech => new(
        Ids.Beech, "Beech",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous tree to about 30 m, dominant on chalk and limestone. Durable wood, good fuel and charcoal. The nuts give an oil, and the dry leaves stuff mattresses.",
        Lore: "Gnomes dug their warrens under the beech roots and still pay the tree a yearly rent in mast.");
    public static Flora Ash => new(
        Ids.Ash, "Ash",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast deciduous tree to about 30 m of woods and hedges on limy soils. The wood makes tool handles and furniture and is a good fuel. The bark tans and the leaves give a green dye.",
        Lore: "Every spear shaft and plough handle in the Midlands is ash. A lord's levy is counted in ash trees as well as men.");
    public static Flora Elm => new(
        Ids.Elm, "Elm",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast deciduous tree to about 30 m of woods, hedges and streamsides. The wood lasts in water and makes pipes, wheels and keels. The inner bark gives fibre for mats and rope.",
        Lore: "A town's water runs through bored elm trunks, and the plumber is a kind of carpenter.");
    public static Flora Lime => new(
        Ids.Lime, "Lime",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous tree to about 30 m of woods on fertile, limy soils. The bast gives fibre for mats, rope and cloth. The soft wood is carved and makes drawing charcoal. The flowers make a calming tea.",
        Lore: "Stillfaces carve their masks of lime wood, one for each feeling they wish to be seen having.");
    public static Flora Fir => new(
        Ids.Fir, "Fir",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TemperateMixedForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast evergreen conifer to about 45 m of mountain forests. Light soft timber and pulp. The resin goes to perfumery and to caulking ships.",
        Lore: "The tallest masts come down the mountain rivers one at a time, each with a rider.");
    public static Flora SugarMaple => new(
        Ids.SugarMaple, "Sugar maple",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Large tree to about 40 m with a dense crown. Syrup and sugar are boiled from its sap, and its hard wood makes furniture and floors.",
        Lore: "The sap run is the first harvest of the year and the only one the frost helps.");
    public static Flora Yew => new(
        Ids.Yew, "Yew",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest, Biome.Ids.TemperateRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Slow, long-lived evergreen to 25 m. The hard fine-grained wood makes bows, cabinet work and carvings. Leaves and seeds are poisonous and sometimes kill livestock.",
        Lore: "Planted where the dead lie, and cut for the weapon that sends them there. Elves fell no healthy tree, so their bows are of windfall yew.");
    public static Flora Mulberry => new(
        Ids.Mulberry, "Mulberry",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateBroadleafForest, Biome.Ids.TropicalDryForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Tree with sweet white to dull red fruit, widely grown. Its leaves feed silkworms.",
        Lore: "Canal folk plant it on the dikes between the paddies, and a daughter's dowry is counted in trees.");
    public static Flora Cedar => new(
        Ids.Cedar, "Cedar",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Long-lived evergreen conifer with a massive spreading crown, of mountains. Aromatic wood that resists decay, used for building and for ships.",
        Lore: "The sorcerer-kings roofed their halls with it. A cedar beam from an Old Realms ruin is sold by weight and never burnt.");
    public static Flora GiantConifers => new(
        Ids.GiantConifers, "Giant conifers",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TemperateRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "The redwood is the tallest living tree, often over 90 m, of a coastal fog belt. Its timber goes to building, shingles and posts. The red cedar reaches about 60 m with a buttressed base, and its wood resists damp and decay: shingles, pilings and boats.",
        Lore: "One trunk is a ship's keel, a hall's ridge and a winter's work for a village. Elves count the felling of one as a killing.");
    public static Flora HemlockTree => new(
        Ids.HemlockTree, "Hemlock tree",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen conifer of about 60 m with a trunk 2 to 3 m across. A valuable timber.",
        Lore: "Its bark fills the tanners' pits of the wet coast, and the stripped trunks are left to the mushrooms.");
    public static Flora LacquerTree => new(
        Ids.LacquerTree, "Lacquer tree",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "The tree whose sap is true lacquer. Purified and brushed on wood or metal, it cures to a firm shining finish. Raw, it blisters the skin.",
        Lore: "Canal folk lacquer takes thirty coats and a tapper with scarred hands.");
    public static Flora CorkOak => new(
        Ids.CorkOak, "Cork oak",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen oak of about 18 m. The bark is stripped every eight to ten years without harm to the tree, for stoppers, floats and fishing gear.",
        Lore: "The year of the last stripping is painted on the trunk, and a grove is sold with its dates.");
    public static Flora KermesOak => new(
        Ids.KermesOak, "Kermes oak",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Dwarf evergreen oak with tannin-rich bark, on which the red dye insect lives.",
        Lore: "Goats may browse any scrub but this. The fine for a goat in the kermes oaks is the goat.");
    public static Flora Cypress => new(
        Ids.Cypress, "Cypress",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Narrow evergreen conifer of about 24 m with aromatic foliage. Grown for its form. The timber is often knotty.",
        Lore: "Planted in pairs at a gate: one for welcome, one for the day the guest is carried out.");
    public static Flora StonePine => new(
        Ids.StonePine, "Stone pine",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Pine with a wide flat crown on a tall bare trunk. Its nuts have been valued since ancient times.",
        Lore: "Swiftborn pickers strip a grove in a morning and are paid by the sack.");
    public static Flora Saxaul => new(
        Ids.Saxaul, "Saxaul",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.ColdDesert],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Branched shrub or tree of 1 to 5 m with deep roots, of foothill deserts, dry riverbeds and salt flats. It bears drought and salt. Desert people burn it, it holds sand, and sheep and camels browse it.",
        Lore: "Brinefolk pan towns boil their brine over saxaul and plant two for each they burn.");
    public static Flora Acacia => new(
        Ids.Acacia, "Acacia",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.HotDesert, Biome.Ids.ThornScrub, Biome.Ids.Savanna],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Thorny trees of 6 to 15 m of dry scrub and wooded grassland, the umbrella thorn with a flat crown. The gum goes into food, medicine, textiles and ink. Posts, poles, fuel and charcoal. The bark tans, and the pods and seeds are eaten.",
        Lore: "A Sunlander cattle fold is fenced with cut thorn. The gum tappers work the same trees their grandmothers scarred.");
    public static Flora FrankincenseTree => new(
        Ids.FrankincenseTree, "Frankincense tree",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.HotDesert, Biome.Ids.ThornScrub],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen tree to 8 m of dry mountains and desert woodland. The resin is burnt as incense and used in perfume and medicine. Pliny has it cut in summer and again in spring, the gatherers kept from women and funerals, and the gum taxed before it may leave.",
        Lore: "Saltroad incense gatherers inherit their trees by name and may not sell them outside the clan.");
    public static Flora MyrrhTree => new(
        Ids.MyrrhTree, "Myrrh tree",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.HotDesert, Biome.Ids.ThornScrub],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Spiny deciduous shrub or small tree of about 5 m, of desert scrub on shallow limestone soil. The resin that weeps from cuts in the bark is used in medicine, perfume, incense and embalming. Pliny has the trees cut twice a year.",
        Lore: "The Brinefolk embalmers are its best customers.");
    public static Flora DragonsBloodTree => new(
        Ids.DragonsBloodTree, "Dragon's blood tree",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.HotDesert, Biome.Ids.ThornScrub],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen tree of about 9 m with a dense umbrella crown, on rock and limestone. Its red resin is used in medicine, varnish, pottery colour and cosmetics.",
        Lore: "Pliny's tale that the red is the blood of a dragon crushed by an elephant is told of this resin too. Apothecaries sell it by the tear.");
    public static Flora Baobab => new(
        Ids.Baobab, "Baobab",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.ThornScrub, Biome.Ids.Savanna],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous tree to about 20 m with a swollen trunk up to 10 m across, of the thorn woodlands of the savanna. The fruit pulp, leaves and seeds are eaten. The bark gives cordage and cloth.",
        Lore: "A village meets under its baobab. The Sunlander council that can depose a king sits in the shade of the oldest.");
    public static Flora Mesquite => new(
        Ids.Mesquite, "Mesquite",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.HotDesert, Biome.Ids.ThornScrub],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Thorny flat-topped tree of 5 to 10 m on light sandy soils of arid land. The pods make flour and drink. Posts, firewood and charcoal, and a tannin.",
        Lore: "The pod flour keeps a year. Duskreader night markets price everything else against it.");
    public static Flora Teak => new(
        Ids.Teak, "Teak",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TropicalDryForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Large, mostly deciduous tree over 30 m of the tropical deciduous forests. A first-rate timber. Bark and leaves give a dye.",
        Lore: "Rainkeeper kings own every teak in the realm, standing or fallen, and mark each with a seal.");
    public static Flora Sal => new(
        Ids.Sal, "Sal",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TropicalDryForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Tree of 20 to 25 m, the main forest tree of its range. Timber. The resin is burnt as incense and caulks boats. The seed gives a butter and a lamp oil, and the leaves serve as plates.",
        Lore: "A Rainkeeper feast is eaten off sal leaves, and the count of leaves swept up is the count of guests.");
    public static Flora Sandalwood => new(
        Ids.Sandalwood, "Sandalwood",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TropicalDryForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Small slow evergreen tree of 4 to 20 m of dry deciduous and scrub forest. The scented heartwood is carved, burnt as incense and pressed for a perfume oil.",
        Lore: "The tree is weighed, not measured, and the roots are dug: nothing of it is left in the ground.");
    public static Flora BanyanAndSacredFig => new(
        Ids.BanyanAndSacredFig, "Banyan and sacred fig",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Wide-crowned evergreen figs of 15 to 30 m that often start as a seedling on another tree. The banyan drops roots from its branches. Fruit, medicine, a bark fibre, and a latex used as varnish and sealing wax. Pliny wonders at the tree whose branches root and make arbours for shepherds.",
        Lore: "A Rainkeeper village council of five sits under one, and nothing said outside its shade is binding.");
    public static Flora Neem => new(
        Ids.Neem, "Neem",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast, long-lived evergreen of about 15 m with a dense crown. Bark, leaves and seed are a mainstay of medicine. Timber, firewood, and a resin used in soap.",
        Lore: "Twigs for the teeth, leaves in the grain bin, a branch at the door in fever time.");
    public static Flora Kapok => new(
        Ids.Kapok, "Kapok",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous tree of 10 to 30 m, at times 70 m, often spiny and buttressed. The floss around the seeds is a fibre for stuffing. The soft wood is of low grade.",
        Lore: "The tallest tree of the forest and the ladder of the dead. Boughwalkers build no platform in one.");
    public static Flora Mahogany => new(
        Ids.Mahogany, "Mahogany",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Slow evergreen of 30 to 40 m of mixed forest and riverbanks. A high-class furniture timber. The bark gives a dye and a tannin.",
        Lore: "One log floated to the coast buys a village's salt for a year.");
    public static Flora EbonyAndRosewood => new(
        Ids.EbonyAndRosewood, "Ebony and rosewood",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Ebony is a slow evergreen to 20 m with a black heartwood for furniture, instruments and carving. Rosewood is a tree of 30 to 40 m of monsoon forest with a high-value timber. Pliny notes ebony carried in a triumph.",
        Lore: "The black keys of every court harp were once one tree, and its stump is still shown.");
    public static Flora RubberTree => new(
        Ids.RubberTree, "Rubber tree",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast deciduous tree, over 40 m in the wild, of riverbanks and flooded rain forest. Its latex is the main source of natural rubber.",
        Lore: "Boughwalkers seal their rope bridges with it. Lowlanders buy it for balls and for the soles of thieves.");
    public static Flora Cinnamon => new(
        Ids.Cinnamon, "Cinnamon",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Slow evergreen of 7 to 18 m of moist forest, kept as a bush when cultivated. Bark and leaves flavour food, and the oils go to incense and medicine.",
        Lore: "See the cinnamon bird. Rainkeeper spice growers peel it by the quill.");
    public static Flora CloveAndNutmeg => new(
        Ids.CloveAndNutmeg, "Clove and nutmeg",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen trees of maritime forest and humid volcanic lowlands. The clove is a dried flower bud, taken as a spice and for toothache. The nutmeg seed and its mace are spices, and about 8 g of ground nutmeg can kill.",
        Lore: "Each grows on a handful of coasts. Wars of the Scattered Age have been fought over a single grove.");
    public static Flora Agarwood => new(
        Ids.Agarwood, "Agarwood",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen tree of about 20 m of primary and secondary forest. A dark resin forms in the wood and is burnt as incense, used in perfume and medicine. The inner bark gives a fibre for cloth and rope.",
        Lore: "Only a wounded tree makes the resin, and one in many. The gatherers say the tree must first be given a grief.");
    public static Flora FeverBarkTree => new(
        Ids.FeverBarkTree, "Fever-bark tree",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen shrub or small tree of 6 to 20 m of cool humid mountains between 1,200 and 3,000 m. The bark is the remedy for fevers and malaria. Too much brings headache, deafness and blindness. In the generator it stands where the rain forest climbs.",
        Lore: "Bitterblood apothecaries sell it and are the only ones trusted to dose it.");
    public static Flora Logwood => new(
        Ids.Logwood, "Logwood",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest, Biome.Ids.Mangrove],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Thorny, gnarled tree to about 15 m of flat marshy lowland that rivers flood. The heartwood gives red and darker dyes, which is its main use. The flowers give honey.",
        Lore: "Cut by gangs who live half the year in the swamp and are paid in the other half, if they come out.");
    public static Flora FlameOfTheForest => new(
        Ids.FlameOfTheForest, "Flame of the forest",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.Savanna, Biome.Ids.TropicalDryForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Slow, crooked deciduous tree of 5 to 15 m of drier plains and grassland. The flowers give a yellow to orange dye. A red gum, a bark fibre, and a soft wood that lasts under water.",
        Lore: "It flowers leafless at the end of the dry season. Twofold set the Going out by its bloom.");
    public static Flora Quebracho => new(
        Ids.Quebracho, "Quebracho",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.ThornScrub, Biome.Ids.TropicalDryForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Tree of 20 to 25 m of dry plains. The wood is very durable, for posts, and a good fuel. Tannin is extracted from bark and heartwood on a commercial scale.",
        Lore: "An axe that fells one is retired and hung up.");
    public static Flora Mangrove => new(
        Ids.Mangrove, "Mangrove",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.Mangrove],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Trees and shrubs of muddy, salt or brackish shores. The red mangrove stands 5 to 20 m on arching stilt roots. Timber for posts and marine piling, firewood and charcoal, and a bark that tans. The grey mangrove gives boat timber and red and brown dyes.",
        Lore: "Shoalfolk do not cut the seaward row. The one town that did is a sandbar now.");
    public static Flora NipaPalm => new(
        Ids.NipaPalm, "Nipa palm",
        Type: FloraType.Tree,
        Biomes: [Biome.Ids.Mangrove],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Clumping palm with leaves to 6 m from a stem that lies in the mud of tidal flats. The sap gives syrup, sugar, vinegar and drink. The leaves thatch and are woven into baskets and mats.",
        Lore: "Every roof in a Shoalfolk town is nipa, renewed after the storm season by the whole street.");
    public static Flora DwarfWillow => new(
        Ids.DwarfWillow, "Dwarf willow",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.Tundra],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "The \"low willows\" that Britannica lists with the sedges, cotton grass and rushes of the tundra, where plants keep close to the ground against the wind. No species page was opened.",
        Lore: "The Hearthbloods' only firewood above the tree line, cut with a knife and carried in a hat.");
    public static Flora LabradorTea => new(
        Ids.LabradorTea, "Labrador tea",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.Tundra, Biome.Ids.BorealForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen shrub of about 1 m of acid bogs. The aromatic leaves make a tea for coughs and colds and stood in for hops in beer. They repel insects. Brewed long in a closed pot, they are narcotic.",
        Lore: "A Northmen ale brewed with it is called \"the quarrel\": it goes to the head and then to the fists.");
    public static Flora BogMyrtle => new(
        Ids.BogMyrtle, "Bog myrtle",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous shrub of about 2 m of bogs, fens and wet heath. Leaves and fruit flavour ale. A wax for candles, a yellow dye, and a repellent of insects and moths. Not for the pregnant.",
        Lore: "The ale herb of every people north of the hop line.");
    public static Flora Hawthorn => new(
        Ids.Hawthorn, "Hawthorn",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.TemperateGrassland, Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Thorny deciduous shrub to 6 m of woods, hedges and thickets. The fruit is eaten. A remedy for the heart. It is planted as a hedge and a windbreak and gives tool handles and fuel.",
        Lore: "Halfling fields are hawthorn-hedged, and a gap in the hedge is a gap in the law.");
    public static Flora Elder => new(
        Ids.Elder, "Elder",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.TemperateGrassland, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast deciduous shrub of about 6 m of hedgerows and rich disturbed ground. Flowers and cooked fruit go into wine and preserves. Dyes from bark and fruit. The leaves keep insects off and are poisonous.",
        Lore: "Nobody burns elder or cuts it without asking. What is asked is not agreed between any two villages.");
    public static Flora Heather => new(
        Ids.Heather, "Heather",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.Tundra, Biome.Ids.BorealForest, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateRainForest, Biome.Ids.Volcano],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen shrub of about 0.6 m of acid moors and heaths. It flavours beer, gives a yellow dye and a tannin, and serves as fuel, thatch, brooms, bedding and rope.",
        Lore: "A moorland house is heather from the roof to the bed to the fire.");
    public static Flora Sagebrush => new(
        Ids.Sagebrush, "Sagebrush",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.ColdDesert],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen shrub of about 2.5 m of dry plains and hills. A bitter leaf tea for colds and aches. Fuel, tinder, a bark fibre and a yellow dye. The seeds are ground for meal.",
        Lore: "The smell of the cold desert after rain. Brinefolk say they can smell it through a wall of salt.");
    public static Flora Ephedra => new(
        Ids.Ephedra, "Ephedra",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.ColdDesert],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen shrub of about 0.4 m of desert, sandy ground and mountain slopes. An old remedy for asthma and hay fever. Dangerous to a weak heart.",
        Lore: "Grass rider post riders chew it to stay in the saddle for two days. The third day is paid for.");
    public static Flora Saltbush => new(
        Ids.Saltbush, "Saltbush",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.ColdDesert, Biome.Ids.HotDesert],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen shrub of about 1.8 m of sandy and gravelly desert. Leaves are eaten cooked and the seed ground. Fodder, a windbreak, and a lather for washing.",
        Lore: "Where it grows the well is brackish and the mutton needs no salt.");
    public static Flora CamelThorn => new(
        Ids.CamelThorn, "Camel thorn",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.ColdDesert, Biome.Ids.HotDesert],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous spiny shrub to 2 m of saline, dry and barren ground. A sweet \"manna\" forms on the twigs and pods. The root is a famine food.",
        Lore: "The manna is shaken onto a cloth at dawn. Caravan law gives it to whoever spread the cloth, on anyone's land.");
    public static Flora CreosoteBush => new(
        Ids.CreosoteBush, "Creosote bush",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.HotDesert],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Slow evergreen shrub of about 4 m of hot desert. A leaf tea for wounds and chests that harms the liver if taken long. Its resin keeps fat from going rancid.",
        Lore: "A ring of bushes is one plant older than any kingdom, the Duskreaders say, and they hold their markets inside the rings.");
    public static Flora Saguaro => new(
        Ids.Saguaro, "Saguaro",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.HotDesert],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Columnar ribbed cactus that branches at about 5 m and reaches 15 m. It first flowers at 50 to 75 years and lives 150 to 200. The fruit is eaten, and the woody skeleton is used.",
        Lore: "A giant with its arms raised marks a grave or a well. The traveller is expected to know which.");
    public static Flora SisalAndAgave => new(
        Ids.SisalAndAgave, "Sisal and agave",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.HotDesert, Biome.Ids.ThornScrub],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen succulent rosette of 1.5 to 2 m of the drier tropics that sends up one flower stem of 5 to 6 m and dies. Leaf fibre for rope, nets and paper. A fermented drink from the heart. Living fences.",
        Lore: "Noonfolk estates are fenced with it, and the fence is the rope walk's raw stock.");
    public static Flora Mastic => new(
        Ids.Mastic, "Mastic",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Slow evergreen shrub of about 5 m of dry hillsides near the sea. The resin is chewed and flavours food. Varnish, a fixative for perfume, and a tannin.",
        Lore: "Chewed by sailors to sweeten the breath before they lie to the harbour master.");
    public static Flora Oleander => new(
        Ids.Oleander, "Oleander",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.HotDesert],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast evergreen shrub of about 4 m of river banks and gravels. The whole plant is very poisonous: one leaf has killed a child. A hedge and an insecticide.",
        Lore: "An army once roasted its meat on oleander spits, the story goes. The other army won without a fight.");
    public static Flora Henna => new(
        Ids.Henna, "Henna",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.HotDesert, Biome.Ids.ThornScrub, Biome.Ids.TropicalDryForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen shrub or small tree to 7 m of dry scrub and riverbeds. The leaves dye hair, skin and nails. The flowers give a perfume oil.",
        Lore: "A Saltroad bride's hands are painted with the route of her family's caravan.");
    public static Flora Tea => new(
        Ids.Tea, "Tea",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.TemperateBroadleafForest, Biome.Ids.TemperateRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Slow evergreen shrub of about 4 m of shaded mountain forest. The leaf is drunk as a stimulant and an astringent. The seed gives an oil.",
        Lore: "Canal folk grow it on the hills above the paddies. An official's rank shows in the leaf he is served.");
    public static Flora Coffee => new(
        Ids.Coffee, "Coffee",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen shrub of 1.5 to 3 m of the understorey of humid highland forest. The roasted seed is a stimulant drink. In the generator it stands on tropical highlands.",
        Lore: "Saltroad coffee growers sell the bean and keep the husk for themselves.");
    public static Flora Indigo => new(
        Ids.Indigo, "Indigo",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.ThornScrub, Biome.Ids.Savanna, Biome.Ids.TropicalDryForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Erect shrub of 1 to 2 m of the tropics. The leaves give a deep blue dye.",
        Lore: "The dyers' quarter is downstream and downwind, and its people are known by their forearms.");
    public static Flora Cotton => new(
        Ids.Cotton, "Cotton",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.HotDesert, Biome.Ids.ThornScrub, Biome.Ids.Savanna, Biome.Ids.TropicalDryForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Plant of about 1.5 m known only from cultivation. The seed floss is spun for cloth and used as stuffing. Twine, rope and paper. The seed gives an oil. Pliny knew of trees that bear wool.",
        Lore: "Rainkeeper cotton weavers clothe three peoples and pay the temple a tenth of every bolt.");
    public static Flora Mistletoe => new(
        Ids.Mistletoe, "Mistletoe",
        Type: FloraType.Shrub,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen shrub about 1 m across that grows on the branches of poplar, apple and other trees. It slows the heart and calms. All parts are slightly poisonous.",
        Lore: "Pliny's druids cut it from an oak on the fifth day of the moon, a priest in white with a golden sickle, and catch it in a white cloak. Taken in drink it makes barren beasts fertile and is an antidote to all poisons. Frazer takes it for the golden bough.");
    public static Flora ArcticPoppy => new(
        Ids.ArcticPoppy, "Arctic poppy",
        Type: FloraType.Flower,
        Biomes: [Biome.Ids.IceAndSnow, Biome.Ids.Tundra],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Short-lived perennial of about 0.3 m on stony slopes and river gravels of the far north. Flowers and capsules ease pain and scurvy. The flowers give red and beige dyes. Mildly toxic.",
        Lore: "It turns its face with the sun through the nightless summer. Hoarkin children are told it is counting the days for them.");
    public static Flora Fireweed => new(
        Ids.Fireweed, "Fireweed",
        Type: FloraType.Flower,
        Biomes: [Biome.Ids.Tundra, Biome.Ids.BorealForest, Biome.Ids.TemperateMixedForest, Biome.Ids.Volcano],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast perennial of about 1.7 m on rocky and waste ground and woodland edges. Shoots, leaves and pith are eaten. The stems give cordage and the seed hairs tinder. An astringent for the gut and for burns.",
        Lore: "The first colour on burnt ground. Charcoal burners' camps are found by it the year after.");
    public static Flora Tulip => new(
        Ids.Tulip, "Tulip",
        Type: FloraType.Flower,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.ColdDesert, Biome.Ids.TemperateGrassland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Bulb with a few blue-green leaves and one bell-shaped flower, native to the inner steppe lands. Grown in gardens for a thousand years, and once the object of a trade mania.",
        Lore: "Grass riders pick the wild ones for a girl's hair. In Canal folk cities a striped bulb has been sold for a house.");
    public static Flora Sunflower => new(
        Ids.Sunflower, "Sunflower",
        Type: FloraType.Flower,
        Biomes: [Biome.Ids.TemperateGrassland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast annual of 0.5 to 3 m of open dry plains. Seeds and their oil are eaten. A yellow dye from the flowers, a purple-black one from the seeds, and fibre from the stem.",
        Lore: "Noonfolk, who live by the sun, plant it at the field corners and take its turning as a salute.");
    public static Flora Coneflower => new(
        Ids.Coneflower, "Coneflower",
        Type: FloraType.Flower,
        Biomes: [Biome.Ids.TemperateGrassland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Perennial of about 1.2 m of dry limestone prairie. The root is a remedy for sores, wounds and burns and against infection.",
        Lore: "The Flinchless, who do not feel their wounds, are taught to chew it whenever they see their own blood.");
    public static Flora Peony => new(
        Ids.Peony, "Peony",
        Type: FloraType.Flower,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Perennial of about 0.6 m of rocky woods and meadows on limestone. The root calms spasms and was given for the falling sickness. The whole plant is poisonous in quantity.",
        Lore: "Canal folk courts grow a hundred kinds, and an official is judged by his peony bed.");
    public static Flora Asphodel => new(
        Ids.Asphodel, "Asphodel",
        Type: FloraType.Flower,
        Biomes: [Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Perennial of about 1 m of dry hills, rough ground and mountain meadows. The tubers are a cough remedy, were once eaten, and are fermented for spirit. The root is poisonous raw.",
        Lore: "It covers the fields no one ploughs any more. The dead are said to walk in a meadow of it.");
    public static Flora SaffronCrocus => new(
        Ids.SaffronCrocus, "Saffron crocus",
        Type: FloraType.Flower,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Small corm about 0.1 m high, not known wild. The dried styles flavour and colour food and give a yellow dye. A sedative. Five to ten grams can kill.",
        Lore: "Picked before sunrise by the Swiftborn. A pound is a hundred thousand flowers and a month of fingers.");
    public static Flora DogRose => new(
        Ids.DogRose, "Dog rose",
        Type: FloraType.Flower,
        Biomes: [Biome.Ids.TemperateGrassland, Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast deciduous shrub of about 3 m of hedges, scrub and roadsides. The hips are taken against colds and scurvy and made into syrup, jam and tea. The petals are eaten.",
        Lore: "A rose over a door means the house keeps a secret. Over an inn, that it keeps everyone's.");
    public static Flora Lavender => new(
        Ids.Lavender, "Lavender",
        Type: FloraType.Flower,
        Biomes: [Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Slow evergreen shrub of about 1.2 m of dry, grassy, rocky slopes, often on chalk. The oil scents soap and perfume, calms and cleans wounds, and the flowers keep insects away.",
        Lore: "Midlander washerwomen take their trade name from it, and their guild is older than the weavers'.");
    public static Flora RoseOfJericho => new(
        Ids.RoseOfJericho, "Rose of Jericho",
        Type: FloraType.Flower,
        Biomes: [Biome.Ids.HotDesert],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Small grey desert plant that curls its branches into a ball when dry and opens to 30 cm across when wetted.",
        Lore: "Saltroad midwives set a dry one in water when labour begins. The child is due when it has opened.");
    public static Flora Rafflesia => new(
        Ids.Rafflesia, "Rafflesia",
        Type: FloraType.Flower,
        Biomes: [Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "A parasite with no leaves, roots or stem, living as threads inside a forest vine. Only the flower shows: about 1 m across, up to 11 kg, smelling of carrion.",
        Lore: "Bitterbloods call it the honest flower: it smells like what it is.");
    public static Flora Roseroot => new(
        Ids.Roseroot, "Roseroot",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.Tundra, Biome.Ids.BorealForest, Biome.Ids.Volcano],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen clumping perennial of about 0.3 m in the crevices of mountain rocks and sea cliffs of the cold north. A tonic against fatigue. Leaves, shoots and roots are eaten.",
        Lore: "Northmen crews chew it on the oar bench. A bride is given a root so that the house will have strong sons.");
    public static Flora Yarrow => new(
        Ids.Yarrow, "Yarrow",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.TemperateGrassland, Biome.Ids.TemperateMixedForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Upright perennial of about 0.6 m of meadows and pastures. Used for wounds and bleeding, colds and fevers. A hop substitute in beer, and a yellow and green dye.",
        Lore: "Soldier's woundwort. A Flinchless drill master will not march without a sack of it.");
    public static Flora Wormwood => new(
        Ids.Wormwood, "Wormwood",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.TemperateGrassland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Perennial of about 1 m of waste land, rocks and screes. A bitter tonic for the liver and digestion and a worm remedy. It drives off insects and mice. Poisonous in quantity.",
        Lore: "Strewn in a granary against mice, and steeped in the spirit that Orc hearths drink before a raid.");
    public static Flora Liquorice => new(
        Ids.Liquorice, "Liquorice",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Perennial to about 1.2 m of dry open places, spreading by rhizomes. The root sweetens and flavours and soothes coughs. Too much raises the blood pressure.",
        Lore: "Caravan children are paid in liquorice root, and so are informers.");
    public static Flora Chamomile => new(
        Ids.Chamomile, "Chamomile",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.TemperateGrassland, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Annual to 0.5 m of sandy arable land and saline steppe. The flower tea calms the stomach and the nerves. A yellow dye and a hair rinse.",
        Lore: "The Halfling answer to every illness, and to most bad news.");
    public static Flora Sage => new(
        Ids.Sage, "Sage",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Upright evergreen shrub of about 0.6 m of dry banks and stony ground. Antiseptic and astringent, a gargle. It flavours food. Toxic in excess.",
        Lore: "\"Why should he die who has sage in his garden\" is a Midlander proverb and a Saltroad joke.");
    public static Flora ThymeAndRosemary => new(
        Ids.ThymeAndRosemary, "Thyme and rosemary",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen shrubs of dry slopes, rocks and scrub near the sea, thyme a mat of 0.2 m and rosemary a bush of 1.5 m. They flavour food. Thyme is a remedy for coughs, rosemary a tonic for low spirits. Their oils go into soap and perfume.",
        Lore: "Rosemary is carried at weddings and funerals. The same sprig will do for both, say the Swiftborn, who have little time between.");
    public static Flora OpiumPoppy => new(
        Ids.OpiumPoppy, "Opium poppy",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.TemperateGrassland, Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Annual of about 0.6 m, not known wild. The dried latex kills pain and brings sleep and is highly addictive. The seeds and their oil are eaten, and the oil serves for lamps and paint.",
        Lore: "The surgeon's friend and the debtor's ruin. In many towns only the temple may sell it.");
    public static Flora Valerian => new(
        Ids.Valerian, "Valerian",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest, Biome.Ids.TemperateRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Perennial of about 1.5 m of grassland, scrub and woods. The root is a tranquilliser, for sleep and cramps. Long use becomes a habit.",
        Lore: "Cats will follow whoever carries it. Catfolk consider the joke old.");
    public static Flora StJohnsWort => new(
        Ids.StJohnsWort, "St John's wort",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.TemperateGrassland, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Perennial of about 0.9 m of open woods, hedge banks and dry grassland. Taken against low spirits. Flowers and leaves give yellow, gold, brown and red dyes. It makes the skin burn in sunlight.",
        Lore: "Gathered at midsummer and hung in the byre against fire and worse.");
    public static Flora Foxglove => new(
        Ids.Foxglove, "Foxglove",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.TemperateBroadleafForest, Biome.Ids.TemperateRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Biennial of about 1.2 m of acid soils in woods and on heaths. The leaves act on the heart. The dose that heals is close to the dose that kills.",
        Lore: "A physician is someone who knows how much. A poisoner is someone who knows a little more.");
    public static Flora Comfrey => new(
        Ids.Comfrey, "Comfrey",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast upright perennial of about 1.2 m of damp meadows, woods and streamsides. Laid on cuts, bruises, sprains and broken bones. Taken inwardly, it harms the liver.",
        Lore: "\"Knitbone\" in every language of the Midlands.");
    public static Flora Angelica => new(
        Ids.Angelica, "Angelica",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Biennial of about 1.5 m of moist shady places. Stalks, leaves and roots are eaten and the seed flavours drink. A remedy for the digestion and the circulation.",
        Lore: "Northmen candy the stalks for the winter feast. It is the only sweet thing in the house until the bees wake.");
    public static Flora GentianAndArnica => new(
        Ids.GentianAndArnica, "Gentian and arnica",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.TemperateGrassland, Biome.Ids.TemperateMixedForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Perennials of high mountain pastures. The gentian root is a bitter tonic for the digestion and once flavoured beer. Arnica is laid on bruises and sprains, on unbroken skin only: swallowed, it can kill.",
        Lore: "Dwarf brewers bitter their ale with gentian. Avalanche rescuers carry arnica.");
    public static Flora Nettle => new(
        Ids.Nettle, "Nettle",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.TemperateGrassland, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast perennial of about 1.2 m of hedgerows, woods and rich waste ground. Young leaves are eaten as greens. The stem fibre makes string and cloth. Green and yellow dyes. The sting goes with cooking.",
        Lore: "Shirts of nettle cloth were what the poor wore through the Ashen Years, when the flax failed.");
    public static Flora Woad => new(
        Ids.Woad, "Woad",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.TemperateGrassland, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Biennial of about 1 m of cliffs and cornfields, often on chalk. The leaves give a blue dye and preserve wood.",
        Lore: "The blue of the north. Northmen sworn guards are painted with it before a fight they do not expect to leave.");
    public static Flora Madder => new(
        Ids.Madder, "Madder",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.TemperateGrassland, Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen perennial of about 1 m of hedgerows and neglected ground. The roots give a red dye. The prickly leaves polish metal.",
        Lore: "Soldiers' red. A realm's madder fields are counted with its armouries.");
    public static Flora Flax => new(
        Ids.Flax, "Flax",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.TemperateGrassland, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Annual of about 0.7 m, not known wild. The stem fibre makes cloth, sails, nets and paper. The seed is eaten, and its oil goes into paint and varnish.",
        Lore: "A Midlander girl spins her own shroud first, so that everything she spins afterwards is profit.");
    public static Flora Hemp => new(
        Ids.Hemp, "Hemp",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.TemperateGrassland, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Annual of about 2.5 m of rich soils near houses. Fibre for cloth and rope. Seed and oil are eaten. It eases pain and sickness and can intoxicate.",
        Lore: "Every hull that carries Northmen carries a field of hemp in its rigging.");
    public static Flora Ginseng => new(
        Ids.Ginseng, "Ginseng",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.TemperateMixedForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Perennial of about 0.8 m of mountain forests. The root is a tonic against weakness, sleeplessness and strain.",
        Lore: "A root shaped like a man is worth his weight in silver. Canal folk physicians pay Amberblood diggers and ask no questions.");
    public static Flora Monkshood => new(
        Ids.Monkshood, "Monkshood",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.TemperateMixedForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Perennial of about 1.5 m of damp shady places and moist meadows. Highly toxic to the nerves: even touching it numbs the skin. The root was used outwardly against pain.",
        Lore: "Wolfsbane: herders of the north tip their wolf arrows with it and bury the wolf where it falls.");
    public static Flora DeadlyNightshade => new(
        Ids.DeadlyNightshade, "Deadly nightshade",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Perennial of about 0.9 m of woods, thickets and hedges on limy ground. The whole plant is very poisonous, most of all the root and the ripe berries. It widens the pupils.",
        Lore: "Courtesans drop it in the eyes to look wide awake, and in the cup to make sure the other does not.");
    public static Flora Hemlock => new(
        Ids.Hemlock, "Hemlock",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.TemperateGrassland, Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Biennial of about 2 m of waste ground and damp places. Very poisonous, the seeds most: death comes by suffocation. Once given as a sedative and against pain.",
        Lore: "The cup that the old city courts offered a condemned citizen, as a courtesy.");
    public static Flora Rhubarb => new(
        Ids.Rhubarb, "Rhubarb",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.ColdDesert],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Clumping perennial of up to 3 m of scrub, rocky ground and streamsides at high elevation. The root is a laxative and a tonic for the digestion. The leaves are poisonous.",
        Lore: "It crosses half the world by caravan, and each hand that carries it doubles the price.");
    public static Flora Glasswort => new(
        Ids.Glasswort, "Glasswort",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.ColdDesert, Biome.Ids.Mangrove],
        Sea: true,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Annual of about 0.3 m of coastal sands, mudflats and salt marsh. The young stems are a pot herb. The ash is rich in soda, for soap and glass.",
        Lore: "Brinefolk soda burners and glassmakers cut it by the cartload at the autumn low tides.");
    public static Flora CloverAndLucerne => new(
        Ids.CloverAndLucerne, "Clover and lucerne",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.TemperateGrassland, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Perennials of meadows and pastures, lucerne with a deep taproot. They feed the soil and are dug in as green manure. Leaves and sprouts are eaten. A yellow dye.",
        Lore: "\"Clover in, wheat out\" is the whole of Halfling farming as they explain it to others.");
    public static Flora Silphium => new(
        Ids.Silphium, "Silphium",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.HotDesert],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "A herb of one dry coast whose juice was prized as medicine and perfume and sold for its weight in silver. It vanished when the land was let for sheep, and the last stalk found was sent to the emperor as a curiosity. Extinct in our world. Its relative the giant fennel is a perennial of 2.5 m of dry hills whose gum is burnt as incense and whose pith is a slow tinder.",
        Lore: "Here it survives in a few zones. The Saltroad clans that hold them do not say which.");
    public static Flora Dittany => new(
        Ids.Dittany, "Dittany",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Perennial of about 0.2 m of shady rocks in dry high mountains, native to one island. Once a wound herb. The leaves flavour drink and make a tea.",
        Lore: "Wounded goats are said to seek it out, and goatherds to follow the goats.");
    public static Flora Aloe => new(
        Ids.Aloe, "Aloe",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.HotDesert, Biome.Ids.ThornScrub],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen succulent of 0.6 to 1 m of maritime sands and rocks. The leaf gel is laid on wounds and burns. The sap is a laxative.",
        Lore: "Every caravan cook grows one in a pot on the lead camel.");
    public static Flora Senna => new(
        Ids.Senna, "Senna",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.HotDesert, Biome.Ids.ThornScrub, Biome.Ids.Savanna],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous shrub to 3 m of semi-desert scrub, grassland and riverbanks. Leaves and pods are an old purge.",
        Lore: "Sold in the night markets of the Duskreaders next to the dates, as its remedy.");
    public static Flora DevilsClaw => new(
        Ids.DevilsClaw, "Devil's claw",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.ThornScrub, Biome.Ids.Savanna],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Sprawling perennial with fleshy tubers, of veld and waste ground on clay or sand. The bitter root eases pain and swelling. The spiny fruits lame the feet.",
        Lore: "Sunlander herders dig the root for their own joints and curse the fruit for their cattle's hooves.");
    public static Flora HolyBasil => new(
        Ids.HolyBasil, "Holy basil",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.TropicalDryForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Aromatic perennial of 0.3 to 1 m with a woody base. A remedy for fevers, colds and the digestion. The stems are cut into prayer beads, and the oil repels insects.",
        Lore: "A pot of it stands in every Rainkeeper courtyard. The house is not a house until it is planted.");
    public static Flora Ipecac => new(
        Ids.Ipecac, "Ipecac",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Shrub of about 0.5 m of the rain forest understorey. The root brings up vomit and phlegm and is given for coughs and dysentery. An overdose is dangerous.",
        Lore: "What a Bitterblood antidote maker reaches for first: most poisons are best met coming back up.");
    public static Flora GingerAndTurmeric => new(
        Ids.GingerAndTurmeric, "Ginger and turmeric",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Perennial herbs of about 1 m with spreading rhizomes, known only from cultivation. Ginger flavours food and settles the stomach. Turmeric is a spice and a yellow to orange dye for silk and wool.",
        Lore: "Rainkeeper brides are rubbed yellow with turmeric.");
    public static Flora ThornApple => new(
        Ids.ThornApple, "Thorn apple",
        Type: FloraType.Herb,
        Biomes: [Biome.Ids.HotDesert, Biome.Ids.ThornScrub, Biome.Ids.TropicalDryForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Erect annual to 2 m of waste places and sandy riverbanks. All parts are poisonous and narcotic. Given for asthma and pain and before surgery. The gap between dose and death is small.",
        Lore: "A Sunlander diviner takes it once, at initiation, and speaks of what he saw for the rest of his life.");
    public static Flora CloudberryAndCrowberry => new(
        Ids.CloudberryAndCrowberry, "Cloudberry and crowberry",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.Tundra, Biome.Ids.BorealForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Low plants of about 0.3 m of cool bogs, moors and mountain tops. Both fruits are eaten raw or cooked and give a purple dye.",
        Lore: "Cloudberry bogs are owned by families in Northmen law, and trespass in berry time is paid for in silver.");
    public static Flora Bilberry => new(
        Ids.Bilberry, "Bilberry",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.Tundra, Biome.Ids.BorealForest, Biome.Ids.TemperateMixedForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Suckering shrub of about 0.2 m of heaths, moors and woods on acid soil. Sweet fruit for eating and preserves. A blue or black dye and an ink from the fruit.",
        Lore: "Children come home blue to the elbows, and the scribe buys what they did not eat.");
    public static Flora RaspberryAndBramble => new(
        Ids.RaspberryAndBramble, "Raspberry and bramble",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest, Biome.Ids.TemperateRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Suckering shrub of about 2 m of hedgerows, woodland edges and neglected land. Fruit, shoots and a leaf tea that is given in childbirth. A purple-blue dye.",
        Lore: "The hedge that feeds the poor. No lord has managed to tax it.");
    public static Flora Salmonberry => new(
        Ids.Salmonberry, "Salmonberry",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.TemperateRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous shrub of about 1.8 m of moist places in and around woods on the wet coast. Fruit and peeled shoots are eaten. The leaves and root are astringent.",
        Lore: "It ripens when the first salmon run, and is eaten with them.");
    public static Flora SeaBuckthorn => new(
        Ids.SeaBuckthorn, "Sea buckthorn",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.ColdDesert],
        Sea: true,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous thorny shrub of about 6 m of coasts, dunes and sea cliffs, and inland across Asia. The sour fruit and its oil are a tonic and are laid on burns. Yellow and brown dyes, fuel and charcoal. It holds loose soil.",
        Lore: "Grass riders feed it to tired horses, and their word for it means \"shining horse\".");
    public static Flora Hazel => new(
        Ids.Hazel, "Hazel",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous shrub or tree of about 6 m of woods and hedgerows. Nuts and their oil. The rods make baskets. Charcoal.",
        Lore: "A forked hazel rod finds water and ore in the right hands. Every well-finder owns one, and no two agree on how it is held.");
    public static Flora Apple => new(
        Ids.Apple, "Apple",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous tree of about 9 m, not known truly wild. The fruit is eaten raw, cooked and dried. The wood is turned and burnt. The seeds are poisonous in quantity.",
        Lore: "Halflings keep an orchard behind every burrow and sell cider to people who have never seen a Halfling sober or drunk.");
    public static Flora SweetChestnut => new(
        Ids.SweetChestnut, "Sweet chestnut",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous tree to about 30 m of mountain woods. The nuts are eaten roasted or ground to flour. Good fuel, fence posts and carpentry. The bark tans.",
        Lore: "The bread tree of hill villages that have no ploughland.");
    public static Flora Walnut => new(
        Ids.Walnut, "Walnut",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Rounded deciduous tree of about 20 m. Nuts and oil. Dyes and a tannin. A fine timber and a drying oil for paint.",
        Lore: "Planted at a son's birth for the furniture of his wedding. Nothing grows under it, and nobody sleeps there twice.");
    public static Flora Olive => new(
        Ids.Olive, "Olive",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Slow evergreen tree of about 10 m of woods and scrub in dry rocky places. The cured fruit is eaten. The oil is food, medicine, soap, lamp fuel and lubricant. A hard wood for turning.",
        Lore: "A grove outlives the realm that planted it. Swiftborn pickers were made for the harvest and are still paid by it.");
    public static Flora Fig => new(
        Ids.Fig, "Fig",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.HotDesert],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous tree of about 6 m among rocks and scrub on hot dry soils. The fruit is eaten fresh and dried and loosens the bowels. The latex curdles milk and burns the eyes.",
        Lore: "The traveller's tree: it fruits twice and asks for nothing. To cut one down by a road is a curse.");
    public static Flora Pomegranate => new(
        Ids.Pomegranate, "Pomegranate",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.HotDesert, Biome.Ids.ThornScrub],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous shrub or small tree of 4 to 10 m on dry limestone soils. The fruit and juice are eaten. Rind and flowers give a red dye, an ink and a tannin. The bark kills tapeworm and can kill the patient.",
        Lore: "Whoever eats in the house of the dead stays there, the old stories say. Saltroad hosts offer one to seal a debt.");
    public static Flora Almond => new(
        Ids.Almond, "Almond",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous tree of about 6 m of thickets and rocky places. The seeds are eaten raw, roasted and ground, and give an oil for soap and the skin. The bitter kind is poisonous.",
        Lore: "The first blossom of the year. Poisoners prize the bitter tree that looks the same.");
    public static Flora Carob => new(
        Ids.Carob, "Carob",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen tree of about 15 m of rocky places near the sea. The sweet pods are eaten or ground and feed stock. The seed gives a flour and a gum.",
        Lore: "Jewellers weigh gems against its seeds, which are all of one weight, or so the jewellers say.");
    public static Flora Citron => new(
        Ids.Citron, "Citron",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateBroadleafForest, Biome.Ids.TropicalDryForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen shrub or small tree to 4 m, known only in cultivation. The fruit and its candied peel are eaten. A perfume, and a repellent of moths.",
        Lore: "A ship that carries them loses no teeth, and Canal folk captains guard the knowledge like a chart.");
    public static Flora DatePalm => new(
        Ids.DatePalm, "Date palm",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.HotDesert],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen palm of 25 to 30 m, not known truly wild. The fruit is a staple and a sweetener. Sap, thatch, fibre for rope, baskets and mats, wood and fuel.",
        Lore: "The Saltroad date gardener counts his palms as a herder counts cattle, and knows each by the taste.");
    public static Flora PricklyPear => new(
        Ids.PricklyPear, "Prickly pear",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.HotDesert, Biome.Ids.ThornScrub],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen cactus to about 5 m of dry, rocky places. The sweet fruit and the cooked pads are eaten. The pads feed stock, and the plant makes a fence. The fine barbed spines stay in the skin. It is the host of the cochineal insect.",
        Lore: "A hedge that feeds the goats, the children and the dyer.");
    public static Flora Jujube => new(
        Ids.Jujube, "Jujube",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.HotDesert, Biome.Ids.ThornScrub],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast, often thorny deciduous tree of about 10 m on dry stony slopes. The fruit is eaten fresh and dried and is a tonic for sleep. Fuel, charcoal and hedging.",
        Lore: "Travellers who eat it in a strange land are said to forget the way home. The innkeepers who serve it do not deny this.");
    public static Flora Watermelon => new(
        Ids.Watermelon, "Watermelon",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.HotDesert, Biome.Ids.ThornScrub, Biome.Ids.Savanna],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Trailing annual with stems to 4 m of open ground in desert country. The fruit is water and food. The seeds are roasted and pressed for oil.",
        Lore: "The wild kind is the hunter's well. Duskreaders find the cool fruit in the dark as others find a lamp.");
    public static Flora Shea => new(
        Ids.Shea, "Shea",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.Savanna],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Deciduous tree of 7 to 15 m with a dense spreading crown, of open parkland savanna. The seed fat is shea butter. Timber and charcoal.",
        Lore: "The women's tree: the nuts and the butter money are theirs by Sunlander custom.");
    public static Flora Tamarind => new(
        Ids.Tamarind, "Tamarind",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.Savanna, Biome.Ids.TropicalDryForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Slow tree of 20 to 30 m of low woodland, savanna and riverbanks, often by termite mounds. Pods, leaves and seeds are eaten. Timber, charcoal, a tannin and a leaf dye.",
        Lore: "The sour pulp polishes brass, and temple lamps are cleaned with nothing else.");
    public static Flora Mango => new(
        Ids.Mango, "Mango",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Large evergreen of 10 to 45 m with an umbrella crown. Fruit. Timber for building and boats. Bark and leaves dye silk. The sap can raise a rash.",
        Lore: "A Rainkeeper king is remembered by the mango groves he planted along the roads.");
    public static Flora BananaAndPlantain => new(
        Ids.BananaAndPlantain, "Banana and plantain",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen giant herb of about 3 m of moist ravines and slopes. Fruit, flower and stem core are eaten. Fibre for cloth, rugs and paper. The leaves wrap food.",
        Lore: "The plate, the roof in a shower and the meal are the same plant.");
    public static Flora Coconut => new(
        Ids.Coconut, "Coconut",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest, Biome.Ids.Mangrove],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Single-stemmed palm to 30 m of tropical seashores. The seed gives food, milk and oil. The husk fibre makes mats and rope. Timber, and charcoal from the shell.",
        Lore: "It floats to a new shore by itself. Shoalfolk claim a beach by planting three.");
    public static Flora Cacao => new(
        Ids.Cacao, "Cacao",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Small evergreen tree of about 8 m of the understorey of wet lowland rain forest. The seeds give cocoa and a fat.",
        Lore: "Boughwalkers drink it bitter and sell it to people who add honey and call it a luxury.");
    public static Flora KolaNut => new(
        Ids.KolaNut, "Kola nut",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen understorey tree of 9 to 12 m of lowland forest. The seeds are a stimulant, chewed or made into drink. Timber for furniture and boats.",
        Lore: "Split and shared before any Sunlander bargain. To refuse the half is to refuse the deal.");
    public static Flora OilPalm => new(
        Ids.OilPalm, "Oil palm",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Single-stemmed palm of 20 to 30 m of open forest on wet sandy soils by rivers. Palm oil and palm wine. The leaflets give rope fibre and the shells fuel a furnace.",
        Lore: "Sunlander smelters fire their furnaces with the shells and oil their iron with the fruit.");
    public static Flora BrazilNut => new(
        Ids.BrazilNut, "Brazil nut",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Very large evergreen of 25 to 56 m on deep alluvial soil that rarely floods. The seeds are eaten. Durable timber.",
        Lore: "The fruit falls like a thrown stone. Gatherers work in wide hats and short visits.");
    public static Flora ArecaPalm => new(
        Ids.ArecaPalm, "Areca palm",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Single-stemmed palm of 15 to 30 m of the understorey of wet forest. The seed is chewed as a stimulant. A tannin for dyeing. Too much brings vomiting and stupor.",
        Lore: "Offered to every guest in Rainkeeper country. The red spit on a road tells how far the next town is.");
    public static Flora SagoPalm => new(
        Ids.SagoPalm, "Sago palm",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.TropicalRainForest, Biome.Ids.Mangrove],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Clumping palm of 6 to 25 m of lowland freshwater swamp. The pith of the stem is washed for starch, and a stem dies after it flowers. The leaves thatch.",
        Lore: "One trunk feeds a family for a month, and Bitterbloods farm nothing else.");
    public static Flora PalmyraPalm => new(
        Ids.PalmyraPalm, "Palmyra palm",
        Type: FloraType.Fruit,
        Biomes: [Biome.Ids.Savanna, Biome.Ids.TropicalDryForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Very tall single-stemmed palm of 20 to 30 m of hot dry monsoon country on sandy and alluvial soil. Sap, fruit and young seeds are food. Timber, fibre and thatch.",
        Lore: "The leaf is the Rainkeeper scribe's page, scratched with a stylus and rubbed with soot.");
    public static Flora Cottongrass => new(
        Ids.Cottongrass, "Cottongrass",
        Type: FloraType.Grass,
        Biomes: [Biome.Ids.Tundra, Biome.Ids.BorealForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Sedge of about 0.6 m of peat bogs, acid meadows and marshes. The white seed hairs make candle wicks, tinder and pillow stuffing. The leaves are woven into mats.",
        Lore: "When the bog turns white, the reindeer calves have been born and the herders may move.");
    public static Flora FeatherGrass => new(
        Ids.FeatherGrass, "Feather grass",
        Type: FloraType.Grass,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.TemperateGrassland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "The plumed bunch grass that gives the steppe its silver sheen in the wind. General knowledge no page on it could be opened.",
        Lore: "Grass riders say the steppe has a pelt, and that it should be stroked the right way: they ride with the wind when they can.");
    public static Flora Tallgrass => new(
        Ids.Tallgrass, "Tallgrass",
        Type: FloraType.Grass,
        Biomes: [Biome.Ids.TemperateGrassland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Clump-forming perennial grass about 2 m tall of prairies, open ground and open woods. Forage and hay for horses and cattle.",
        Lore: "A rider can be lost in it standing. Widegaze build their mounds to see over it.");
    public static Flora WildBarley => new(
        Ids.WildBarley, "Wild barley",
        Type: FloraType.Grass,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.TemperateGrassland, Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "The wild grass from which barley was bred about ten thousand years ago. Barley resists dry heat, grows from the subarctic to the desert edge, and is fodder, malt for beer, and bread and porridge.",
        Lore: "Gnome seedsmen keep the wild grass in sealed jars beside the tame, in case the tame is lost again.");
    public static Flora Esparto => new(
        Ids.Esparto, "Esparto",
        Type: FloraType.Grass,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.HotDesert],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Grass of 1 to 1.2 m with clustered wiry stems, of dry sandy soil near southern coasts. Fibre for ropes, sandals, baskets and mats. The leaves make paper. Young plants are forage.",
        Lore: "The sandals of every Saltroad porter, and the rope of every well.");
    public static Flora ReedAndCattail => new(
        Ids.ReedAndCattail, "Reed and cattail",
        Type: FloraType.Grass,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.TemperateGrassland, Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest, Biome.Ids.TemperateRainForest, Biome.Ids.Mangrove],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Tall perennials of 1.5 to 3.6 m of shallow water and wet ground, found almost worldwide. Reed thatches and makes baskets, paper and string. Cattail gives starchy roots, mats, tinder, rush lights and stuffing.",
        Lore: "A marsh village owes its lord reeds, not grain, and thatches his hall every seventh year.");
    public static Flora Papyrus => new(
        Ids.Papyrus, "Papyrus",
        Type: FloraType.Grass,
        Biomes: [Biome.Ids.HotDesert, Biome.Ids.Savanna, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Clump-forming sedge to 5 m in great stands in swamps, shallow lakes and along streams. Paper, boats, cordage, sandals, mats and huts. Rhizomes and stems are eaten. Herodotus has the marsh people eat the lower stalk baked.",
        Lore: "The archives of the Old Realms were written on it, and what survives of them survives where it is dry.");
    public static Flora Bamboo => new(
        Ids.Bamboo, "Bamboo",
        Type: FloraType.Grass,
        Biomes: [Biome.Ids.TemperateBroadleafForest, Biome.Ids.TemperateRainForest, Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast evergreen giant grass of about 8 m, of woodland and mountain slopes. The young shoots are eaten. Timber, water pipes, weaving and paper.",
        Lore: "Canal folk scaffolding, water pipes and brush handles. It flowers once in a lifetime, and a famine follows the rats that follow the seed.");
    public static Flora ElephantGrass => new(
        Ids.ElephantGrass, "Elephant grass",
        Type: FloraType.Grass,
        Biomes: [Biome.Ids.Savanna, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Clumping grass with cane-like stems of 3 to 7 m, of damp grassland and forest edges. Forage. Fences, huts and thatch.",
        Lore: "The grass that hides the elephant and the lion. Sunlander herders burn it at the end of the dry season and walk behind the fire.");
    public static Flora Sorghum => new(
        Ids.Sorghum, "Sorghum",
        Type: FloraType.Grass,
        Biomes: [Biome.Ids.ThornScrub, Biome.Ids.Savanna],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Vigorous annual grass up to 5 m of the semi-arid tropics. Grain and flour, and a syrup from the sweet stems. Brooms, fencing, mats and roofing. The young or wilted plant is poisonous to stock.",
        Lore: "Millet and sorghum are the Sunlander grains, and the beer of every funeral.");
    public static Flora SugarCane => new(
        Ids.SugarCane, "Sugar cane",
        Type: FloraType.Grass,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Large perennial grass with canes of 2 to 3 m and more, known only from cultivation. Sugar, syrup and molasses. The stem is chewed.",
        Lore: "White sugar is a Rainkeeper secret and a physician's drug everywhere else.");
    public static Flora WildRice => new(
        Ids.WildRice, "Wild rice",
        Type: FloraType.Grass,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest, Biome.Ids.Mangrove],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Perennial grass to 2 m of swamps, pond and stream edges and ditches, in water to 30 cm. The seed is cooked like rice and is a famine food. It crosses with the crop and is a weed of the paddy.",
        Lore: "Rainkeeper reservoir keepers weed it out of the paddies and eat it in bad years.");
    public static Flora Hops => new(
        Ids.Hops, "Hops",
        Type: FloraType.Vine,
        Biomes: [Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast perennial climber of about 7 m of riverbanks and moist thickets. The cones flavour beer and bring sleep. Young shoots are eaten. Stem fibre for cloth and paper. The page read describes the plant from another continent's range.",
        Lore: "The line between ale lands and beer lands is the hop line, and brewers have fought over it.");
    public static Flora GrapeVine => new(
        Ids.GrapeVine, "Grape vine",
        Type: FloraType.Vine,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast deciduous climber of about 15 m of riversides and damp woods. The fruit is eaten fresh and dried and made into wine. The leaves are eaten. Seed oil and cream of tartar.",
        Lore: "The vineyards of the Old Realms went wild in the Ashen Years. The Swiftborn were made to dress them.");
    public static Flora BlackPepper => new(
        Ids.BlackPepper, "Black pepper",
        Type: FloraType.Vine,
        Biomes: [Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Woody climber to 10 m with clinging roots. The dried fruit is black and white pepper. A remedy for the digestion and for fever. Pliny knew the long, the white and the black kind and their prices.",
        Lore: "Counted out by the corn in northern markets, and taken as rent.");
    public static Flora Vanilla => new(
        Ids.Vanilla, "Vanilla",
        Type: FloraType.Vine,
        Biomes: [Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Climbing orchid with a succulent stem of 5 to 15 m and aerial roots, of warm wet lowland forest. The cured seed pods flavour sweet food and scent perfume.",
        Lore: "Each flower opens for one morning and is fertilised by hand. Boughwalker fingers are the right length.");
    public static Flora Rattan => new(
        Ids.Rattan, "Rattan",
        Type: FloraType.Vine,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Spiny climbing palm with stems as thick as a finger that pass 30 m. The stems make baskets, furniture, rope and hanging bridges. The shoots are eaten.",
        Lore: "The Boughwalker high roads are rattan, renewed strand by strand so that no bridge is ever old or new.");
    public static Flora CurareVine => new(
        Ids.CurareVine, "Curare vine",
        Type: FloraType.Vine,
        Biomes: [Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Woody climber with stems to 30 m into the canopy. The source of an arrow poison that kills by stopping the breath, and only if it enters the blood: swallowed, it does no harm.",
        Lore: "A hunter tests the brew on a frog and counts its jumps. Three is good poison.");
    public static Flora Yam => new(
        Ids.Yam, "Yam",
        Type: FloraType.Vine,
        Biomes: [Biome.Ids.Savanna, Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Perennial climber with yearly stems to 15 m and a large tuber, not known wild. The tuber is boiled or baked. Raw, it is toxic.",
        Lore: "The yam barn shows a Sunlander farmer's standing, and the first tuber of the year is the king's.");
    public static Flora BottleGourd => new(
        Ids.BottleGourd, "Bottle gourd",
        Type: FloraType.Vine,
        Biomes: [Biome.Ids.ThornScrub, Biome.Ids.Savanna, Biome.Ids.TropicalDryForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fast annual climber with stems of about 9 m, not known wild. The young fruit is eaten. The hard dry shell makes bottles, bowls, ladles and instruments.",
        Lore: "The first pot and the first drum. A hunter calls the jaguar with one.");
    public static Flora Colocynth => new(
        Ids.Colocynth, "Colocynth",
        Type: FloraType.Vine,
        Biomes: [Biome.Ids.HotDesert, Biome.Ids.ThornScrub],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Trailing perennial of sand dunes with a woody root. The dried pulp of the unripe fruit is a violent purge and a poison in excess. The seeds are roasted and give a lamp oil.",
        Lore: "The bitter apple: it looks like water in the sand and has killed more lost men than thirst.");
    public static Flora FlyAgaric => new(
        Ids.FlyAgaric, "Fly agaric",
        Type: FloraType.Fungus,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest, Biome.Ids.TemperateRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Mushroom with a red to orange cap set with white warts, of forests and pastures of the temperate and boreal north. Poisonous and hallucinogenic: sickness and confusion, rarely death. Once used to kill flies.",
        Lore: "Northmen seers eat it dried before they speak for the dead. The reindeer find it first.");
    public static Flora Cep => new(
        Ids.Cep, "Cep",
        Type: FloraType.Fungus,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest, Biome.Ids.TemperateRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Mushroom with pores in place of gills that lives with the roots of spruce, pine, oak and beech. Valued for its nutty taste and meaty flesh.",
        Lore: "Dwarves and Gnomes grow mushrooms in the dark. This one they have to walk out and find, like everyone else.");
    public static Flora Truffle => new(
        Ids.Truffle, "Truffle",
        Type: FloraType.Fungus,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Round fruiting body that grows underground on tree roots in open woodland on chalky soil. A prized food. Pliny describes it as a growth without root in dry sandy ground and rates the southern kind highest.",
        Lore: "Found with a pig or a dog. Stillfaces, whose nose is as keen as a hound's, need neither.");
    public static Flora DeathCap => new(
        Ids.DeathCap, "Death cap",
        Type: FloraType.Fungus,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Mushroom with a greenish yellow to tan cap of 4 to 16 cm, white gills, a ring and a bulb at the base, near oaks, birches and elms. It causes most deaths by mushroom, and cooking does not make it safe.",
        Lore: "Bitterbloods eat toadstools at table. A guest who is served the same dish should think about why.");
    public static Flora FairyRing => new(
        Ids.FairyRing, "Fairy ring",
        Type: FloraType.Fungus,
        Biomes: [Biome.Ids.TemperateGrassland, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "A fungus that grows outward underground in a circle and puts up its mushrooms as a ring that widens each year. Old rings can be hundreds of metres across.",
        Lore: "Nobody ploughs through one. The Elves say the ring is a door, and do not say to where.");
    public static Flora Ergot => new(
        Ids.Ergot, "Ergot",
        Type: FloraType.Fungus,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.TemperateGrassland, Biome.Ids.TemperateMixedForest, Biome.Ids.Savanna],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "A fungus of rye, and of sorghum and pearl millet, that replaces the grain with purple-black horns. Bread from such rye brings convulsions, visions, gangrene and death. In small doses it stops bleeding after childbirth.",
        Lore: "A village that dances and burns in a wet year has eaten the rye wolf's bread.");
    public static Flora Foxfire => new(
        Ids.Foxfire, "Foxfire",
        Type: FloraType.Fungus,
        Biomes: [Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest, Biome.Ids.TemperateRainForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "The glow of rotting wood, made by luminous fungi on dead wood in moist forest, most often in the tropics.",
        Lore: "Lanternkin mark their night paths with foxfire logs.");
    public static Flora SnowAlgae => new(
        Ids.SnowAlgae, "Snow algae",
        Type: FloraType.Moss,
        Biomes: [Biome.Ids.IceAndSnow, Biome.Ids.Tundra],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Algae that live on the surface of snow and ice and stain it red.",
        Lore: "Red snow is the blood of the amarok's last kill. Hoarkin step around it.");
    public static Flora IceEdgeLichensAndMosses => new(
        Ids.IceEdgeLichensAndMosses, "Ice-edge lichens and mosses",
        Type: FloraType.Moss,
        Biomes: [Biome.Ids.IceAndSnow, Biome.Ids.Tundra],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Lichens and mosses are almost the whole plant cover of the icy barrens, with a very few flowering plants in the most sheltered places.",
        Lore: "The ring of grey on a rock tells a Hoarkin guide how long the ice has been gone from it.");
    public static Flora ReindeerLichen => new(
        Ids.ReindeerLichen, "Reindeer lichen",
        Type: FloraType.Moss,
        Biomes: [Biome.Ids.Tundra, Biome.Ids.BorealForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Bushy, branched lichen about 8 cm high that covers great areas of tundra and taiga and grows a few millimetres a year. The winter grazing of reindeer, moose and musk ox. A spirit is distilled from it.",
        Lore: "Grazed ground takes a generation to grow back, so a herding family's round is as long as a life.");
    public static Flora IcelandMoss => new(
        Ids.IcelandMoss, "Iceland moss",
        Type: FloraType.Moss,
        Biomes: [Biome.Ids.Tundra, Biome.Ids.BorealForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Branched bushy lichen about 7 cm high, brown to grey-white, of alpine and northern ground. Soaked, dried and ground, it goes into bread, soups and jellies. Reindeer and stock eat it.",
        Lore: "The bread of the Ashen Years in the north, and still the bread of the last weeks of winter.");
    public static Flora BeardLichen => new(
        Ids.BeardLichen, "Beard lichen",
        Type: FloraType.Moss,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateRainForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Yellow or greenish hanging lichen of tree branches, in humid mountains up to 1.5 m long. An old remedy for coughs. Some kinds give an orange dye. It burns readily when dry.",
        Lore: "Old forest wears a beard. Elves judge a wood's age and health by it and settle only under bearded trees.");
    public static Flora DyeLichen => new(
        Ids.DyeLichen, "Dye lichen",
        Type: FloraType.Moss,
        Biomes: [Biome.Ids.Tundra, Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateRainForest, Biome.Ids.Volcano],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Lichens of sea rocks that give a purple dye, orchil, when fermented. It dyed silk, wool and parchment and was the cheap everyday purple.",
        Lore: "The poor man's purple. Sumptuary law forbids it as strictly as the real one, and is obeyed less.");
    public static Flora PeatMoss => new(
        Ids.PeatMoss, "Peat moss",
        Type: FloraType.Moss,
        Biomes: [Biome.Ids.Tundra, Biome.Ids.BorealForest, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Mosses in dense cushions up to 30 cm tall of bogs, swamps and lake shores. The dead cells hold twenty times their weight in water. Dried peat is fuel. The moss dresses wounds and serves as bedding and lamp wick.",
        Lore: "What sinks in a bog does not rot. The Northmen have found Old Realms soldiers in the peat with their faces on.");
    public static Flora Bracken => new(
        Ids.Bracken, "Bracken",
        Type: FloraType.Moss,
        Biomes: [Biome.Ids.TemperateGrassland, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest, Biome.Ids.TemperateRainForest, Biome.Ids.Volcano],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Fern with creeping black rhizomes and fronds that can reach 5 m, one of the most widespread plants and a weed of pasture. The fronds thatch and are fed to animals, though the plant is toxic.",
        Lore: "See fern seed.");
    public static Flora Kelp => new(
        Ids.Kelp, "Kelp",
        Type: FloraType.Aquatic,
        Biomes: [],
        Sea: true,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Large brown seaweeds of cold coasts, with blades of 1 to 3 m and giant kinds of 60 m. A forest for fish. The ash gave potash and iodine.",
        Lore: "Shoalfolk of the cold branch dive the kelp coasts, greased with seal fat.");
    public static Flora Eelgrass => new(
        Ids.Eelgrass, "Eelgrass",
        Type: FloraType.Aquatic,
        Biomes: [Biome.Ids.Mangrove],
        Sea: true,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Flowering plants with long leaves that grow from rhizomes in shallow, muddy or sandy coastal water. Food and shelter for sea life. The dried leaves packed glass and stuffed cushions. Dugongs graze such beds.",
        Lore: "Shoalfolk fence the meadows where their dugongs graze and count them as pasture.");
    public static Flora Lotus => new(
        Ids.Lotus, "Lotus",
        Type: FloraType.Aquatic,
        Biomes: [Biome.Ids.TemperateBroadleafForest, Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Water plant about 1 m tall with a tuberous rootstock in the mud of large lakes. Roots, young leaves, stems and seeds are eaten. The leaves serve as plates and wrappers. Herodotus has the marsh people bake bread from a lotus.",
        Lore: "It rises clean out of mud. Every Rainkeeper temple pond grows it.");
    public static Flora WaterChestnut => new(
        Ids.WaterChestnut, "Water chestnut",
        Type: FloraType.Aquatic,
        Biomes: [Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest, Biome.Ids.TropicalDryForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Floating annual of slow rivers, lakes and ponds. The seed is eaten cooked or ground: raw, it is toxic. An important crop in the east. The seeds are strung as beads.",
        Lore: "Canal folk grow it in the same water as the fish and the ducks and tax all three.");
    public static Flora WaterHyssop => new(
        Ids.WaterHyssop, "Water hyssop",
        Type: FloraType.Aquatic,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.Mangrove],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Creeping perennial herb of estuary mud flats, channel banks and wet fields. A chief remedy for complaints of the nerves. The leaves are eaten.",
        Lore: "Rainkeeper pupils are dosed with it before the examination of the scribes.");
    public static Flora Taro => new(
        Ids.Taro, "Taro",
        Type: FloraType.Aquatic,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 1,
        MinSupernatural: 0,
        StandsInFor: null,
        Description: "Evergreen perennial of 0.4 to 2 m with a large tuber, of low stream and river banks. Corm, leaves and stems are eaten cooked. Raw, they burn the mouth.",
        Lore: "The first crop planted on new-cleared wet ground, before anyone trusts it with rice.");
    public static Flora FrostLotus => new(
        Ids.FrostLotus, "Frost-lotus",
        Type: FloraType.Arcane,
        Biomes: [Biome.Ids.Tundra],
        Sea: false,
        Frequency: 0.25,
        MinSupernatural: 60,
        StandsInFor: null,
        Description: "A pale water flower that opens on tundra lakes and rivers for the few days between the thaw and the midges, and whose petals stay frozen in the hand.",
        Lore: "Hearthbloods, whose blood is at fever heat, pay anything for it: it is the one thing that cools them.");
    public static Flora Glowcap => new(
        Ids.Glowcap, "Glowcap",
        Type: FloraType.Arcane,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest, Biome.Ids.TemperateRainForest, Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 0.25,
        MinSupernatural: 60,
        StandsInFor: null,
        Description: "A mushroom that glows steadily, bright enough to read by, in limestone country: cave mouths, sinkholes and the roots above them. Foxfire is its faint natural cousin.",
        Lore: "Gnome and Dwarf halls are lit with it. It dims when someone in the hall lies, the Gnomes claim.");
    public static Flora Elderwood => new(
        Ids.Elderwood, "Elderwood",
        Type: FloraType.Arcane,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest, Biome.Ids.TemperateRainForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 0.25,
        MinSupernatural: 60,
        StandsInFor: null,
        Description: "A tree of any forest kind that has stood since the Dawn and woken a little. The wood does not rot and remembers the shape it is given.",
        Lore: "Some elderwoods are Amberbloods who took root. To fell one unasked is murder in their law and a fortune in everyone else's.");
    public static Flora ElvenSapflower => new(
        Ids.ElvenSapflower, "Elven sapflower",
        Type: FloraType.Arcane,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 0.25,
        MinSupernatural: 60,
        StandsInFor: null,
        Description: "A small golden flower of low woodland whose sap keeps what is steeped in it from spoiling.",
        Lore: "Elves plant it where one of their own lies. A meadow of it is a graveyard, and its keepers do not sell.");
    public static Flora Dreamleaf => new(
        Ids.Dreamleaf, "Dreamleaf",
        Type: FloraType.Arcane,
        Biomes: [Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest, Biome.Ids.TemperateRainForest],
        Sea: false,
        Frequency: 0.25,
        MinSupernatural: 60,
        StandsInFor: null,
        Description: "A broad-leaved shrub of wet tropical highlands, which carry temperate biomes in the generator. The chewed leaf gives true dreams: of what is, not of what will be.",
        Lore: "A Rainkeeper astrologer who is caught using it is dismissed for cheating.");
    public static Flora Mandrake => new(
        Ids.Mandrake, "Mandrake",
        Type: FloraType.Arcane,
        Biomes: [Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateBroadleafForest],
        Sea: false,
        Frequency: 0.25,
        MinSupernatural: 60,
        StandsInFor: null,
        Description: "The real plant is a perennial rosette of open woodland, deserted fields and stony places. All parts are poisonous. It was a narcotic and a purge, and it holds hyoscine. Pliny's diggers take care that the wind does not blow in their faces, draw three circles round it with a sword and face west as they pull. The juice was given before cutting to dull the pain.",
        Lore: "The scream is why a dog is tied to the root, in the tale every digger tells and none has tested.");
    public static Flora Moly => new(
        Ids.Moly, "Moly",
        Type: FloraType.Arcane,
        Biomes: [Biome.Ids.WoodlandAndShrubland],
        Sea: false,
        Frequency: 0.25,
        MinSupernatural: 90,
        StandsInFor: null,
        Description: "A herb with a black root and a white flower. Men cannot dig it, only gods. It guards the one who carries it against drugs and spells.",
        Lore: "Sold in every market by people who could not have dug it.");
    public static Flora FernSeed => new(
        Ids.FernSeed, "Fern seed",
        Type: FloraType.Arcane,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest, Biome.Ids.TemperateRainForest],
        Sea: false,
        Frequency: 0.25,
        MinSupernatural: 75,
        StandsInFor: null,
        Description: "The seed of the fern, which has none. It is said to bloom like gold or fire on Midsummer Eve. Whoever catches it finds buried treasure, and kept among coins it stops them from growing fewer. The fern itself is bracken.",
        Lore: "Thieves wait in the bracken at midsummer with a white cloth. Guards wait for the thieves.");
    public static Flora PerindensTree => new(
        Ids.PerindensTree, "Perindens tree",
        Type: FloraType.Arcane,
        Biomes: [Biome.Ids.Savanna, Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 0.25,
        MinSupernatural: 75,
        StandsInFor: null,
        Description: "A tree of the hot east with sweet fruit. Doves live in its branches and its shade, and the dragon, their enemy, fears both the tree and its shadow and keeps to the far side.",
        Lore: "A village under one sleeps without a watch. It pays for that in doves.");
    public static Flora VegetableLamb => new(
        Ids.VegetableLamb, "Vegetable lamb",
        Type: FloraType.Arcane,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.ColdDesert, Biome.Ids.TemperateGrassland],
        Sea: false,
        Frequency: 0.25,
        MinSupernatural: 75,
        StandsInFor: null,
        Description: "A plant of the steppe whose gourd-like fruit opens on a small living lamb, as the old travellers' tale has it.",
        Lore: "Grass riders say it is cotton, described by someone who had seen neither cotton nor a lamb. They are not always right.");
    public static Flora SingingMoss => new(
        Ids.SingingMoss, "Singing moss",
        Type: FloraType.Arcane,
        Biomes: [Biome.Ids.IceAndSnow, Biome.Ids.Tundra],
        Sea: false,
        Frequency: 0.25,
        MinSupernatural: 60,
        StandsInFor: null,
        Description: "A grey moss on wind-scoured rock that hums when the wind crosses the crystal under it.",
        Lore: "Miners follow the note to the vein, and stop their ears on the way down.");
    public static Flora MirageLily => new(
        Ids.MirageLily, "Mirage lily",
        Type: FloraType.Arcane,
        Biomes: [Biome.Ids.ColdDesert, Biome.Ids.HotDesert],
        Sea: false,
        Frequency: 0.25,
        MinSupernatural: 60,
        StandsInFor: null,
        Description: "A white flower that opens for one night after rain where star metal has fallen. Its scent shows the walker water that is not there.",
        Lore: "Duskreaders, who see heat and not pictures, gather it safely and sell it to people who should not buy it.");
    public static Flora Stormthorn => new(
        Ids.Stormthorn, "Stormthorn",
        Type: FloraType.Arcane,
        Biomes: [Biome.Ids.ColdSteppe, Biome.Ids.TemperateGrassland, Biome.Ids.ThornScrub, Biome.Ids.Savanna],
        Sea: false,
        Frequency: 0.25,
        MinSupernatural: 60,
        StandsInFor: null,
        Description: "A thorn tree that lightning seeks. Each strike leaves a bead of glass at its foot, and the tree lives.",
        Lore: "Herders camp well away from it, and glassmakers camp under it between storms.");
    public static Flora LanternMangrove => new(
        Ids.LanternMangrove, "Lantern mangrove",
        Type: FloraType.Arcane,
        Biomes: [Biome.Ids.Mangrove],
        Sea: false,
        Frequency: 0.25,
        MinSupernatural: 60,
        StandsInFor: null,
        Description: "A mangrove whose breathing roots glow blue-green at the ebb.",
        Lore: "The Shoalfolk harbour lights. A pilot steers by which trees are lit.");
    public static Flora SnareVine => new(
        Ids.SnareVine, "Snare vine",
        Type: FloraType.Arcane,
        Biomes: [Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 0.25,
        MinSupernatural: 60,
        StandsInFor: null,
        Description: "A liana that tightens on what struggles in it and slackens on what holds still.",
        Lore: "Boughwalkers train it across the paths they do not want used. Children learn to hold still before they learn to climb.");
    public static Flora GiantMushrooms => new(
        Ids.GiantMushrooms, "Giant mushrooms",
        Type: FloraType.Arcane,
        Biomes: [Biome.Ids.BorealForest, Biome.Ids.WoodlandAndShrubland, Biome.Ids.TemperateMixedForest, Biome.Ids.TemperateBroadleafForest, Biome.Ids.TemperateRainForest, Biome.Ids.TropicalDryForest, Biome.Ids.TropicalRainForest],
        Sea: false,
        Frequency: 0.25,
        MinSupernatural: 60,
        StandsInFor: FloraType.Tree,
        Description: "Mushrooms of tree height that stand where the trees should: pale stalks as thick as an oak, caps as wide as a barn roof, brown, red or violet above and gilled beneath. Under them it is dim, damp and still, the ground is soft with spores, and the gills glow faintly at night. The flesh cuts like cork and dries as hard as wood.",
        Lore: "A wood of them springs up in one season where the trees fell sick, and no one sees it grow. Gnomes and Dwarves cut the caps for food and the stalks for beams, and count their rings as they would a tree's. Elves will not walk under them: they say the forest is being remembered wrongly.");
}
