using System.Text.Json.Serialization;
using static JJK.GW.Model.BiomeCodes;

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

public enum FaunaType
{
    Critter,
    Animal,
    Beast,
    Monster,
}

public sealed record FloraKind(
    string Id,
    string Name,
    FloraType Type,
    IReadOnlyList<Biome> Biomes)
{
    public static IReadOnlyList<FloraKind> All { get; } =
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

    public static FloraKind Spruce => Make("spruce", "Spruce", FloraType.Tree, [Bor, TMx]);
    public static FloraKind ScotsPine => Make("scotsPine", "Scots pine", FloraType.Tree, [Bor, WSh, TMx]);
    public static FloraKind Larch => Make("larch", "Larch", FloraType.Tree, [Bor]);
    public static FloraKind Birch => Make("birch", "Birch", FloraType.Tree, [Tun, Bor, TMx, Vol]);
    public static FloraKind PoplarAndAspen => Make("poplarAndAspen", "Poplar and aspen", FloraType.Tree, [CSt, Bor, CDs, TGr, TMx, HDs]);
    public static FloraKind Rowan => Make("rowan", "Rowan", FloraType.Tree, [Bor, TMx, TRn]);
    public static FloraKind Alder => Make("alder", "Alder", FloraType.Tree, [Bor, TMx, TBl, TRn]);
    public static FloraKind Juniper => Make("juniper", "Juniper", FloraType.Tree, [CSt, Bor, CDs, TGr, WSh, Vol]);
    public static FloraKind Willow => Make("willow", "Willow", FloraType.Tree, [CSt, TGr, TMx, TBl]);
    public static FloraKind Oak => Make("oak", "Oak", FloraType.Tree, [WSh, TMx, TBl]);
    public static FloraKind Beech => Make("beech", "Beech", FloraType.Tree, [TMx, TBl]);
    public static FloraKind Ash => Make("ash", "Ash", FloraType.Tree, [TMx, TBl]);
    public static FloraKind Elm => Make("elm", "Elm", FloraType.Tree, [TMx, TBl]);
    public static FloraKind Lime => Make("lime", "Lime", FloraType.Tree, [TMx, TBl]);
    public static FloraKind Fir => Make("fir", "Fir", FloraType.Tree, [TMx]);
    public static FloraKind SugarMaple => Make("sugarMaple", "Sugar maple", FloraType.Tree, [TMx, TBl]);
    public static FloraKind Yew => Make("yew", "Yew", FloraType.Tree, [WSh, TMx, TBl, TRn]);
    public static FloraKind Mulberry => Make("mulberry", "Mulberry", FloraType.Tree, [WSh, TBl, TDf]);
    public static FloraKind Cedar => Make("cedar", "Cedar", FloraType.Tree, [WSh, TBl]);
    public static FloraKind GiantConifers => Make("giantConifers", "Giant conifers", FloraType.Tree, [TRn]);
    public static FloraKind HemlockTree => Make("hemlockTree", "Hemlock tree", FloraType.Tree, [TMx, TRn]);
    public static FloraKind LacquerTree => Make("lacquerTree", "Lacquer tree", FloraType.Tree, [TBl]);
    public static FloraKind CorkOak => Make("corkOak", "Cork oak", FloraType.Tree, [WSh]);
    public static FloraKind KermesOak => Make("kermesOak", "Kermes oak", FloraType.Tree, [WSh]);
    public static FloraKind Cypress => Make("cypress", "Cypress", FloraType.Tree, [WSh]);
    public static FloraKind StonePine => Make("stonePine", "Stone pine", FloraType.Tree, [WSh]);
    public static FloraKind Saxaul => Make("saxaul", "Saxaul", FloraType.Tree, [CSt, CDs]);
    public static FloraKind Acacia => Make("acacia", "Acacia", FloraType.Tree, [HDs, Thn, Sav]);
    public static FloraKind FrankincenseTree => Make("frankincenseTree", "Frankincense tree", FloraType.Tree, [HDs, Thn]);
    public static FloraKind MyrrhTree => Make("myrrhTree", "Myrrh tree", FloraType.Tree, [HDs, Thn]);
    public static FloraKind DragonsBloodTree => Make("dragonsBloodTree", "Dragon's blood tree", FloraType.Tree, [HDs, Thn]);
    public static FloraKind Baobab => Make("baobab", "Baobab", FloraType.Tree, [Thn, Sav]);
    public static FloraKind Mesquite => Make("mesquite", "Mesquite", FloraType.Tree, [HDs, Thn]);
    public static FloraKind Teak => Make("teak", "Teak", FloraType.Tree, [TDf]);
    public static FloraKind Sal => Make("sal", "Sal", FloraType.Tree, [TDf]);
    public static FloraKind Sandalwood => Make("sandalwood", "Sandalwood", FloraType.Tree, [TDf]);
    public static FloraKind BanyanAndSacredFig => Make("banyanAndSacredFig", "Banyan and sacred fig", FloraType.Tree, [TDf, TRf]);
    public static FloraKind Neem => Make("neem", "Neem", FloraType.Tree, [TDf, TRf]);
    public static FloraKind Kapok => Make("kapok", "Kapok", FloraType.Tree, [TDf, TRf]);
    public static FloraKind Mahogany => Make("mahogany", "Mahogany", FloraType.Tree, [TDf, TRf]);
    public static FloraKind EbonyAndRosewood => Make("ebonyAndRosewood", "Ebony and rosewood", FloraType.Tree, [TDf, TRf]);
    public static FloraKind RubberTree => Make("rubberTree", "Rubber tree", FloraType.Tree, [TRf]);
    public static FloraKind Cinnamon => Make("cinnamon", "Cinnamon", FloraType.Tree, [TDf, TRf]);
    public static FloraKind CloveAndNutmeg => Make("cloveAndNutmeg", "Clove and nutmeg", FloraType.Tree, [TRf]);
    public static FloraKind Agarwood => Make("agarwood", "Agarwood", FloraType.Tree, [TRf]);
    public static FloraKind FeverBarkTree => Make("feverBarkTree", "Fever-bark tree", FloraType.Tree, [TDf, TRf]);
    public static FloraKind Logwood => Make("logwood", "Logwood", FloraType.Tree, [TDf, TRf, Mgv]);
    public static FloraKind FlameOfTheForest => Make("flameOfTheForest", "Flame of the forest", FloraType.Tree, [Sav, TDf]);
    public static FloraKind Quebracho => Make("quebracho", "Quebracho", FloraType.Tree, [Thn, TDf]);
    public static FloraKind Mangrove => Make("mangrove", "Mangrove", FloraType.Tree, [Mgv]);
    public static FloraKind NipaPalm => Make("nipaPalm", "Nipa palm", FloraType.Tree, [Mgv]);
    public static FloraKind DwarfWillow => Make("dwarfWillow", "Dwarf willow", FloraType.Shrub, [Tun]);
    public static FloraKind LabradorTea => Make("labradorTea", "Labrador tea", FloraType.Shrub, [Tun, Bor]);
    public static FloraKind BogMyrtle => Make("bogMyrtle", "Bog myrtle", FloraType.Shrub, [Bor, TMx, TRn]);
    public static FloraKind Hawthorn => Make("hawthorn", "Hawthorn", FloraType.Shrub, [TGr, WSh, TMx, TBl]);
    public static FloraKind Elder => Make("elder", "Elder", FloraType.Shrub, [TGr, TMx, TBl]);
    public static FloraKind Heather => Make("heather", "Heather", FloraType.Shrub, [Tun, Bor, TMx, TRn, Vol]);
    public static FloraKind Sagebrush => Make("sagebrush", "Sagebrush", FloraType.Shrub, [CSt, CDs]);
    public static FloraKind Ephedra => Make("ephedra", "Ephedra", FloraType.Shrub, [CSt, CDs]);
    public static FloraKind Saltbush => Make("saltbush", "Saltbush", FloraType.Shrub, [CDs, HDs]);
    public static FloraKind CamelThorn => Make("camelThorn", "Camel thorn", FloraType.Shrub, [CSt, CDs, HDs]);
    public static FloraKind CreosoteBush => Make("creosoteBush", "Creosote bush", FloraType.Shrub, [HDs]);
    public static FloraKind Saguaro => Make("saguaro", "Saguaro", FloraType.Shrub, [HDs]);
    public static FloraKind SisalAndAgave => Make("sisalAndAgave", "Sisal and agave", FloraType.Shrub, [HDs, Thn]);
    public static FloraKind Mastic => Make("mastic", "Mastic", FloraType.Shrub, [WSh]);
    public static FloraKind Oleander => Make("oleander", "Oleander", FloraType.Shrub, [WSh, HDs]);
    public static FloraKind Henna => Make("henna", "Henna", FloraType.Shrub, [HDs, Thn, TDf]);
    public static FloraKind Tea => Make("tea", "Tea", FloraType.Shrub, [TBl, TRn]);
    public static FloraKind Coffee => Make("coffee", "Coffee", FloraType.Shrub, [TDf, TRf]);
    public static FloraKind Indigo => Make("indigo", "Indigo", FloraType.Shrub, [Thn, Sav, TDf]);
    public static FloraKind Cotton => Make("cotton", "Cotton", FloraType.Shrub, [HDs, Thn, Sav, TDf]);
    public static FloraKind Mistletoe => Make("mistletoe", "Mistletoe", FloraType.Shrub, [WSh, TMx, TBl]);
    public static FloraKind ArcticPoppy => Make("arcticPoppy", "Arctic poppy", FloraType.Flower, [Ice, Tun]);
    public static FloraKind Fireweed => Make("fireweed", "Fireweed", FloraType.Flower, [Tun, Bor, TMx, Vol]);
    public static FloraKind Tulip => Make("tulip", "Tulip", FloraType.Flower, [CSt, CDs, TGr]);
    public static FloraKind Sunflower => Make("sunflower", "Sunflower", FloraType.Flower, [TGr]);
    public static FloraKind Coneflower => Make("coneflower", "Coneflower", FloraType.Flower, [TGr]);
    public static FloraKind Peony => Make("peony", "Peony", FloraType.Flower, [WSh, TMx, TBl]);
    public static FloraKind Asphodel => Make("asphodel", "Asphodel", FloraType.Flower, [WSh]);
    public static FloraKind SaffronCrocus => Make("saffronCrocus", "Saffron crocus", FloraType.Flower, [CSt, WSh]);
    public static FloraKind DogRose => Make("dogRose", "Dog rose", FloraType.Flower, [TGr, WSh, TBl]);
    public static FloraKind Lavender => Make("lavender", "Lavender", FloraType.Flower, [WSh]);
    public static FloraKind RoseOfJericho => Make("roseOfJericho", "Rose of Jericho", FloraType.Flower, [HDs]);
    public static FloraKind Rafflesia => Make("rafflesia", "Rafflesia", FloraType.Flower, [TRf]);
    public static FloraKind Roseroot => Make("roseroot", "Roseroot", FloraType.Herb, [Tun, Bor, Vol]);
    public static FloraKind Yarrow => Make("yarrow", "Yarrow", FloraType.Herb, [Bor, TGr, TMx]);
    public static FloraKind Wormwood => Make("wormwood", "Wormwood", FloraType.Herb, [CSt, TGr]);
    public static FloraKind Liquorice => Make("liquorice", "Liquorice", FloraType.Herb, [CSt, WSh]);
    public static FloraKind Chamomile => Make("chamomile", "Chamomile", FloraType.Herb, [CSt, TGr, TBl]);
    public static FloraKind Sage => Make("sage", "Sage", FloraType.Herb, [WSh]);
    public static FloraKind ThymeAndRosemary => Make("thymeAndRosemary", "Thyme and rosemary", FloraType.Herb, [WSh]);
    public static FloraKind OpiumPoppy => Make("opiumPoppy", "Opium poppy", FloraType.Herb, [TGr, WSh]);
    public static FloraKind Valerian => Make("valerian", "Valerian", FloraType.Herb, [TMx, TBl, TRn]);
    public static FloraKind StJohnsWort => Make("stJohnsWort", "St John's wort", FloraType.Herb, [TGr, TMx, TBl]);
    public static FloraKind Foxglove => Make("foxglove", "Foxglove", FloraType.Herb, [TBl, TRn]);
    public static FloraKind Comfrey => Make("comfrey", "Comfrey", FloraType.Herb, [TBl]);
    public static FloraKind Angelica => Make("angelica", "Angelica", FloraType.Herb, [Bor, TMx, TRn]);
    public static FloraKind GentianAndArnica => Make("gentianAndArnica", "Gentian and arnica", FloraType.Herb, [Bor, TGr, TMx]);
    public static FloraKind Nettle => Make("nettle", "Nettle", FloraType.Herb, [TGr, TMx, TBl]);
    public static FloraKind Woad => Make("woad", "Woad", FloraType.Herb, [TGr, TBl]);
    public static FloraKind Madder => Make("madder", "Madder", FloraType.Herb, [TGr, WSh]);
    public static FloraKind Flax => Make("flax", "Flax", FloraType.Herb, [TGr, TMx, TBl]);
    public static FloraKind Hemp => Make("hemp", "Hemp", FloraType.Herb, [CSt, TGr, TBl]);
    public static FloraKind Ginseng => Make("ginseng", "Ginseng", FloraType.Herb, [TMx]);
    public static FloraKind Monkshood => Make("monkshood", "Monkshood", FloraType.Herb, [Bor, TMx]);
    public static FloraKind DeadlyNightshade => Make("deadlyNightshade", "Deadly nightshade", FloraType.Herb, [WSh, TBl]);
    public static FloraKind Hemlock => Make("hemlock", "Hemlock", FloraType.Herb, [TGr, WSh, TBl]);
    public static FloraKind Rhubarb => Make("rhubarb", "Rhubarb", FloraType.Herb, [CSt, CDs]);
    public static FloraKind Glasswort => Make("glasswort", "Glasswort", FloraType.Herb, [CDs, Mgv], sea: true);
    public static FloraKind CloverAndLucerne => Make("cloverAndLucerne", "Clover and lucerne", FloraType.Herb, [TGr, TBl]);
    public static FloraKind Silphium => Make("silphium", "Silphium", FloraType.Herb, [WSh, HDs]);
    public static FloraKind Dittany => Make("dittany", "Dittany", FloraType.Herb, [WSh]);
    public static FloraKind Aloe => Make("aloe", "Aloe", FloraType.Herb, [HDs, Thn]);
    public static FloraKind Senna => Make("senna", "Senna", FloraType.Herb, [HDs, Thn, Sav]);
    public static FloraKind DevilsClaw => Make("devilsClaw", "Devil's claw", FloraType.Herb, [Thn, Sav]);
    public static FloraKind HolyBasil => Make("holyBasil", "Holy basil", FloraType.Herb, [TDf]);
    public static FloraKind Ipecac => Make("ipecac", "Ipecac", FloraType.Herb, [TRf]);
    public static FloraKind GingerAndTurmeric => Make("gingerAndTurmeric", "Ginger and turmeric", FloraType.Herb, [TDf, TRf]);
    public static FloraKind ThornApple => Make("thornApple", "Thorn apple", FloraType.Herb, [HDs, Thn, TDf]);
    public static FloraKind CloudberryAndCrowberry => Make("cloudberryAndCrowberry", "Cloudberry and crowberry", FloraType.Fruit, [Tun, Bor]);
    public static FloraKind Bilberry => Make("bilberry", "Bilberry", FloraType.Fruit, [Tun, Bor, TMx]);
    public static FloraKind RaspberryAndBramble => Make("raspberryAndBramble", "Raspberry and bramble", FloraType.Fruit, [TMx, TBl, TRn]);
    public static FloraKind Salmonberry => Make("salmonberry", "Salmonberry", FloraType.Fruit, [TRn]);
    public static FloraKind SeaBuckthorn => Make("seaBuckthorn", "Sea buckthorn", FloraType.Fruit, [CSt, CDs], sea: true);
    public static FloraKind Hazel => Make("hazel", "Hazel", FloraType.Fruit, [TMx, TBl]);
    public static FloraKind Apple => Make("apple", "Apple", FloraType.Fruit, [TMx, TBl]);
    public static FloraKind SweetChestnut => Make("sweetChestnut", "Sweet chestnut", FloraType.Fruit, [WSh, TBl]);
    public static FloraKind Walnut => Make("walnut", "Walnut", FloraType.Fruit, [CSt, WSh, TBl]);
    public static FloraKind Olive => Make("olive", "Olive", FloraType.Fruit, [WSh]);
    public static FloraKind Fig => Make("fig", "Fig", FloraType.Fruit, [WSh, HDs]);
    public static FloraKind Pomegranate => Make("pomegranate", "Pomegranate", FloraType.Fruit, [WSh, HDs, Thn]);
    public static FloraKind Almond => Make("almond", "Almond", FloraType.Fruit, [CSt, WSh]);
    public static FloraKind Carob => Make("carob", "Carob", FloraType.Fruit, [WSh]);
    public static FloraKind Citron => Make("citron", "Citron", FloraType.Fruit, [WSh, TBl, TDf]);
    public static FloraKind DatePalm => Make("datePalm", "Date palm", FloraType.Fruit, [HDs]);
    public static FloraKind PricklyPear => Make("pricklyPear", "Prickly pear", FloraType.Fruit, [WSh, HDs, Thn]);
    public static FloraKind Jujube => Make("jujube", "Jujube", FloraType.Fruit, [CSt, HDs, Thn]);
    public static FloraKind Watermelon => Make("watermelon", "Watermelon", FloraType.Fruit, [HDs, Thn, Sav]);
    public static FloraKind Shea => Make("shea", "Shea", FloraType.Fruit, [Sav]);
    public static FloraKind Tamarind => Make("tamarind", "Tamarind", FloraType.Fruit, [Sav, TDf]);
    public static FloraKind Mango => Make("mango", "Mango", FloraType.Fruit, [TDf, TRf]);
    public static FloraKind BananaAndPlantain => Make("bananaAndPlantain", "Banana and plantain", FloraType.Fruit, [TDf, TRf]);
    public static FloraKind Coconut => Make("coconut", "Coconut", FloraType.Fruit, [TDf, TRf, Mgv]);
    public static FloraKind Cacao => Make("cacao", "Cacao", FloraType.Fruit, [TRf]);
    public static FloraKind KolaNut => Make("kolaNut", "Kola nut", FloraType.Fruit, [TRf]);
    public static FloraKind OilPalm => Make("oilPalm", "Oil palm", FloraType.Fruit, [TRf]);
    public static FloraKind BrazilNut => Make("brazilNut", "Brazil nut", FloraType.Fruit, [TRf]);
    public static FloraKind ArecaPalm => Make("arecaPalm", "Areca palm", FloraType.Fruit, [TDf, TRf]);
    public static FloraKind SagoPalm => Make("sagoPalm", "Sago palm", FloraType.Fruit, [TRf, Mgv]);
    public static FloraKind PalmyraPalm => Make("palmyraPalm", "Palmyra palm", FloraType.Fruit, [Sav, TDf]);
    public static FloraKind Cottongrass => Make("cottongrass", "Cottongrass", FloraType.Grass, [Tun, Bor]);
    public static FloraKind FeatherGrass => Make("featherGrass", "Feather grass", FloraType.Grass, [CSt, TGr]);
    public static FloraKind Tallgrass => Make("tallgrass", "Tallgrass", FloraType.Grass, [TGr]);
    public static FloraKind WildBarley => Make("wildBarley", "Wild barley", FloraType.Grass, [CSt, TGr, WSh]);
    public static FloraKind Esparto => Make("esparto", "Esparto", FloraType.Grass, [WSh, HDs]);
    public static FloraKind ReedAndCattail => Make("reedAndCattail", "Reed and cattail", FloraType.Grass, [Bor, TGr, WSh, TMx, TBl, TRn, Mgv]);
    public static FloraKind Papyrus => Make("papyrus", "Papyrus", FloraType.Grass, [HDs, Sav, TRf]);
    public static FloraKind Bamboo => Make("bamboo", "Bamboo", FloraType.Grass, [TBl, TRn, TDf, TRf]);
    public static FloraKind ElephantGrass => Make("elephantGrass", "Elephant grass", FloraType.Grass, [Sav, TRf]);
    public static FloraKind Sorghum => Make("sorghum", "Sorghum", FloraType.Grass, [Thn, Sav]);
    public static FloraKind SugarCane => Make("sugarCane", "Sugar cane", FloraType.Grass, [TDf, TRf]);
    public static FloraKind WildRice => Make("wildRice", "Wild rice", FloraType.Grass, [TDf, TRf, Mgv]);
    public static FloraKind Hops => Make("hops", "Hops", FloraType.Vine, [TMx, TBl]);
    public static FloraKind GrapeVine => Make("grapeVine", "Grape vine", FloraType.Vine, [WSh, TBl]);
    public static FloraKind BlackPepper => Make("blackPepper", "Black pepper", FloraType.Vine, [TRf]);
    public static FloraKind Vanilla => Make("vanilla", "Vanilla", FloraType.Vine, [TRf]);
    public static FloraKind Rattan => Make("rattan", "Rattan", FloraType.Vine, [TDf, TRf]);
    public static FloraKind CurareVine => Make("curareVine", "Curare vine", FloraType.Vine, [TRf]);
    public static FloraKind Yam => Make("yam", "Yam", FloraType.Vine, [Sav, TDf, TRf]);
    public static FloraKind BottleGourd => Make("bottleGourd", "Bottle gourd", FloraType.Vine, [Thn, Sav, TDf]);
    public static FloraKind Colocynth => Make("colocynth", "Colocynth", FloraType.Vine, [HDs, Thn]);
    public static FloraKind FlyAgaric => Make("flyAgaric", "Fly agaric", FloraType.Fungus, [Bor, TMx, TBl, TRn]);
    public static FloraKind Cep => Make("cep", "Cep", FloraType.Fungus, [Bor, TMx, TBl, TRn]);
    public static FloraKind Truffle => Make("truffle", "Truffle", FloraType.Fungus, [WSh, TBl]);
    public static FloraKind DeathCap => Make("deathCap", "Death cap", FloraType.Fungus, [WSh, TMx, TBl]);
    public static FloraKind FairyRing => Make("fairyRing", "Fairy ring", FloraType.Fungus, [TGr, TBl]);
    public static FloraKind Ergot => Make("ergot", "Ergot", FloraType.Fungus, [Bor, TGr, TMx, Sav]);
    public static FloraKind Foxfire => Make("foxfire", "Foxfire", FloraType.Fungus, [TMx, TBl, TRn, TRf]);
    public static FloraKind SnowAlgae => Make("snowAlgae", "Snow algae", FloraType.Moss, [Ice, Tun]);
    public static FloraKind IceEdgeLichensAndMosses => Make("iceEdgeLichensAndMosses", "Ice-edge lichens and mosses", FloraType.Moss, [Ice, Tun]);
    public static FloraKind ReindeerLichen => Make("reindeerLichen", "Reindeer lichen", FloraType.Moss, [Tun, Bor]);
    public static FloraKind IcelandMoss => Make("icelandMoss", "Iceland moss", FloraType.Moss, [Tun, Bor]);
    public static FloraKind BeardLichen => Make("beardLichen", "Beard lichen", FloraType.Moss, [Bor, TMx, TRn, TRf]);
    public static FloraKind DyeLichen => Make("dyeLichen", "Dye lichen", FloraType.Moss, [Tun, WSh, TRn, Vol]);
    public static FloraKind PeatMoss => Make("peatMoss", "Peat moss", FloraType.Moss, [Tun, Bor, TMx, TRn]);
    public static FloraKind Bracken => Make("bracken", "Bracken", FloraType.Moss, [TGr, TMx, TBl, TRn, Vol]);
    public static FloraKind Kelp => Make("kelp", "Kelp", FloraType.Aquatic, [], sea: true);
    public static FloraKind Eelgrass => Make("eelgrass", "Eelgrass", FloraType.Aquatic, [Mgv], sea: true);
    public static FloraKind Lotus => Make("lotus", "Lotus", FloraType.Aquatic, [TBl, TDf, TRf]);
    public static FloraKind WaterChestnut => Make("waterChestnut", "Water chestnut", FloraType.Aquatic, [TMx, TBl, TDf]);
    public static FloraKind WaterHyssop => Make("waterHyssop", "Water hyssop", FloraType.Aquatic, [TDf, Mgv]);
    public static FloraKind Taro => Make("taro", "Taro", FloraType.Aquatic, [TDf, TRf]);
    public static FloraKind FrostLotus => Make("frostLotus", "Frost-lotus", FloraType.Arcane, [Tun], 60);
    public static FloraKind Glowcap => Make("glowcap", "Glowcap", FloraType.Arcane, [Bor, TMx, TBl, TRn, TDf, TRf], 60);
    public static FloraKind Elderwood => Make("elderwood", "Elderwood", FloraType.Arcane, [Bor, TMx, TBl, TRn, TRf], 60);
    public static FloraKind ElvenSapflower => Make("elvenSapflower", "Elven sapflower", FloraType.Arcane, [WSh, TMx, TBl], 60);
    public static FloraKind Dreamleaf => Make("dreamleaf", "Dreamleaf", FloraType.Arcane, [TMx, TBl, TRn], 60);
    public static FloraKind Mandrake => Make("mandrake", "Mandrake", FloraType.Arcane, [WSh, TBl], 60);
    public static FloraKind Moly => Make("moly", "Moly", FloraType.Arcane, [WSh], 90);
    public static FloraKind FernSeed => Make("fernSeed", "Fern seed", FloraType.Arcane, [Bor, TMx, TBl, TRn], 75);
    public static FloraKind PerindensTree => Make("perindensTree", "Perindens tree", FloraType.Arcane, [Sav, TDf, TRf], 75);
    public static FloraKind VegetableLamb => Make("vegetableLamb", "Vegetable lamb", FloraType.Arcane, [CSt, CDs, TGr], 75);
    public static FloraKind SingingMoss => Make("singingMoss", "Singing moss", FloraType.Arcane, [Ice, Tun], 60);
    public static FloraKind MirageLily => Make("mirageLily", "Mirage lily", FloraType.Arcane, [CDs, HDs], 60);
    public static FloraKind Stormthorn => Make("stormthorn", "Stormthorn", FloraType.Arcane, [CSt, TGr, Thn, Sav], 60);
    public static FloraKind LanternMangrove => Make("lanternMangrove", "Lantern mangrove", FloraType.Arcane, [Mgv], 60);
    public static FloraKind SnareVine => Make("snareVine", "Snare vine", FloraType.Arcane, [TDf, TRf], 60);
    public static FloraKind GiantMushrooms => Make("giantMushrooms", "Giant mushrooms", FloraType.Arcane, [Bor, WSh, TMx, TBl, TRn, TDf, TRf], 60, FloraType.Tree);

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Sea { get; init; }

    public double Frequency { get; init; } = 1;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public double MinSupernatural { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FloraType? StandsInFor { get; init; }

    public string Description { get; init; } = DefaultTexts.Missing;

    public string Lore { get; init; } = DefaultTexts.Missing;

    private static FloraKind Make(string id, string name, FloraType type, Biome[] habitat, double minSupernatural = 0, FloraType? standsInFor = null, bool sea = false) =>
        new(id, name, type, habitat)
        {
            Sea = sea,
            Frequency = type == FloraType.Arcane ? 0.25 : 1,
            MinSupernatural = minSupernatural,
            StandsInFor = standsInFor,
            Description = DefaultTexts.Of(DefaultTexts.Flora, id).Description,
            Lore = DefaultTexts.Of(DefaultTexts.Flora, id).Lore,
        };
}

public sealed record FaunaKind(
    string Id,
    string Name,
    FaunaType Type,
    IReadOnlyList<Biome> Biomes)
{
    public static IReadOnlyList<FaunaKind> All { get; } =
    [
        Lemming,
        ArcticHare,
        Ptarmigan,
        SnowBunting,
        BitingSwarm,
        RedSquirrel,
        Stoat,
        Pika,
        BobakMarmot,
        Jerboa,
        HareAndRabbit,
        GroundSquirrel,
        Locust,
        Honeybee,
        Hedgehog,
        EdibleDormouse,
        Woodpecker,
        Rat,
        BananaSlug,
        RoughSkinnedNewt,
        Leech,
        Silkworm,
        KermesScale,
        CochinealInsect,
        LacInsect,
        Cicada,
        Tortoise,
        Scorpion,
        Scarab,
        Termite,
        TsetseFly,
        Honeyguide,
        Quelea,
        Mongoose,
        PoisonFrog,
        LeafcutterAnt,
        Firefly,
        FiddlerCrab,
        Mudskipper,
        MudCrab,
        Junglefowl,
        FlyingFox,
        Murex,
        PearlOyster,
        RingedSeal,
        Penguin,
        ArcticFox,
        SnowyOwl,
        SledDog,
        Reindeer,
        Eider,
        Wolverine,
        Moose,
        Beaver,
        SableAndMarten,
        Lynx,
        Capercaillie,
        MuskDeer,
        Saiga,
        Horse,
        Sheep,
        WildSheepAndIbex,
        Yak,
        BactrianCamel,
        Onager,
        GoldenEagle,
        Falcon,
        Cattle,
        RedFox,
        RedDeer,
        WildBoarAndPig,
        Goat,
        DonkeyAndMule,
        Raven,
        Crane,
        Otter,
        Waterfowl,
        Dromedary,
        GazelleAndOryx,
        Fennec,
        Ostrich,
        HornedViper,
        Cobra,
        WildebeestAndZebra,
        Giraffe,
        Vulture,
        WaterBuffalo,
        Peafowl,
        Monkeys,
        TropicalDeer,
        ParrotAndMacaw,
        Sloth,
        Tapir,
        Dugong,
        MonitorLizard,
        Llama,
        Salmon,
        CodAndHerring,
        SturgeonAndEel,
        Tuna,
        PolarBear,
        Walrus,
        Narwhal,
        Whale,
        MuskOx,
        WoollyMammoth,
        GreyWolf,
        BrownBear,
        Tiger,
        SnowLeopard,
        Bison,
        Aurochs,
        Cougar,
        Lion,
        Leopard,
        Cheetah,
        Hyena,
        AfricanElephant,
        AsianElephant,
        Rhinoceros,
        Hippopotamus,
        WildBuffalo,
        Crocodile,
        Python,
        Jaguar,
        BullShark,
        KomodoDragon,
        Amarok,
        SnowWasset,
        RimeDrake,
        Griffin,
        GoldDiggingAnt,
        SteppePegasus,
        Bonnacon,
        RyeWolf,
        Unicorn,
        HercynianStag,
        Werewolf,
        WillOTheWisp,
        WaterHorse,
        Hercinia,
        Squonk,
        Wapaloosie,
        Salamander,
        Caladrius,
        Basilisk,
        Amphisbaena,
        Phoenix,
        WingedSerpent,
        CactusCat,
        Roperite,
        HillDrake,
        Catoblepas,
        Manticore,
        Leucrocuta,
        Yale,
        Dragon,
        Roc,
        CinnamonBird,
        Scitalis,
        JavelinSnake,
        Hydrus,
        StormCrane,
        CanopySpinner,
        MoonOyster,
        Serra,
        StayShip,
    ];

    public static FaunaKind Lemming => Make("lemming", "Lemming", FaunaType.Critter, [Tun]);
    public static FaunaKind ArcticHare => Make("arcticHare", "Arctic hare", FaunaType.Critter, [Ice, Tun]);
    public static FaunaKind Ptarmigan => Make("ptarmigan", "Ptarmigan", FaunaType.Critter, [Ice, Tun, Bor]);
    public static FaunaKind SnowBunting => Make("snowBunting", "Snow bunting", FaunaType.Critter, [Ice, Tun]);
    public static FaunaKind BitingSwarm => Make("bitingSwarm", "Biting swarm", FaunaType.Critter, [Tun, Bor, TRn, TDf, TRf, Mgv]);
    public static FaunaKind RedSquirrel => Make("redSquirrel", "Red squirrel", FaunaType.Critter, [Bor, TMx, TBl]);
    public static FaunaKind Stoat => Make("stoat", "Stoat (ermine)", FaunaType.Critter, [Tun, Bor, TGr, TMx]);
    public static FaunaKind Pika => Make("pika", "Pika", FaunaType.Critter, [CSt, CDs, TGr, Vol]);
    public static FaunaKind BobakMarmot => Make("bobakMarmot", "Bobak marmot", FaunaType.Critter, [CSt, TGr]);
    public static FaunaKind Jerboa => Make("jerboa", "Jerboa", FaunaType.Critter, [CDs, HDs]);
    public static FaunaKind HareAndRabbit => Make("hareAndRabbit", "Hare and rabbit", FaunaType.Critter, [CDs, TGr, WSh, TMx, TBl]);
    public static FaunaKind GroundSquirrel => Make("groundSquirrel", "Ground squirrel (souslik)", FaunaType.Critter, [CSt, TGr]);
    public static FaunaKind Locust => Make("locust", "Locust", FaunaType.Critter, [TGr, HDs, Thn, Sav]);
    public static FaunaKind Honeybee => Make("honeybee", "Honeybee", FaunaType.Critter, [TGr, WSh, TMx, TBl, Thn, Sav, TDf]);
    public static FaunaKind Hedgehog => Make("hedgehog", "Hedgehog", FaunaType.Critter, [TGr, WSh, TMx, TBl]);
    public static FaunaKind EdibleDormouse => Make("edibleDormouse", "Edible dormouse", FaunaType.Critter, [WSh, TMx, TBl]);
    public static FaunaKind Woodpecker => Make("woodpecker", "Woodpecker", FaunaType.Critter, [Bor, TMx, TBl]);
    public static FaunaKind Rat => Make("rat", "Rat", FaunaType.Critter, [TGr, WSh, TMx, TBl, TRn, HDs, Thn, Sav, TDf, TRf, Mgv]);
    public static FaunaKind BananaSlug => Make("bananaSlug", "Banana slug", FaunaType.Critter, [TRn]);
    public static FaunaKind RoughSkinnedNewt => Make("roughSkinnedNewt", "Rough-skinned newt", FaunaType.Critter, [TMx, TRn]);
    public static FaunaKind Leech => Make("leech", "Leech", FaunaType.Critter, [TGr, TMx, TBl, TRn]);
    public static FaunaKind Silkworm => Make("silkworm", "Silkworm", FaunaType.Critter, [WSh, TBl, TDf]);
    public static FaunaKind KermesScale => Make("kermesScale", "Kermes scale", FaunaType.Critter, [WSh]);
    public static FaunaKind CochinealInsect => Make("cochinealInsect", "Cochineal insect", FaunaType.Critter, [HDs, Thn]);
    public static FaunaKind LacInsect => Make("lacInsect", "Lac insect", FaunaType.Critter, [TDf, TRf]);
    public static FaunaKind Cicada => Make("cicada", "Cicada", FaunaType.Critter, [WSh, Thn, Sav, TDf, TRf]);
    public static FaunaKind Tortoise => Make("tortoise", "Tortoise", FaunaType.Critter, [WSh, TBl]);
    public static FaunaKind Scorpion => Make("scorpion", "Scorpion", FaunaType.Critter, [CDs, HDs, Thn]);
    public static FaunaKind Scarab => Make("scarab", "Scarab", FaunaType.Critter, [WSh, HDs, Thn, Sav]);
    public static FaunaKind Termite => Make("termite", "Termite", FaunaType.Critter, [Thn, Sav, TDf, TRf]);
    public static FaunaKind TsetseFly => Make("tsetseFly", "Tsetse fly", FaunaType.Critter, [Sav, TDf, TRf]);
    public static FaunaKind Honeyguide => Make("honeyguide", "Honeyguide", FaunaType.Critter, [Thn, Sav, TDf]);
    public static FaunaKind Quelea => Make("quelea", "Quelea (weaver bird)", FaunaType.Critter, [Thn, Sav]);
    public static FaunaKind Mongoose => Make("mongoose", "Mongoose", FaunaType.Critter, [HDs, Thn, Sav, TDf]);
    public static FaunaKind PoisonFrog => Make("poisonFrog", "Poison frog", FaunaType.Critter, [TRf]);
    public static FaunaKind LeafcutterAnt => Make("leafcutterAnt", "Leafcutter ant", FaunaType.Critter, [TDf, TRf]);
    public static FaunaKind Firefly => Make("firefly", "Firefly", FaunaType.Critter, [TMx, TBl, Sav, TDf, TRf, Mgv]);
    public static FaunaKind FiddlerCrab => Make("fiddlerCrab", "Fiddler crab", FaunaType.Critter, [Mgv]);
    public static FaunaKind Mudskipper => Make("mudskipper", "Mudskipper", FaunaType.Critter, [Mgv]);
    public static FaunaKind MudCrab => Make("mudCrab", "Mud crab", FaunaType.Critter, [Mgv]);
    public static FaunaKind Junglefowl => Make("junglefowl", "Junglefowl", FaunaType.Critter, [TDf, TRf]);
    public static FaunaKind FlyingFox => Make("flyingFox", "Flying fox", FaunaType.Critter, [TDf, TRf, Mgv]);
    public static FaunaKind Murex => Make("murex", "Murex", FaunaType.Critter, [WSh], sea: true);
    public static FaunaKind PearlOyster => Make("pearlOyster", "Pearl oyster", FaunaType.Critter, [Mgv], sea: true);
    public static FaunaKind RingedSeal => Make("ringedSeal", "Ringed seal", FaunaType.Animal, [Ice, Tun], sea: true);
    public static FaunaKind Penguin => Make("penguin", "Penguin", FaunaType.Animal, [Ice], sea: true);
    public static FaunaKind ArcticFox => Make("arcticFox", "Arctic fox", FaunaType.Animal, [Ice, Tun]);
    public static FaunaKind SnowyOwl => Make("snowyOwl", "Snowy owl", FaunaType.Animal, [Ice, Tun]);
    public static FaunaKind SledDog => Make("sledDog", "Sled dog", FaunaType.Animal, [Ice, Tun, Bor]);
    public static FaunaKind Reindeer => Make("reindeer", "Reindeer", FaunaType.Animal, [Ice, Tun, Bor]);
    public static FaunaKind Eider => Make("eider", "Eider", FaunaType.Animal, [Ice, Tun], sea: true);
    public static FaunaKind Wolverine => Make("wolverine", "Wolverine", FaunaType.Animal, [Tun, Bor]);
    public static FaunaKind Moose => Make("moose", "Moose", FaunaType.Animal, [Bor, TMx]);
    public static FaunaKind Beaver => Make("beaver", "Beaver", FaunaType.Animal, [Bor, TMx, TBl, TRn]);
    public static FaunaKind SableAndMarten => Make("sableAndMarten", "Sable and marten", FaunaType.Animal, [Bor, TMx, TRn]);
    public static FaunaKind Lynx => Make("lynx", "Lynx", FaunaType.Animal, [Bor, WSh, TMx]);
    public static FaunaKind Capercaillie => Make("capercaillie", "Capercaillie", FaunaType.Animal, [Bor, TMx]);
    public static FaunaKind MuskDeer => Make("muskDeer", "Musk deer", FaunaType.Animal, [Bor]);
    public static FaunaKind Saiga => Make("saiga", "Saiga", FaunaType.Animal, [CSt, CDs, TGr]);
    public static FaunaKind Horse => Make("horse", "Horse", FaunaType.Animal, [CSt, TGr, WSh, TBl]);
    public static FaunaKind Sheep => Make("sheep", "Sheep", FaunaType.Animal, [CSt, CDs, TGr, WSh, TMx, TRn]);
    public static FaunaKind WildSheepAndIbex => Make("wildSheepAndIbex", "Wild sheep and ibex", FaunaType.Animal, [CSt, Bor, CDs, WSh, TMx, Vol]);
    public static FaunaKind Yak => Make("yak", "Yak", FaunaType.Animal, [Tun, CSt, CDs]);
    public static FaunaKind BactrianCamel => Make("bactrianCamel", "Bactrian camel", FaunaType.Animal, [CSt, CDs]);
    public static FaunaKind Onager => Make("onager", "Onager", FaunaType.Animal, [CSt, CDs, HDs]);
    public static FaunaKind GoldenEagle => Make("goldenEagle", "Golden eagle", FaunaType.Animal, [Tun, CSt, Bor, CDs, WSh, Vol]);
    public static FaunaKind Falcon => Make("falcon", "Falcon", FaunaType.Animal, [CSt, CDs, TGr, HDs]);
    public static FaunaKind Cattle => Make("cattle", "Cattle", FaunaType.Animal, [TGr, TMx, TBl, TRn, Sav, TDf]);
    public static FaunaKind RedFox => Make("redFox", "Red fox", FaunaType.Animal, [CSt, Bor, TGr, WSh, TMx, TBl]);
    public static FaunaKind RedDeer => Make("redDeer", "Red deer", FaunaType.Animal, [Bor, WSh, TMx, TBl, TRn]);
    public static FaunaKind WildBoarAndPig => Make("wildBoarAndPig", "Wild boar and pig", FaunaType.Animal, [WSh, TMx, TBl, TDf, TRf, Mgv]);
    public static FaunaKind Goat => Make("goat", "Goat", FaunaType.Animal, [CSt, CDs, WSh, HDs, Thn, Sav, Vol]);
    public static FaunaKind DonkeyAndMule => Make("donkeyAndMule", "Donkey and mule", FaunaType.Animal, [CSt, WSh, HDs, Thn, Sav]);
    public static FaunaKind Raven => Make("raven", "Raven", FaunaType.Animal, [Tun, CSt, Bor, CDs, WSh, TMx, TRn, Vol]);
    public static FaunaKind Crane => Make("crane", "Crane", FaunaType.Animal, [CSt, Bor, TGr, TMx, TBl]);
    public static FaunaKind Otter => Make("otter", "Otter", FaunaType.Animal, [Bor, TMx, TBl, TRn, Mgv]);
    public static FaunaKind Waterfowl => Make("waterfowl", "Waterfowl", FaunaType.Animal, [Tun, Bor, TGr, TMx, TBl, TRn, Mgv]);
    public static FaunaKind Dromedary => Make("dromedary", "Dromedary", FaunaType.Animal, [HDs, Thn]);
    public static FaunaKind GazelleAndOryx => Make("gazelleAndOryx", "Gazelle and oryx", FaunaType.Animal, [HDs, Thn, Sav]);
    public static FaunaKind Fennec => Make("fennec", "Fennec", FaunaType.Animal, [HDs]);
    public static FaunaKind Ostrich => Make("ostrich", "Ostrich", FaunaType.Animal, [HDs, Thn, Sav]);
    public static FaunaKind HornedViper => Make("hornedViper", "Horned viper", FaunaType.Animal, [HDs, Thn]);
    public static FaunaKind Cobra => Make("cobra", "Cobra", FaunaType.Animal, [Thn, Sav, TDf, TRf]);
    public static FaunaKind WildebeestAndZebra => Make("wildebeestAndZebra", "Wildebeest and zebra", FaunaType.Animal, [Sav]);
    public static FaunaKind Giraffe => Make("giraffe", "Giraffe", FaunaType.Animal, [Thn, Sav]);
    public static FaunaKind Vulture => Make("vulture", "Vulture", FaunaType.Animal, [CSt, WSh, HDs, Thn, Sav, Vol]);
    public static FaunaKind WaterBuffalo => Make("waterBuffalo", "Water buffalo", FaunaType.Animal, [TDf, TRf, Mgv]);
    public static FaunaKind Peafowl => Make("peafowl", "Peafowl", FaunaType.Animal, [TDf, TRf]);
    public static FaunaKind Monkeys => Make("monkeys", "Monkeys", FaunaType.Animal, [Sav, TDf, TRf, Mgv]);
    public static FaunaKind TropicalDeer => Make("tropicalDeer", "Tropical deer", FaunaType.Animal, [Sav, TDf, TRf]);
    public static FaunaKind ParrotAndMacaw => Make("parrotAndMacaw", "Parrot and macaw", FaunaType.Animal, [TDf, TRf]);
    public static FaunaKind Sloth => Make("sloth", "Sloth", FaunaType.Animal, [TRf]);
    public static FaunaKind Tapir => Make("tapir", "Tapir", FaunaType.Animal, [TDf, TRf]);
    public static FaunaKind Dugong => Make("dugong", "Dugong", FaunaType.Animal, [Mgv], sea: true);
    public static FaunaKind MonitorLizard => Make("monitorLizard", "Monitor lizard", FaunaType.Animal, [TDf, TRf, Mgv]);
    public static FaunaKind Llama => Make("llama", "Llama", FaunaType.Animal, [TGr, TMx, TBl]);
    public static FaunaKind Salmon => Make("salmon", "Salmon", FaunaType.Animal, [Bor, TMx, TRn], sea: true);
    public static FaunaKind CodAndHerring => Make("codAndHerring", "Cod and herring", FaunaType.Animal, [], sea: true);
    public static FaunaKind SturgeonAndEel => Make("sturgeonAndEel", "Sturgeon and eel", FaunaType.Animal, [CSt, TGr, TMx, TBl], sea: true);
    public static FaunaKind Tuna => Make("tuna", "Tuna", FaunaType.Animal, [], sea: true);
    public static FaunaKind PolarBear => Make("polarBear", "Polar bear", FaunaType.Beast, [Ice, Tun], sea: true);
    public static FaunaKind Walrus => Make("walrus", "Walrus", FaunaType.Beast, [Ice, Tun], sea: true);
    public static FaunaKind Narwhal => Make("narwhal", "Narwhal", FaunaType.Beast, [Ice], sea: true);
    public static FaunaKind Whale => Make("whale", "Whale", FaunaType.Beast, [], sea: true);
    public static FaunaKind MuskOx => Make("muskOx", "Musk ox", FaunaType.Beast, [Tun]);
    public static FaunaKind WoollyMammoth => Make("woollyMammoth", "Woolly mammoth", FaunaType.Beast, [Ice, Tun, CSt]);
    public static FaunaKind GreyWolf => Make("greyWolf", "Grey wolf", FaunaType.Beast, [Tun, CSt, Bor, CDs, TGr, WSh, TMx, TBl, TRn]);
    public static FaunaKind BrownBear => Make("brownBear", "Brown bear", FaunaType.Beast, [Tun, CSt, Bor, WSh, TMx, TBl, TRn]);
    public static FaunaKind Tiger => Make("tiger", "Tiger", FaunaType.Beast, [Bor, TMx, TDf, TRf, Mgv]);
    public static FaunaKind SnowLeopard => Make("snowLeopard", "Snow leopard", FaunaType.Beast, [Tun, CSt, CDs]);
    public static FaunaKind Bison => Make("bison", "Bison", FaunaType.Beast, [CSt, TGr, TMx, TBl]);
    public static FaunaKind Aurochs => Make("aurochs", "Aurochs", FaunaType.Beast, [TGr, WSh, TMx, TBl]);
    public static FaunaKind Cougar => Make("cougar", "Cougar", FaunaType.Beast, [CDs, WSh, TMx, TRn]);
    public static FaunaKind Lion => Make("lion", "Lion", FaunaType.Beast, [WSh, HDs, Thn, Sav]);
    public static FaunaKind Leopard => Make("leopard", "Leopard", FaunaType.Beast, [WSh, Thn, Sav, TDf, TRf]);
    public static FaunaKind Cheetah => Make("cheetah", "Cheetah", FaunaType.Beast, [HDs, Thn, Sav]);
    public static FaunaKind Hyena => Make("hyena", "Hyena", FaunaType.Beast, [HDs, Thn, Sav]);
    public static FaunaKind AfricanElephant => Make("africanElephant", "African elephant", FaunaType.Beast, [Thn, Sav, TRf]);
    public static FaunaKind AsianElephant => Make("asianElephant", "Asian elephant", FaunaType.Beast, [TDf, TRf]);
    public static FaunaKind Rhinoceros => Make("rhinoceros", "Rhinoceros", FaunaType.Beast, [Thn, Sav, TDf]);
    public static FaunaKind Hippopotamus => Make("hippopotamus", "Hippopotamus", FaunaType.Beast, [HDs, Sav, TDf, TRf]);
    public static FaunaKind WildBuffalo => Make("wildBuffalo", "Wild buffalo", FaunaType.Beast, [Sav, TDf, TRf]);
    public static FaunaKind Crocodile => Make("crocodile", "Crocodile", FaunaType.Beast, [HDs, Sav, TDf, TRf, Mgv]);
    public static FaunaKind Python => Make("python", "Python", FaunaType.Beast, [Sav, TDf, TRf, Mgv]);
    public static FaunaKind Jaguar => Make("jaguar", "Jaguar", FaunaType.Beast, [TDf, TRf, Mgv]);
    public static FaunaKind BullShark => Make("bullShark", "Bull shark", FaunaType.Beast, [Mgv], sea: true);
    public static FaunaKind KomodoDragon => Make("komodoDragon", "Komodo dragon", FaunaType.Beast, [Sav, TDf]);
    public static FaunaKind Amarok => Make("amarok", "Amarok", FaunaType.Monster, [Ice, Tun, Bor], 75);
    public static FaunaKind SnowWasset => Make("snowWasset", "Snow wasset", FaunaType.Monster, [Ice, Tun, Bor], 60);
    public static FaunaKind RimeDrake => Make("rimeDrake", "Rime drake", FaunaType.Monster, [Ice, Tun], 75);
    public static FaunaKind Griffin => Make("griffin", "Griffin", FaunaType.Monster, [CSt, Bor, CDs], 75);
    public static FaunaKind GoldDiggingAnt => Make("goldDiggingAnt", "Gold-digging ant", FaunaType.Monster, [CSt, CDs, HDs], 60);
    public static FaunaKind SteppePegasus => Make("steppePegasus", "Steppe pegasus", FaunaType.Monster, [CSt, TGr], 75);
    public static FaunaKind Bonnacon => Make("bonnacon", "Bonnacon", FaunaType.Monster, [CSt, TGr, WSh], 60);
    public static FaunaKind RyeWolf => Make("ryeWolf", "Rye wolf", FaunaType.Monster, [TGr, TMx, TBl], 60);
    public static FaunaKind Unicorn => Make("unicorn", "Unicorn", FaunaType.Monster, [TMx, TBl, Sav, TDf], 90);
    public static FaunaKind HercynianStag => Make("hercynianStag", "Hercynian stag", FaunaType.Monster, [Bor, TMx, TBl], 75);
    public static FaunaKind Werewolf => Make("werewolf", "Werewolf", FaunaType.Monster, [Bor, WSh, TMx, TBl], 75);
    public static FaunaKind WillOTheWisp => Make("willOTheWisp", "Will-o'-the-wisp", FaunaType.Monster, [Tun, Bor, TMx, TBl, TRn], 60);
    public static FaunaKind WaterHorse => Make("waterHorse", "Water horse", FaunaType.Monster, [Tun, Bor, TMx, TRn], 60);
    public static FaunaKind Hercinia => Make("hercinia", "Hercinia", FaunaType.Monster, [Bor, TMx, TBl], 60);
    public static FaunaKind Squonk => Make("squonk", "Squonk", FaunaType.Monster, [TMx, TRn], 60);
    public static FaunaKind Wapaloosie => Make("wapaloosie", "Wapaloosie", FaunaType.Monster, [TRn], 60);
    public static FaunaKind Salamander => Make("salamander", "Salamander", FaunaType.Monster, [TMx, TBl, TRn, Vol], 60);
    public static FaunaKind Caladrius => Make("caladrius", "Caladrius", FaunaType.Monster, [TGr, WSh, TBl], 75);
    public static FaunaKind Basilisk => Make("basilisk", "Basilisk", FaunaType.Monster, [CDs, WSh, HDs, Thn], 75);
    public static FaunaKind Amphisbaena => Make("amphisbaena", "Amphisbaena", FaunaType.Monster, [HDs, Thn, Sav], 60);
    public static FaunaKind Phoenix => Make("phoenix", "Phoenix", FaunaType.Monster, [HDs, Thn, Vol], 90);
    public static FaunaKind WingedSerpent => Make("wingedSerpent", "Winged serpent", FaunaType.Monster, [HDs, Thn], 60);
    public static FaunaKind CactusCat => Make("cactusCat", "Cactus cat", FaunaType.Monster, [HDs, Thn], 60);
    public static FaunaKind Roperite => Make("roperite", "Roperite", FaunaType.Monster, [CDs, WSh], 60);
    public static FaunaKind HillDrake => Make("hillDrake", "Hill drake", FaunaType.Monster, [CSt, CDs, WSh, HDs, Thn, Vol], 75);
    public static FaunaKind Catoblepas => Make("catoblepas", "Catoblepas", FaunaType.Monster, [Thn, Sav], 75);
    public static FaunaKind Manticore => Make("manticore", "Manticore", FaunaType.Monster, [Thn, Sav, TDf], 90);
    public static FaunaKind Leucrocuta => Make("leucrocuta", "Leucrocuta", FaunaType.Monster, [Thn, Sav], 75);
    public static FaunaKind Yale => Make("yale", "Yale", FaunaType.Monster, [Thn, Sav, TDf], 60);
    public static FaunaKind Dragon => Make("dragon", "Dragon", FaunaType.Monster, [Sav, TDf, TRf, Vol], 90);
    public static FaunaKind Roc => Make("roc", "Roc", FaunaType.Monster, [Sav, TDf, TRf, Mgv], 90);
    public static FaunaKind CinnamonBird => Make("cinnamonBird", "Cinnamon bird", FaunaType.Monster, [TDf, TRf], 60);
    public static FaunaKind Scitalis => Make("scitalis", "Scitalis", FaunaType.Monster, [TDf, TRf], 60);
    public static FaunaKind JavelinSnake => Make("javelinSnake", "Javelin snake", FaunaType.Monster, [Sav, TDf, TRf, Mgv], 60);
    public static FaunaKind Hydrus => Make("hydrus", "Hydrus", FaunaType.Monster, [Sav, TDf, Mgv], 60);
    public static FaunaKind StormCrane => Make("stormCrane", "Storm crane", FaunaType.Monster, [CSt, TGr, Thn, Sav], 60);
    public static FaunaKind CanopySpinner => Make("canopySpinner", "Canopy spinner", FaunaType.Monster, [TDf, TRf], 60);
    public static FaunaKind MoonOyster => Make("moonOyster", "Moon oyster", FaunaType.Monster, [Mgv], 60, sea: true);
    public static FaunaKind Serra => Make("serra", "Serra", FaunaType.Monster, [], 60, sea: true);
    public static FaunaKind StayShip => Make("stayShip", "Stay-ship", FaunaType.Monster, [Mgv], 60, sea: true);

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Sea { get; init; }

    public double Frequency { get; init; } = 1;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public double MinSupernatural { get; init; }

    public string Description { get; init; } = DefaultTexts.Missing;

    public string Lore { get; init; } = DefaultTexts.Missing;

    private static FaunaKind Make(string id, string name, FaunaType type, Biome[] habitat, double minSupernatural = 0, bool sea = false) =>
        new(id, name, type, habitat)
        {
            Sea = sea,
            Frequency = type switch
            {
                FaunaType.Beast => 0.5,
                FaunaType.Monster => 0.25,
                _ => 1,
            },
            MinSupernatural = minSupernatural,
            Description = DefaultTexts.Of(DefaultTexts.Fauna, id).Description,
            Lore = DefaultTexts.Of(DefaultTexts.Fauna, id).Lore,
        };
}

internal static class BiomeCodes
{
    internal const Biome
        Ice = Biome.IceAndSnow,
        Tun = Biome.Tundra,
        CSt = Biome.ColdSteppe,
        Bor = Biome.BorealForest,
        CDs = Biome.ColdDesert,
        TGr = Biome.TemperateGrassland,
        WSh = Biome.WoodlandAndShrubland,
        TMx = Biome.TemperateMixedForest,
        TBl = Biome.TemperateBroadleafForest,
        TRn = Biome.TemperateRainForest,
        HDs = Biome.HotDesert,
        Thn = Biome.ThornScrub,
        Sav = Biome.Savanna,
        TDf = Biome.TropicalDryForest,
        TRf = Biome.TropicalRainForest,
        Mgv = Biome.Mangrove,
        Vol = Biome.Volcano;
}
