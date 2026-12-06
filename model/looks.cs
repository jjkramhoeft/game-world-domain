using System.Text.Json.Serialization;
using static JJK.GW.Model.AccessoryKind;
using static JJK.GW.Model.RaceId;
using static JJK.GW.Model.Sex;
using static JJK.GW.Model.WealthLevel;
using static JJK.GW.Model.Worn;

namespace JJK.GW.Model;

public sealed record SkinColour(
    string Id,
    string Name,
    string Description)
{
    public static IReadOnlyList<SkinColour> All { get; } =
    [
        VeryFairCool,
        FairNeutral,
        RuddyFair,
        LightBeigeWarm,
        Olive,
        GoldenTan,
        WeatheredBronze,
        LightBrownGolden,
        RedBrown,
        MediumBrownNeutral,
        DarkBrownWarm,
        DeepBrownCool,
        DeepRedBrown,
        DeepOlive,
        SeamedRuddy,
        SeamedBrown,
        GreyGreen,
        DunBrown,
        FrostPale,
        FlushedCopper,
        Tawny,
        ResinFreckledGold,
        ShellGreyWhite,
        DeepBrownGrey,
        CopperBrownGreenVeined,
        DeepOliveGreenVeined,
        GreyCastBrown,
        GreenCastBrown,
        ClearPale,
        TawnyGrey,
        OliveBrownBrightPatched,
        SmokeGrey,
    ];

    public static SkinColour VeryFairCool => new("veryFairCool", "Very fair, cool", "very fair skin with a cool pink undertone, lightly freckled");
    public static SkinColour FairNeutral => new("fairNeutral", "Fair, neutral", "fair skin with a neutral ivory undertone");
    public static SkinColour RuddyFair => new("ruddyFair", "Ruddy fair", "fair skin with a ruddy, wind-reddened flush across the cheeks and nose");
    public static SkinColour LightBeigeWarm => new("lightBeigeWarm", "Light beige, warm", "light beige skin with a warm yellow undertone");
    public static SkinColour Olive => new("olive", "Olive", "light olive skin, a light brown with a muted green-grey undertone");
    public static SkinColour GoldenTan => new("goldenTan", "Golden tan", "golden-tan skin with a warm yellow-gold undertone");
    public static SkinColour WeatheredBronze => new("weatheredBronze", "Weathered bronze", "sun-weathered bronze skin with a warm red-brown cast, creased at the eyes");
    public static SkinColour LightBrownGolden => new("lightBrownGolden", "Light brown, golden", "light brown skin with a warm golden undertone");
    public static SkinColour RedBrown => new("redBrown", "Red-brown", "medium red-brown skin with a warm copper undertone");
    public static SkinColour MediumBrownNeutral => new("mediumBrownNeutral", "Medium brown, neutral", "medium brown skin with a neutral undertone");
    public static SkinColour DarkBrownWarm => new("darkBrownWarm", "Dark brown, warm", "dark brown skin with a warm red undertone");
    public static SkinColour DeepBrownCool => new("deepBrownCool", "Deep brown, cool", "very deep brown skin, near black, with a cool blue sheen in the highlights");
    public static SkinColour DeepRedBrown => new("deepRedBrown", "Deep red-brown", "deep red-brown skin with a warm copper undertone");
    public static SkinColour DeepOlive => new("deepOlive", "Deep olive", "deep olive skin, a medium brown with a muted green undertone");
    public static SkinColour SeamedRuddy => new("seamedRuddy", "Seamed ruddy", "ruddy, wind-reddened skin, thick and deeply creased like worked leather");
    public static SkinColour SeamedBrown => new("seamedBrown", "Seamed brown", "medium brown skin, thick and deeply creased like worked leather");
    public static SkinColour GreyGreen => new("greyGreen", "Grey-green", "dull grey-green skin, the colour of weathered slate with a moss cast");
    public static SkinColour DunBrown => new("dunBrown", "Dun brown", "dull grey-brown skin with no warmth in it");
    public static SkinColour FrostPale => new("frostPale", "Frost pale", "very pale white skin with a cold cast, shading to blue-grey at the lips, the eyelids, the nails and the tips of the ears");
    public static SkinColour FlushedCopper => new("flushedCopper", "Flushed copper", "flushed copper-red skin, as if just in from a hard run");
    public static SkinColour Tawny => new("tawny", "Tawny", "tawny skin, a light yellow-brown");
    public static SkinColour ResinFreckledGold => new("resinFreckledGold", "Resin-freckled gold", "brown-gold skin scattered with small freckles the colour of clear amber resin");
    public static SkinColour ShellGreyWhite => new("shellGreyWhite", "Shell grey-white", "smooth grey-white skin with the faint pearly sheen of the inside of a shell");
    public static SkinColour DeepBrownGrey => new("deepBrownGrey", "Deep brown, grey", "deep brown skin with a cool grey undertone");
    public static SkinColour CopperBrownGreenVeined => new("copperBrownGreenVeined", "Copper-brown, green-veined", "copper-brown skin with a fine tracery of green-bronze lines, like the veins of a leaf, across the shoulders and upper arms");
    public static SkinColour DeepOliveGreenVeined => new("deepOliveGreenVeined", "Deep olive, green-veined", "deep olive skin with a fine tracery of green-bronze lines, like the veins of a leaf, across the shoulders and upper arms");
    public static SkinColour GreyCastBrown => new("greyCastBrown", "Grey-cast brown", "smooth medium brown skin with a grey cast and a faint oiled sheen");
    public static SkinColour GreenCastBrown => new("greenCastBrown", "Green-cast brown", "smooth medium brown skin with a green cast and a faint oiled sheen");
    public static SkinColour ClearPale => new("clearPale", "Clear pale", "very pale, thin skin that seems almost clear, with a faint blue-green tracery of veins at the wrists, the throat and the temples");
    public static SkinColour TawnyGrey => new("tawnyGrey", "Tawny-grey", "tawny-grey skin, a light yellow-brown dulled with grey");
    public static SkinColour OliveBrownBrightPatched => new("oliveBrownBrightPatched", "Olive-brown, bright-patched", "dark olive-brown skin broken by patches of bright colour, sky blue and sulphur yellow, across the throat, the shoulders and the outer arms");
    public static SkinColour SmokeGrey => new("smokeGrey", "Smoke grey", "smooth, even grey skin with a cool cast, the colour of wood smoke");
}

public sealed record EyeColour(
    string Id,
    string Name,
    string Description)
{
    public static IReadOnlyList<EyeColour> All { get; } =
    [
        Blue,
        Grey,
        Green,
        HazelGreen,
        ClearBrown,
        EarthBrown,
        Jet,
        Amber,
        Gold,
        Yellow,
        RustBrown,
        RimmedPaleGrey,
        EmberDark,
        BarPupilGold,
        BeadAmber,
        VeryLightGrey,
        VeryLightGreen,
        AllBlack,
        SilverGrey,
        LightGreyBlue,
        YellowRingedDark,
        SlitPupilAmber,
        SlitPupilGold,
        SlitPupilCopper,
        SlitPupilGreen,
        SlitPupilPaleBlue,
        OddSlitPupilEyes,
    ];

    public static EyeColour Blue => new("blue", "Blue", "clear blue eyes");
    public static EyeColour Grey => new("grey", "Grey", "clear grey eyes");
    public static EyeColour Green => new("green", "Green", "green eyes");
    public static EyeColour HazelGreen => new("hazelGreen", "Hazel-green", "hazel-green eyes, green at the rim and brown around the pupil");
    public static EyeColour ClearBrown => new("clearBrown", "Clear brown", "clear light brown eyes");
    public static EyeColour EarthBrown => new("earthBrown", "Earth brown", "dark brown eyes");
    public static EyeColour Jet => new("jet", "Jet", "eyes so dark that iris and pupil read as one black");
    public static EyeColour Amber => new("amber", "Amber", "amber eyes, a clear golden brown");
    public static EyeColour Gold => new("gold", "Gold", "clear gold eyes");
    public static EyeColour Yellow => new("yellow", "Yellow", "small yellow eyes");
    public static EyeColour RustBrown => new("rustBrown", "Rust brown", "small red-brown eyes");
    public static EyeColour RimmedPaleGrey => new("rimmedPaleGrey", "Rimmed pale grey", "pale grey eyes with a dark rim around the iris");
    public static EyeColour EmberDark => new("emberDark", "Ember dark", "dark eyes with a ruddy light in them, like a coal seen through ash");
    public static EyeColour BarPupilGold => new("barPupilGold", "Bar-pupil gold", "pale gold eyes whose pupil is a dark horizontal bar, level with the ground");
    public static EyeColour BeadAmber => new("beadAmber", "Bead amber", "amber-gold eyes that catch the light like a bead of resin held to the sun");
    public static EyeColour VeryLightGrey => new("veryLightGrey", "Very light grey", "very light grey eyes, almost without colour");
    public static EyeColour VeryLightGreen => new("veryLightGreen", "Very light green", "very light green eyes, almost without colour");
    public static EyeColour AllBlack => new("allBlack", "All black", "large eyes that are wholly black from lid to lid, with no white and no iris, glossy as wet stone");
    public static EyeColour SilverGrey => new("silverGrey", "Silver-grey", "pale silver-grey eyes");
    public static EyeColour LightGreyBlue => new("lightGreyBlue", "Light grey-blue", "light grey-blue eyes");
    public static EyeColour YellowRingedDark => new("yellowRingedDark", "Yellow-ringed dark", "dark eyes with a narrow yellow ring around the iris");
    public static EyeColour SlitPupilAmber => new("slitPupilAmber", "Slit-pupil amber", "bright amber eyes whose pupil is a narrow upright slit, like a cat's");
    public static EyeColour SlitPupilGold => new("slitPupilGold", "Slit-pupil gold", "bright gold eyes whose pupil is a narrow upright slit, like a cat's");
    public static EyeColour SlitPupilCopper => new("slitPupilCopper", "Slit-pupil copper", "bright copper eyes, a red-gold, whose pupil is a narrow upright slit, like a cat's");
    public static EyeColour SlitPupilGreen => new("slitPupilGreen", "Slit-pupil green", "bright green eyes whose pupil is a narrow upright slit, like a cat's");
    public static EyeColour SlitPupilPaleBlue => new("slitPupilPaleBlue", "Slit-pupil pale blue", "bright pale blue eyes whose pupil is a narrow upright slit, like a cat's");
    public static EyeColour OddSlitPupilEyes => new("oddSlitPupilEyes", "Odd slit-pupil eyes", "one bright amber eye and one bright pale blue eye, each with a pupil that is a narrow upright slit, like a cat's");
}

public sealed record HairColour(
    string Id,
    string Name,
    string Description)
{
    public static IReadOnlyList<HairColour> All { get; } =
    [
        Black,
        SoftBlack,
        DarkBrown,
        Chestnut,
        LightBrown,
        Sandy,
        GoldenBlond,
        Flaxen,
        CopperRed,
        Auburn,
        GreyingDark,
        GreyingFair,
        IronGrey,
        White,
        SilverWhite,
        AshGrey,
        SnowWhite,
        DarkRed,
        BarkBrown,
        SaltPale,
        RingedDarkAndPale,
        BrindledBrownGrey,
        PatchedTwoColour,
    ];

    public static HairColour Black => new("black", "Black", "jet black hair with a faint blue sheen") { Greying = "greyingDark" };
    public static HairColour SoftBlack => new("softBlack", "Soft black", "off-black hair that shows dark brown in sunlight") { Greying = "greyingDark" };
    public static HairColour DarkBrown => new("darkBrown", "Dark brown", "dark brown hair") { Greying = "greyingDark" };
    public static HairColour Chestnut => new("chestnut", "Chestnut", "chestnut brown hair with a reddish cast") { Greying = "greyingDark" };
    public static HairColour LightBrown => new("lightBrown", "Light brown", "light ash-brown hair") { Greying = "greyingDark" };
    public static HairColour Sandy => new("sandy", "Sandy", "sandy dark-blond hair") { Greying = "greyingFair" };
    public static HairColour GoldenBlond => new("goldenBlond", "Golden blond", "golden blond hair") { Greying = "greyingFair" };
    public static HairColour Flaxen => new("flaxen", "Flaxen", "pale flaxen blond hair, the colour of dry straw") { Greying = "greyingFair" };
    public static HairColour CopperRed => new("copperRed", "Copper red", "bright copper-red hair") { Greying = "greyingFair" };
    public static HairColour Auburn => new("auburn", "Auburn", "dark auburn hair, red-brown") { Greying = "greyingFair" };
    public static HairColour GreyingDark => new("greyingDark", "Greying dark", "dark hair streaked with grey at the temples and through the length") { Greying = "ironGrey" };
    public static HairColour GreyingFair => new("greyingFair", "Greying fair", "faded blond or red hair turning ash-white at the temples") { Greying = "white" };
    public static HairColour IronGrey => new("ironGrey", "Iron grey", "fully iron-grey hair") { Greying = "white" };
    public static HairColour White => new("white", "White", "thin white hair of old age");
    public static HairColour SilverWhite => new("silverWhite", "Silver-white", "smooth, shining silver-white hair on a young face");
    public static HairColour AshGrey => new("ashGrey", "Ash grey", "pale ash-grey hair, even in colour from root to tip, on a young face");
    public static HairColour SnowWhite => new("snowWhite", "Snow white", "dense pure white hair with no yellow in it, on an unlined face");
    public static HairColour DarkRed => new("darkRed", "Dark red", "deep dark red hair, near black in shadow and wine-red in the light") { Greying = "greyingDark" };
    public static HairColour BarkBrown => new("barkBrown", "Bark brown", "dull grey-brown hair, the colour of tree bark") { Greying = "greyingDark" };
    public static HairColour SaltPale => new("saltPale", "Salt pale", "pale, stiff hair bleached almost white, with a dull straw cast");
    public static HairColour RingedDarkAndPale => new("ringedDarkAndPale", "Ringed dark and pale", "long hair banded along its whole length in rings of dark brown and pale blond, each ring a hand's width");
    public static HairColour BrindledBrownGrey => new("brindledBrownGrey", "Brindled brown-grey", "thick hair streaked unevenly in brown and grey");
    public static HairColour PatchedTwoColour => new("patchedTwoColour", "Patched two-colour", "hair of two colours, black broken by uneven patches and streaks of ginger");

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public string? Greying { get; init; }
}

public sealed record WornBy
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Sex? Sex { get; init; }

    public IReadOnlyList<RaceId> Races { get; init; } = [];

    public WealthLevel LowestWealth { get; init; } = WealthLevel.Destitute;

    public WealthLevel HighestWealth { get; init; } = WealthLevel.Rich;

    public IReadOnlyList<VocationId> Vocations { get; init; } = [];

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public int? LowestAge { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public int? HighestAge { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool? Married { get; init; }
}

public sealed record Hairstyle(
    string Id,
    string Name)
{
    public static IReadOnlyList<Hairstyle> All { get; } =
    [
        LooseWithCirclet,
        SingleBackBraid,
        TwinLongPlaits,
        CrownBraid,
        KnottedTail,
        VeilAndWimple,
        NettedSideCoils,
        NapeKnot,
        TieredCurls,
        BluntBraidedWig,
        BeadedCornrows,
        OchrePlaits,
        ShavedHead,
        TallHeadwrap,
        PinnedHighKnot,
        TrailingCourtHair,
        FloweredBraid,
        WingedHorns,
        CroppedShort,
        HalfUpSideBraids,
        ShortCrop,
        BowlCrop,
        ChinLengthBob,
        Tonsure,
        LongAndLoose,
        Topknot,
        ShavedCrownWithSideBraids,
        BareScalp,
        WarriorBraids,
        OiledRinglets,
        CombedLongWithBraidedBeard,
        PatternShavedScalp,
        ClayAndBeadCrown,
        OiledLongHair,
        LongAndSweptBack,
        RingedBeardBraids,
        CurlyMop,
        WhiteTufts,
        PointedCap,
        CoarseCrest,
        RoughKnot,
        DenseCloseCrop,
        HardTieBack,
        Hairless,
        FlatSkullBraids,
        OiledSlickBack,
    ];

    public static Hairstyle LooseWithCirclet => Make("looseWithCirclet", "Loose with circlet", By(Female, [Midlanders, Flinchless, Elf], toAge: 30, married: false));
    public static Hairstyle SingleBackBraid => Make("singleBackBraid", "Single back braid", By(Female, [Northmen, Midlanders, GrassRiders, Rainkeepers, Swiftborn, .. PlainHair]));
    public static Hairstyle TwinLongPlaits => Make("twinLongPlaits", "Twin long plaits", By(Female, [Midlanders, Flinchless], from: Comfortable, toAge: 35));
    public static Hairstyle CrownBraid => Make("crownBraid", "Crown braid", By(Female, [Northmen, Midlanders, Flinchless], to: Comfortable));
    public static Hairstyle KnottedTail => Make("knottedTail", "Knotted tail", By(Female, [Northmen]));
    public static Hairstyle VeilAndWimple => Make("veilAndWimple", "Veil and wimple", By(Female, [Midlanders, Flinchless], from: Common, married: true));
    public static Hairstyle NettedSideCoils => Make("nettedSideCoils", "Netted side coils", By(Female, [Midlanders, Flinchless], from: Rich));
    public static Hairstyle NapeKnot => Make("napeKnot", "Nape knot", By(Female, [SaltroadFolk, .. PlainHair]));
    public static Hairstyle TieredCurls => Make("tieredCurls", "Tiered curls", By(Female, [SaltroadFolk], from: Rich));
    public static Hairstyle BluntBraidedWig => Make("bluntBraidedWig", "Blunt braided wig", By(races: [SaltroadFolk], from: Comfortable));
    public static Hairstyle BeadedCornrows => Make("beadedCornrows", "Beaded cornrows", By(races: [Sunlanders, Shoalfolk]));
    public static Hairstyle OchrePlaits => Make("ochrePlaits", "Ochre plaits", By(Female, [Sunlanders], fromAge: 13));
    public static Hairstyle ShavedHead => Make("shavedHead", "Shaved head", By(Female, [SaltroadFolk, Sunlanders]));
    public static Hairstyle TallHeadwrap => Make("tallHeadwrap", "Tall headwrap", By(Female, [Sunlanders], married: true));
    public static Hairstyle PinnedHighKnot => Make("pinnedHighKnot", "Pinned high knot", By(Female, [CanalFolk]));
    public static Hairstyle TrailingCourtHair => Make("trailingCourtHair", "Trailing court hair", By(Female, [CanalFolk], from: Rich));
    public static Hairstyle FloweredBraid => Make("floweredBraid", "Flowered braid", By(Female, [Rainkeepers]));
    public static Hairstyle WingedHorns => Make("wingedHorns", "Winged horns", By(Female, [GrassRiders], from: Comfortable, married: true));
    public static Hairstyle CroppedShort => Make("croppedShort", "Cropped short", By(Female, [Hearthbloods, Shoalfolk, Flinchless, Catfolk]));
    public static Hairstyle HalfUpSideBraids => Make("halfUpSideBraids", "Half-up side braids", By(Female, [Elf, Midlanders], from: Comfortable));
    public static Hairstyle ShortCrop => Make("shortCrop", "Short crop", By(Male, [Midlanders, SaltroadFolk, Hearthbloods, Shoalfolk, .. PlainHair]));
    public static Hairstyle BowlCrop => Make("bowlCrop", "Bowl crop", By(Male, [Midlanders, Flinchless]));
    public static Hairstyle ChinLengthBob => Make("chinLengthBob", "Chin-length bob", By(Male, [Midlanders, Flinchless], from: Common));
    public static Hairstyle Tonsure => Make("tonsure", "Tonsure", By(Male, [Midlanders, Flinchless], vocations: [VocationId.Priest, VocationId.Scribe]));
    public static Hairstyle LongAndLoose => Make("longAndLoose", "Long and loose", By(Male, [Northmen, Midlanders, Swiftborn, .. PlainHair]));
    public static Hairstyle Topknot => Make("topknot", "Topknot", By(Male, [CanalFolk]));
    public static Hairstyle ShavedCrownWithSideBraids => Make("shavedCrownWithSideBraids", "Shaved crown with side braids", By(Male, [GrassRiders]));
    public static Hairstyle BareScalp => Make("bareScalp", "Bare scalp", By(Male, [SaltroadFolk, Sunlanders]));
    public static Hairstyle WarriorBraids => Make("warriorBraids", "Warrior braids", By(Male, [Sunlanders], toAge: 35));
    public static Hairstyle OiledRinglets => Make("oiledRinglets", "Oiled ringlets", By(Male, [SaltroadFolk], from: Comfortable));
    public static Hairstyle CombedLongWithBraidedBeard => Make("combedLongWithBraidedBeard", "Combed long with braided beard", By(Male, [Northmen]));
    public static Hairstyle PatternShavedScalp => Make("patternShavedScalp", "Pattern-shaved scalp", By(races: [Sunlanders]));
    public static Hairstyle ClayAndBeadCrown => Make("clayAndBeadCrown", "Clay and bead crown", By(races: [Sunlanders], from: Comfortable));
    public static Hairstyle OiledLongHair => Make("oiledLongHair", "Oiled long hair", By(races: [Rainkeepers, Twofold]));
    public static Hairstyle LongAndSweptBack => Make("longAndSweptBack", "Long and swept back", By(races: [Elf]));
    public static Hairstyle RingedBeardBraids => Make("ringedBeardBraids", "Ringed beard braids", By(races: [Dwarf]));
    public static Hairstyle CurlyMop => Make("curlyMop", "Curly mop", By(races: [Halfling]));
    public static Hairstyle WhiteTufts => Make("whiteTufts", "White tufts", By(races: [Gnome]));
    public static Hairstyle PointedCap => Make("pointedCap", "Pointed cap", By(races: [Gnome]));
    public static Hairstyle CoarseCrest => Make("coarseCrest", "Coarse crest", By(races: [Orc]));
    public static Hairstyle RoughKnot => Make("roughKnot", "Rough knot", By(races: [Orc]));
    public static Hairstyle DenseCloseCrop => Make("denseCloseCrop", "Dense close crop", By(races: [Hoarkin]));
    public static Hairstyle HardTieBack => Make("hardTieBack", "Hard tie-back", By(races: [Widegaze]));
    public static Hairstyle Hairless => Make("hairless", "Hairless", By(races: [Noonfolk]));
    public static Hairstyle FlatSkullBraids => Make("flatSkullBraids", "Flat skull braids", By(races: [Boughwalkers]));
    public static Hairstyle OiledSlickBack => Make("oiledSlickBack", "Oiled slick-back", By(races: [Bitterbloods]));

    public WornBy WornBy { get; init; } = new();

    public string Description { get; init; } = DefaultTexts.Missing;

    public string Lore { get; init; } = DefaultTexts.Missing;

    private static Hairstyle Make(string id, string name, WornBy wornBy)
    {
        var (description, lore) = DefaultTexts.Of(DefaultTexts.Hairstyles, id);
        return new(id, name) { WornBy = wornBy, Description = description, Lore = lore };
    }
}

public sealed record Outfit(
    string Id,
    string Name)
{
    public static IReadOnlyList<Outfit> All { get; } =
    [
        KirtleAndApron,
        StrapDressAndBrooches,
        SidelessSurcoat,
        HighBeltedGown,
        QueensMantle,
        NunsHabit,
        FurParka,
        BandedHerderTunic,
        PinnedTunicAndWrap,
        PriestessWhites,
        JewelledCourtCollar,
        LinenSheathAndBroadCollar,
        DesertBodyWrap,
        CourtKaftan,
        WrappedRidingCoat,
        DrapedSari,
        JacketAndHighSkirt,
        LayeredCourtRobes,
        FieldJacketAndStrawHat,
        BreastClothAndSarong,
        WrapperAndBlouse,
        StripWovenRoyalCloth,
        RedHerderCloth,
        HealersGownAndSatchel,
        HuntersHoodAndJerkin,
        SorceressRobe,
        PaddedCoatAndMailShirt,
        BeggarsRags,
        PlayersMotley,
        FieldTunicAndHood,
        SmithsLeatherApron,
        MinersHoodAndSeatLeather,
        FurredGownAndWoundHood,
        DoubletAndHose,
        KingsMantleAndCrown,
        MonksHabit,
        MailAndSurcoat,
        PaddedJackAndKettleHat,
        LamellarCoat,
        ShoulderPinnedCloakAndTunic,
        CitizensToga,
        OneShoulderWorkTunic,
        LinenKiltAndBroadCollar,
        VeilTurbanAndRobe,
        WaistClothAndShoulderCloth,
        OfficialsBadgeRobe,
        WideSleevedGrandRobe,
        CrossedRobeAndSash,
        WizardsRobeAndPointedHat,
        GuildCutTownDress,
        IndigoWrappedCotton,
        WoodlandGreysAndGreens,
        ThickWoolAndToolBelt,
        BrightWaistcoatAndWideHat,
        ManyPocketedCoat,
        HideAndWonArmour,
        SingleSealskin,
        KiltAndOpenVest,
        PlainLongCoatAndCutAwayHat,
        PaleWrappedLinen,
        QuiltedRobeAndClothMask,
        QuiltedRobeAndHornVisor,
        HipWrapBareBack,
        ShortWrapsAndPouchBelts,
        LoinclothAndDiveBelt,
        HoodLongSleevesAndGloves,
        WrappedCottonSaffronSash,
        WrappedCottonIndigoSash,
        BareShoulderedHomeWrap,
        GlovesAndWaxedSkin,
        LooseTailSlitClothes,
        HoodAndBoundTail,
    ];

    public static Outfit KirtleAndApron => Make("kirtleAndApron", "Kirtle and apron", By(Female, Midland, from: Poor, to: Common), "grey", "white");
    public static Outfit StrapDressAndBrooches => Make("strapDressAndBrooches", "Strap dress and brooches", By(Female, [Northmen], from: Poor));
    public static Outfit SidelessSurcoat => Make("sidelessSurcoat", "Sideless surcoat", By(Female, Midland, from: Rich));
    public static Outfit HighBeltedGown => Make("highBeltedGown", "High-belted gown", By(Female, Midland, from: Comfortable));
    public static Outfit QueensMantle => Make("queensMantle", "Queen's mantle", By(Female, Midland, from: Rich, vocations: [VocationId.Noble]));
    public static Outfit NunsHabit => Make("nunsHabit", "Nun's habit", By(Female, Trades, vocations: [VocationId.Priest]), "black", "white");
    public static Outfit FurParka => Make("furParka", "Fur parka", By(races: [Northmen], vocations: [VocationId.Hunter, VocationId.Fisher]), "brown", "cream");
    public static Outfit BandedHerderTunic => Make("bandedHerderTunic", "Banded herder tunic", By(races: [Northmen], vocations: [VocationId.Herder]));
    public static Outfit PinnedTunicAndWrap => Make("pinnedTunicAndWrap", "Pinned tunic and wrap", By(Female, [Swiftborn]));
    public static Outfit PriestessWhites => Make("priestessWhites", "Priestess whites", By(Female, [Swiftborn], vocations: [VocationId.Priest]), "white", "purple");
    public static Outfit JewelledCourtCollar => Make("jewelledCourtCollar", "Jewelled court collar", By(Female, [SaltroadFolk], from: Rich), accent: "gold");
    public static Outfit LinenSheathAndBroadCollar => Make("linenSheathAndBroadCollar", "Linen sheath and broad collar", By(Female, [SaltroadFolk], from: Comfortable), "white", "blue");
    public static Outfit DesertBodyWrap => Make("desertBodyWrap", "Desert body wrap", By(Female, [SaltroadFolk]));
    public static Outfit CourtKaftan => Make("courtKaftan", "Court kaftan", By(races: [SaltroadFolk], from: Rich));
    public static Outfit WrappedRidingCoat => Make("wrappedRidingCoat", "Wrapped riding coat", By(races: [GrassRiders]));
    public static Outfit DrapedSari => Make("drapedSari", "Draped sari", By(Female, [Rainkeepers]));
    public static Outfit JacketAndHighSkirt => Make("jacketAndHighSkirt", "Jacket and high skirt", By(Female, [CanalFolk], from: Comfortable));
    public static Outfit LayeredCourtRobes => Make("layeredCourtRobes", "Layered court robes", By(Female, [CanalFolk], from: Rich));
    public static Outfit FieldJacketAndStrawHat => Make("fieldJacketAndStrawHat", "Field jacket and straw hat", By(races: [CanalFolk], to: Common), "cream", "tan");
    public static Outfit BreastClothAndSarong => Make("breastClothAndSarong", "Breast cloth and sarong", By(Female, [Rainkeepers]));
    public static Outfit WrapperAndBlouse => Make("wrapperAndBlouse", "Wrapper and blouse", By(Female, [Sunlanders], from: Poor, to: Comfortable));
    public static Outfit StripWovenRoyalCloth => Make("stripWovenRoyalCloth", "Strip-woven royal cloth", By(races: [Sunlanders], from: Rich));
    public static Outfit RedHerderCloth => Make("redHerderCloth", "Red herder cloth", By(races: [Sunlanders], to: Common), "red");
    public static Outfit HealersGownAndSatchel => Make("healersGownAndSatchel", "Healer's gown and satchel", By(Female, Trades, vocations: [VocationId.Healer]), "cream", "white");
    public static Outfit HuntersHoodAndJerkin => Make("huntersHoodAndJerkin", "Hunter's hood and jerkin", By(races: Trades, vocations: [VocationId.Hunter, VocationId.Forester]), "olive", "brown");
    public static Outfit SorceressRobe => Make("sorceressRobe", "Sorceress robe", By(Female, Trades, from: Common, vocations: [VocationId.Mage, VocationId.Seer]));
    public static Outfit PaddedCoatAndMailShirt => Make("paddedCoatAndMailShirt", "Padded coat and mail shirt", By(Female, Trades, vocations: [VocationId.Soldier, VocationId.Guard, VocationId.Bandit]), "cream", "grey");
    public static Outfit BeggarsRags => Make("beggarsRags", "Beggar's rags", By(races: Ragged, to: Destitute), "brown");
    public static Outfit PlayersMotley => Make("playersMotley", "Player's motley", By(races: Trades, vocations: [VocationId.Entertainer]));
    public static Outfit FieldTunicAndHood => Make("fieldTunicAndHood", "Field tunic and hood", By(Male, Midland, from: Poor, to: Common), "brown", "cream");
    public static Outfit SmithsLeatherApron => Make("smithsLeatherApron", "Smith's leather apron", By(races: [.. Trades, Dwarf], vocations: [VocationId.Smith, VocationId.Smelter]), "brown", "cream");
    public static Outfit MinersHoodAndSeatLeather => Make("minersHoodAndSeatLeather", "Miner's hood and seat leather", By(races: [.. Trades, Dwarf], vocations: [VocationId.Miner, VocationId.Quarryman]), "cream", "brown");
    public static Outfit FurredGownAndWoundHood => Make("furredGownAndWoundHood", "Furred gown and wound hood", By(Male, Midland, from: Comfortable));
    public static Outfit DoubletAndHose => Make("doubletAndHose", "Doublet and hose", By(Male, Midland, from: Comfortable, toAge: 40));
    public static Outfit KingsMantleAndCrown => Make("kingsMantleAndCrown", "King's mantle and crown", By(Male, Midland, from: Rich, vocations: [VocationId.Noble]));
    public static Outfit MonksHabit => Make("monksHabit", "Monk's habit", By(Male, Trades, vocations: [VocationId.Priest, VocationId.Scribe, VocationId.Scholar]), "brown");
    public static Outfit MailAndSurcoat => Make("mailAndSurcoat", "Mail and surcoat", By(Male, Midland, from: Comfortable, vocations: [VocationId.Noble, VocationId.Soldier]));
    public static Outfit PaddedJackAndKettleHat => Make("paddedJackAndKettleHat", "Padded jack and kettle hat", By(Male, Trades, vocations: [VocationId.Guard, VocationId.Soldier]), "cream", "grey");
    public static Outfit LamellarCoat => Make("lamellarCoat", "Lamellar coat", By(Male, [GrassRiders, CanalFolk], vocations: [VocationId.Soldier, VocationId.Guard]));
    public static Outfit ShoulderPinnedCloakAndTunic => Make("shoulderPinnedCloakAndTunic", "Shoulder-pinned cloak and tunic", By(Male, [Northmen], from: Poor));
    public static Outfit CitizensToga => Make("citizensToga", "Citizen's toga", By(Male, [Swiftborn], from: Common), "white");
    public static Outfit OneShoulderWorkTunic => Make("oneShoulderWorkTunic", "One-shoulder work tunic", By(Male, [Swiftborn], to: Common), "cream");
    public static Outfit LinenKiltAndBroadCollar => Make("linenKiltAndBroadCollar", "Linen kilt and broad collar", By(Male, [SaltroadFolk]), "white");
    public static Outfit VeilTurbanAndRobe => Make("veilTurbanAndRobe", "Veil-turban and robe", By(Male, [SaltroadFolk]), "indigo", "white");
    public static Outfit WaistClothAndShoulderCloth => Make("waistClothAndShoulderCloth", "Waist cloth and shoulder cloth", By(Male, [Rainkeepers]));
    public static Outfit OfficialsBadgeRobe => Make("officialsBadgeRobe", "Official's badge robe", By(Male, [CanalFolk], from: Comfortable, vocations: [VocationId.Official, VocationId.Scribe]));
    public static Outfit WideSleevedGrandRobe => Make("wideSleevedGrandRobe", "Wide-sleeved grand robe", By(races: [SaltroadFolk, Sunlanders], from: Comfortable));
    public static Outfit CrossedRobeAndSash => Make("crossedRobeAndSash", "Crossed robe and sash", By(races: [CanalFolk]));
    public static Outfit WizardsRobeAndPointedHat => Make("wizardsRobeAndPointedHat", "Wizard's robe and pointed hat", By(Male, Trades, vocations: [VocationId.Mage, VocationId.Seer, VocationId.Alchemist]), "grey");
    public static Outfit GuildCutTownDress => Make("guildCutTownDress", "Guild-cut town dress", By(races: Midland, from: Common, to: Comfortable));
    public static Outfit IndigoWrappedCotton => Make("indigoWrappedCotton", "Indigo wrapped cotton", By(races: [Sunlanders]), "indigo");
    public static Outfit WoodlandGreysAndGreens => Make("woodlandGreysAndGreens", "Woodland greys and greens", By(races: [Elf]), "forestGreen", "grey");
    public static Outfit ThickWoolAndToolBelt => Make("thickWoolAndToolBelt", "Thick wool and tool belt", By(races: [Dwarf]));
    public static Outfit BrightWaistcoatAndWideHat => Make("brightWaistcoatAndWideHat", "Bright waistcoat and wide hat", By(races: [Halfling]));
    public static Outfit ManyPocketedCoat => Make("manyPocketedCoat", "Many-pocketed coat", By(races: [Gnome]));
    public static Outfit HideAndWonArmour => Make("hideAndWonArmour", "Hide and won armour", By(races: [Orc]), "brown", "grey");
    public static Outfit SingleSealskin => Make("singleSealskin", "Single sealskin", By(races: [Hoarkin]), "grey");
    public static Outfit KiltAndOpenVest => Make("kiltAndOpenVest", "Kilt and open vest", By(races: [Hearthbloods]));
    public static Outfit PlainLongCoatAndCutAwayHat => Make("plainLongCoatAndCutAwayHat", "Plain long coat and cut-away hat", By(races: [Widegaze]), "grey");
    public static Outfit PaleWrappedLinen => Make("paleWrappedLinen", "Pale wrapped linen", By(races: [Brinefolk]), "cream", "black");
    public static Outfit QuiltedRobeAndClothMask => Make("quiltedRobeAndClothMask", "Quilted robe and cloth mask", By(races: [Duskreaders]), "black");
    public static Outfit QuiltedRobeAndHornVisor => Make("quiltedRobeAndHornVisor", "Quilted robe and horn visor", By(races: [Duskreaders]), "black");
    public static Outfit HipWrapBareBack => Make("hipWrapBareBack", "Hip wrap, bare back", By(races: [Noonfolk]));
    public static Outfit ShortWrapsAndPouchBelts => Make("shortWrapsAndPouchBelts", "Short wraps and pouch belts", By(races: [Boughwalkers]), "brown");
    public static Outfit LoinclothAndDiveBelt => Make("loinclothAndDiveBelt", "Loincloth and dive belt", By(races: [Shoalfolk]), "cream");
    public static Outfit HoodLongSleevesAndGloves => Make("hoodLongSleevesAndGloves", "Hood, long sleeves and gloves", By(races: [Lanternkin]));
    public static Outfit WrappedCottonSaffronSash => Make("wrappedCottonSaffronSash", "Wrapped cotton, saffron sash", By(races: [Twofold], toAge: 29), "cream", "saffron");
    public static Outfit WrappedCottonIndigoSash => Make("wrappedCottonIndigoSash", "Wrapped cotton, indigo sash", By(races: [Twofold], fromAge: 30), "cream", "indigo");
    public static Outfit BareShoulderedHomeWrap => Make("bareShoulderedHomeWrap", "Bare-shouldered home wrap", By(races: [Bitterbloods]));
    public static Outfit GlovesAndWaxedSkin => Make("glovesAndWaxedSkin", "Gloves and waxed skin", By(races: [Bitterbloods]));
    public static Outfit LooseTailSlitClothes => Make("looseTailSlitClothes", "Loose tail-slit clothes", By(races: [Catfolk]));
    public static Outfit HoodAndBoundTail => Make("hoodAndBoundTail", "Hood and bound tail", By(races: [Catfolk], vocations: [VocationId.Merchant, VocationId.Official]));

    public const string MainColourMark = "{main}";

    public const string AccentColourMark = "{accent}";

    public WornBy WornBy { get; init; } = new();

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public string? MainColour { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public string? AccentColour { get; init; }

    public string Description { get; init; } = DefaultTexts.Missing;

    public string Lore { get; init; } = DefaultTexts.Missing;

    public string DescriptionIn(string? mainColourName, string? accentColourName) => Description
        .Replace(MainColourMark, Word(mainColourName), StringComparison.Ordinal)
        .Replace(AccentColourMark, Word(accentColourName), StringComparison.Ordinal);

    private static string Word(string? colourName) =>
        string.IsNullOrWhiteSpace(colourName) ? "undyed" : colourName.Trim().ToLowerInvariant();

    private static Outfit Make(string id, string name, WornBy wornBy, string? main = null, string? accent = null)
    {
        var (description, lore) = DefaultTexts.Of(DefaultTexts.Outfits, id);
        return new(id, name) { WornBy = wornBy, MainColour = main, AccentColour = accent, Description = description, Lore = lore };
    }
}

public enum AccessoryKind
{
    Necklace,
    Earrings,
    Bracelet,
    Ring,
    Brooch,
    Crown,
    BodyJewellery,
    HairJewellery,
}

public sealed record Accessory(
    string Id,
    string Name,
    AccessoryKind Kind)
{
    public static IReadOnlyList<Accessory> All { get; } =
    [
        AmberAndGlassBeadString,
        HammerAmulet,
        TwistedNeckRing,
        ToothAndBoneString,
        BlueGlazedBeadString,
        CowrieShellString,
        RedCoralBeadCollar,
        MarriageThread,
        SilverAmuletCase,
        ChainOfOffice,
        IvoryAmuletString,
        PlainHoopEarrings,
        PearlDropEarrings,
        FiligreeFlowerEarrings,
        SingleEarRing,
        BronzeUpperArmBand,
        StackedGlassBangles,
        BeastHeadBangle,
        SerpentArmlet,
        OpenBrassBangle,
        GoldSignetRing,
        BronzeSealRing,
        ClaspedHandsRing,
        CabochonStoneRing,
        ScarabSwivelRing,
        ArchersThumbRing,
        BowFibula,
        RingBrooch,
        PenannularCloakBrooch,
        GarnetDiscBrooch,
        PilgrimBadge,
        ChainedTriangleBrooches,
        GoldStagPlaque,
        PlainBrowCirclet,
        WhiteClothDiadem,
        OakLeafWreath,
        BeadedFringeCrown,
        PhoenixCrown,
        GoldNoseRing,
        BelledAnklets,
        JadeBeltPendant,
        ForeheadPendant,
        CarvedHairComb,
        TempleRings,
        BloodLampVial,
        SignalMirrorDisc,
        ScentedWristCord,
        GroovedRelayRing,
        ShapedSaltCrust,
        BandedTusks,
        ShellBraidBeads,
    ];

    public static Accessory AmberAndGlassBeadString => Make("amberAndGlassBeadString", "Amber and glass bead string", Necklace, By(Female, [Northmen]));
    public static Accessory HammerAmulet => Make("hammerAmulet", "Hammer amulet", Necklace, By(races: [Northmen]));
    public static Accessory TwistedNeckRing => Make("twistedNeckRing", "Twisted neck ring", Necklace, By(races: [Northmen, Midlanders, GrassRiders, Orc, Hearthbloods, Widegaze], from: Rich));
    public static Accessory ToothAndBoneString => Make("toothAndBoneString", "Tooth and bone string", Necklace, By(races: [Sunlanders, Orc, Hoarkin, Amberbloods, Catfolk]));
    public static Accessory BlueGlazedBeadString => Make("blueGlazedBeadString", "Blue glazed bead string", Necklace, By(races: [SaltroadFolk], to: Common));
    public static Accessory CowrieShellString => Make("cowrieShellString", "Cowrie shell string", Necklace, By(Female, [Sunlanders, Shoalfolk, Catfolk], to: Common));
    public static Accessory RedCoralBeadCollar => Make("redCoralBeadCollar", "Red coral bead collar", Necklace, By(races: [Sunlanders], from: Rich));
    public static Accessory MarriageThread => Make("marriageThread", "Marriage thread", Necklace, By(Female, [Rainkeepers], married: true));
    public static Accessory SilverAmuletCase => Make("silverAmuletCase", "Silver amulet case", Necklace, By(races: [SaltroadFolk], from: Common));
    public static Accessory ChainOfOffice => Make("chainOfOffice", "Chain of office", Necklace, By(Male, [Midlanders, Flinchless], from: Rich));
    public static Accessory IvoryAmuletString => Make("ivoryAmuletString", "Ivory amulet string", Necklace, By(races: [Hoarkin]));
    public static Accessory PlainHoopEarrings => Make("plainHoopEarrings", "Plain hoop earrings", Earrings, By(races: [SaltroadFolk, Sunlanders, GrassRiders, Rainkeepers, Brinefolk, Noonfolk, Swiftborn, Bitterbloods]));
    public static Accessory PearlDropEarrings => Make("pearlDropEarrings", "Pearl drop earrings", Earrings, By(Female, [SaltroadFolk], from: Comfortable));
    public static Accessory FiligreeFlowerEarrings => Make("filigreeFlowerEarrings", "Filigree flower earrings", Earrings, By(Female, [Rainkeepers], from: Comfortable));
    public static Accessory SingleEarRing => Make("singleEarRing", "Single ear ring", Earrings, By(Male, [SaltroadFolk, GrassRiders]));
    public static Accessory BronzeUpperArmBand => Make("bronzeUpperArmBand", "Bronze upper-arm band", Bracelet, By(races: [Sunlanders, Rainkeepers, Dwarf, Orc, Hearthbloods, Catfolk]));
    public static Accessory StackedGlassBangles => Make("stackedGlassBangles", "Stacked glass bangles", Bracelet, By(Female, [SaltroadFolk, Rainkeepers], married: true));
    public static Accessory BeastHeadBangle => Make("beastHeadBangle", "Beast-head bangle", Bracelet, By(races: [SaltroadFolk, Brinefolk], from: Rich));
    public static Accessory SerpentArmlet => Make("serpentArmlet", "Serpent armlet", Bracelet, By(Female, [SaltroadFolk], from: Comfortable));
    public static Accessory OpenBrassBangle => Make("openBrassBangle", "Open brass bangle", Bracelet, By(races: [Sunlanders, Noonfolk, Catfolk]));
    public static Accessory GoldSignetRing => Make("goldSignetRing", "Gold signet ring", Ring, By(races: [Midlanders, SaltroadFolk, Rainkeepers, Dwarf, Halfling, Gnome, Brinefolk, Flinchless], from: Rich));
    public static Accessory BronzeSealRing => Make("bronzeSealRing", "Bronze seal ring", Ring, By(races: [Midlanders, Dwarf, Halfling, Gnome, Flinchless], from: Common, to: Comfortable));
    public static Accessory ClaspedHandsRing => Make("claspedHandsRing", "Clasped-hands ring", Ring, By(races: [Midlanders, Halfling, Flinchless], married: true));
    public static Accessory CabochonStoneRing => Make("cabochonStoneRing", "Cabochon stone ring", Ring, By(races: [Midlanders, Dwarf, Halfling, Gnome, Lanternkin, Bitterbloods], from: Rich));
    public static Accessory ScarabSwivelRing => Make("scarabSwivelRing", "Scarab swivel ring", Ring, By(races: [SaltroadFolk], from: Common));
    public static Accessory ArchersThumbRing => Make("archersThumbRing", "Archer's thumb ring", Ring, By(races: [GrassRiders, CanalFolk]));
    public static Accessory BowFibula => Make("bowFibula", "Bow fibula", Brooch, By(races: [Midlanders], to: Comfortable));
    public static Accessory RingBrooch => Make("ringBrooch", "Ring brooch", Brooch, By(races: [Midlanders, Halfling, Flinchless]));
    public static Accessory PenannularCloakBrooch => Make("penannularCloakBrooch", "Penannular cloak brooch", Brooch, By(Male, [Northmen, Widegaze], from: Common));
    public static Accessory GarnetDiscBrooch => Make("garnetDiscBrooch", "Garnet disc brooch", Brooch, By(Female, [Midlanders, Widegaze], from: Comfortable));
    public static Accessory PilgrimBadge => Make("pilgrimBadge", "Pilgrim badge", Brooch, By(races: [Midlanders], to: Common));
    public static Accessory ChainedTriangleBrooches => Make("chainedTriangleBrooches", "Chained triangle brooches", Brooch, By(Female, [SaltroadFolk], married: true));
    public static Accessory GoldStagPlaque => Make("goldStagPlaque", "Gold stag plaque", Brooch, By(races: [GrassRiders], from: Rich));
    public static Accessory PlainBrowCirclet => Make("plainBrowCirclet", "Plain brow circlet", Crown, By(races: [Midlanders, Elf], from: Comfortable));
    public static Accessory WhiteClothDiadem => Make("whiteClothDiadem", "White cloth diadem", Crown, By(Male, [SaltroadFolk], from: Rich, vocations: [VocationId.Noble]));
    public static Accessory OakLeafWreath => Make("oakLeafWreath", "Oak-leaf wreath", Crown, By(Male, [Midlanders], vocations: [VocationId.Soldier, VocationId.Guard]));
    public static Accessory BeadedFringeCrown => Make("beadedFringeCrown", "Beaded fringe crown", Crown, By(Male, [Sunlanders], from: Rich, vocations: [VocationId.Noble]));
    public static Accessory PhoenixCrown => Make("phoenixCrown", "Phoenix crown", Crown, By(Female, [CanalFolk], from: Rich));
    public static Accessory GoldNoseRing => Make("goldNoseRing", "Gold nose ring", BodyJewellery, By(Female, [SaltroadFolk, Rainkeepers], from: Comfortable, married: true));
    public static Accessory BelledAnklets => Make("belledAnklets", "Belled anklets", BodyJewellery, By(Female, [SaltroadFolk, Rainkeepers]));
    public static Accessory JadeBeltPendant => Make("jadeBeltPendant", "Jade belt pendant", BodyJewellery, By(races: [CanalFolk], from: Comfortable));
    public static Accessory ForeheadPendant => Make("foreheadPendant", "Forehead pendant", HairJewellery, By(Female, [Rainkeepers], from: Comfortable, married: true));
    public static Accessory CarvedHairComb => Make("carvedHairComb", "Carved hair comb", HairJewellery, By(Female, [CanalFolk]));
    public static Accessory TempleRings => Make("templeRings", "Temple rings", HairJewellery, By(Female, [Midlanders]));
    public static Accessory BloodLampVial => Make("bloodLampVial", "Blood-lamp vial", Necklace, By(races: [Lanternkin], married: true));
    public static Accessory SignalMirrorDisc => Make("signalMirrorDisc", "Signal mirror disc", Necklace, By(races: [Widegaze]));
    public static Accessory ScentedWristCord => Make("scentedWristCord", "Scented wrist cord", Bracelet, By(races: [Stillfaces]));
    public static Accessory GroovedRelayRing => Make("groovedRelayRing", "Grooved relay ring", Ring, By(races: [Swiftborn], fromAge: 7));
    public static Accessory ShapedSaltCrust => Make("shapedSaltCrust", "Shaped salt crust", BodyJewellery, By(races: [Brinefolk]));
    public static Accessory BandedTusks => Make("bandedTusks", "Banded tusks", BodyJewellery, By(races: [Orc]));
    public static Accessory ShellBraidBeads => Make("shellBraidBeads", "Shell braid beads", HairJewellery, By(races: [Shoalfolk]));

    public WornBy WornBy { get; init; } = new();

    public string Description { get; init; } = DefaultTexts.Missing;

    public string Lore { get; init; } = DefaultTexts.Missing;

    private static Accessory Make(string id, string name, AccessoryKind kind, WornBy wornBy)
    {
        var (description, lore) = DefaultTexts.Of(DefaultTexts.Accessories, id);
        return new(id, name, kind) { WornBy = wornBy, Description = description, Lore = lore };
    }
}

internal static class Worn
{
    internal static readonly RaceId[] Midland = [Midlanders, Flinchless, Stillfaces, Amberbloods];

    internal static readonly RaceId[] Trades = [Northmen, Midlanders, Flinchless, Stillfaces, Amberbloods, Swiftborn];

    internal static readonly RaceId[] PlainHair = [Amberbloods, Brinefolk, Duskreaders, Flinchless, Lanternkin, Stillfaces, Catfolk];

    internal static readonly RaceId[] Ragged =
    [
        Northmen, Midlanders, SaltroadFolk, Sunlanders, GrassRiders, Rainkeepers, CanalFolk,
        Halfling, Gnome, Orc, Amberbloods, Swiftborn, Flinchless, Stillfaces, Catfolk,
    ];

    internal static WornBy By(
        Sex? sex = null, RaceId[]? races = null, WealthLevel from = Destitute, WealthLevel to = Rich,
        VocationId[]? vocations = null, int? fromAge = null, int? toAge = null, bool? married = null) => new()
        {
            Sex = sex,
            Races = races ?? [],
            LowestWealth = from,
            HighestWealth = to,
            Vocations = vocations ?? [],
            LowestAge = fromAge,
            HighestAge = toAge,
            Married = married,
        };
}
