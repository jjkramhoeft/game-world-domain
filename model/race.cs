using System.Text.Json.Serialization;

namespace JJK.GW.Model;

public enum RaceId
{
    Northmen,
    Midlanders,
    SaltroadFolk,
    Sunlanders,
    GrassRiders,
    Rainkeepers,
    CanalFolk,
    Elf,
    Dwarf,
    Halfling,
    Gnome,
    Orc,
    Hoarkin,
    Hearthbloods,
    Widegaze,
    Amberbloods,
    Brinefolk,
    Duskreaders,
    Noonfolk,
    Boughwalkers,
    Shoalfolk,
    Swiftborn,
    Flinchless,
    Lanternkin,
    Stillfaces,
    Twofold,
    Bitterbloods,
    Catfolk,
}

public sealed record HeightFactorPoint(
    double HeightM,
    double Factor);

public sealed record Race(
    RaceId Id,
    string Name,
    IReadOnlyDictionary<Biome, double> BiomeFrequency)
{
    public static IReadOnlyList<Race> All { get; } =
    [
        Northmen,
        Midlanders,
        SaltroadFolk,
        Sunlanders,
        GrassRiders,
        Rainkeepers,
        CanalFolk,
        Elf,
        Dwarf,
        Halfling,
        Gnome,
        Orc,
        Hoarkin,
        Hearthbloods,
        Widegaze,
        Amberbloods,
        Brinefolk,
        Duskreaders,
        Noonfolk,
        Boughwalkers,
        Shoalfolk,
        Swiftborn,
        Flinchless,
        Lanternkin,
        Stillfaces,
        Twofold,
        Bitterbloods,
        Catfolk,
    ];

    public static Race Northmen => R(RaceId.Northmen, "Northmen") with
    {
        Human = true,
        AppreciatedRaces = [RaceId.Dwarf, RaceId.Hoarkin, RaceId.Widegaze],
        HatedRaces = [RaceId.Elf, RaceId.Hearthbloods],
        FavouriteColours = ["red", "blue", "silver"],
        SkinColours = ["fairNeutral", "ruddyFair", "veryFairCool"],
        EyeColours = ["blue", "grey", "green"],
        HairColours = ["flaxen", "goldenBlond", "sandy", "lightBrown", "copperRed", "auburn"],
    };

    public static Race Midlanders => R(RaceId.Midlanders, "Midlanders") with
    {
        Human = true,
        AppreciatedRaces = [RaceId.Halfling, RaceId.Dwarf, RaceId.Gnome, RaceId.Flinchless, RaceId.Catfolk],
        HatedRaces = [RaceId.Northmen, RaceId.GrassRiders, RaceId.Elf],
        FavouriteColours = ["blue", "red", "gold", "green"],
        SkinColours = ["fairNeutral", "lightBeigeWarm", "ruddyFair", "olive", "veryFairCool"],
        EyeColours = ["earthBrown", "clearBrown", "blue", "grey", "hazelGreen", "green", "amber", "jet"],
        HairColours = ["darkBrown", "lightBrown", "chestnut", "sandy", "black", "goldenBlond", "softBlack", "auburn", "copperRed", "flaxen"],
    };

    public static Race SaltroadFolk => R(RaceId.SaltroadFolk, "Saltroad folk") with
    {
        Human = true,
        AppreciatedRaces = [RaceId.Sunlanders, RaceId.Duskreaders, RaceId.Lanternkin, RaceId.Noonfolk, RaceId.Catfolk],
        HatedRaces = [RaceId.GrassRiders, RaceId.Orc],
        FavouriteColours = ["indigo", "white", "ochre"],
        SkinColours = ["redBrown", "lightBrownGolden", "deepRedBrown"],
        EyeColours = ["earthBrown", "green", "amber"],
        HairColours = ["black", "softBlack", "darkBrown"],
    };

    public static Race Sunlanders => R(RaceId.Sunlanders, "Sunlanders") with
    {
        Human = true,
        AppreciatedRaces = [RaceId.SaltroadFolk, RaceId.Noonfolk, RaceId.Boughwalkers, RaceId.Twofold, RaceId.Catfolk],
        HatedRaces = [RaceId.Orc, RaceId.Brinefolk],
        FavouriteColours = ["indigo", "gold", "red", "orange"],
        SkinColours = ["darkBrownWarm", "deepBrownCool"],
        EyeColours = ["earthBrown", "jet"],
        HairColours = ["black"],
    };

    public static Race GrassRiders => R(RaceId.GrassRiders, "Grass riders") with
    {
        Human = true,
        AppreciatedRaces = [RaceId.Widegaze, RaceId.Brinefolk],
        HatedRaces = [RaceId.Orc, RaceId.CanalFolk, RaceId.SaltroadFolk],
        FavouriteColours = ["skyBlue", "red", "gold"],
        SkinColours = ["weatheredBronze", "goldenTan"],
        EyeColours = ["earthBrown", "jet"],
        HairColours = ["black"],
    };

    public static Race Rainkeepers => R(RaceId.Rainkeepers, "Rainkeepers") with
    {
        Human = true,
        AppreciatedRaces = [RaceId.Boughwalkers, RaceId.SaltroadFolk, RaceId.Shoalfolk, RaceId.Catfolk],
        HatedRaces = [RaceId.CanalFolk, RaceId.Twofold],
        FavouriteColours = ["saffron", "crimson", "green", "rose"],
        SkinColours = ["mediumBrownNeutral", "lightBrownGolden", "darkBrownWarm"],
        EyeColours = ["earthBrown", "jet"],
        HairColours = ["black", "softBlack"],
    };

    public static Race CanalFolk => R(RaceId.CanalFolk, "Canal folk") with
    {
        Human = true,
        AppreciatedRaces = [RaceId.Lanternkin, RaceId.Gnome, RaceId.Dwarf, RaceId.Catfolk],
        HatedRaces = [RaceId.GrassRiders, RaceId.Elf, RaceId.Shoalfolk],
        FavouriteColours = ["red", "yellow", "teal"],
        SkinColours = ["goldenTan", "lightBeigeWarm"],
        EyeColours = ["earthBrown", "jet"],
        HairColours = ["black"],
    };

    public static Race Elf => R(RaceId.Elf, "Elves") with
    {
        NameStyle = NameStyle.Exotic,
        HeightModifier = OnlyBelow(200),
        AppreciatedRaces = [RaceId.Halfling, RaceId.Swiftborn, RaceId.Amberbloods],
        HatedRaces = [RaceId.Midlanders, RaceId.CanalFolk, RaceId.Dwarf],
        FavouriteColours = ["forestGreen", "grey", "brown", "silver"],
        SkinColours = ["fairNeutral", "veryFairCool", "mediumBrownNeutral", "darkBrownWarm"],
        EyeColours = ["green", "gold", "grey"],
        HairColours = ["darkBrown", "chestnut", "silverWhite", "black"],
    };

    public static Race Dwarf => R(RaceId.Dwarf, "Dwarves") with
    {
        HeightModifier = OnlyFrom(200),
        AppreciatedRaces = [RaceId.Gnome, RaceId.Hearthbloods, RaceId.Northmen, RaceId.Midlanders],
        HatedRaces = [RaceId.Orc, RaceId.Elf, RaceId.Amberbloods],
        FavouriteColours = ["gold", "russet", "black"],
        SkinColours = ["seamedRuddy", "seamedBrown"],
        EyeColours = ["earthBrown", "clearBrown", "grey"],
        HairColours = ["darkBrown", "black", "auburn", "copperRed", "chestnut"],
    };

    public static Race Halfling => R(RaceId.Halfling, "Halflings") with
    {
        AppreciatedRaces = [RaceId.Midlanders, RaceId.Elf, RaceId.Gnome, RaceId.Swiftborn, RaceId.Catfolk],
        HatedRaces = [RaceId.Orc, RaceId.GrassRiders],
        FavouriteColours = ["yellow", "green", "red"],
        SkinColours = ["fairNeutral", "ruddyFair", "lightBeigeWarm"],
        EyeColours = ["clearBrown", "hazelGreen", "blue"],
        HairColours = ["darkBrown", "lightBrown", "sandy"],
    };

    public static Race Gnome => R(RaceId.Gnome, "Gnomes") with
    {
        AppreciatedRaces = [RaceId.Dwarf, RaceId.Halfling, RaceId.Lanternkin, RaceId.Swiftborn],
        HatedRaces = [RaceId.Orc],
        FavouriteColours = ["purple", "gold", "teal"],
        SkinColours = ["fairNeutral", "lightBeigeWarm"],
        EyeColours = ["grey", "clearBrown"],
        HairColours = ["snowWhite"],
    };

    public static Race Orc => R(RaceId.Orc, "Orcs") with
    {
        NameStyle = NameStyle.Dark,
        AppreciatedRaces = [RaceId.Widegaze, RaceId.Sunlanders, RaceId.Flinchless],
        HatedRaces = [RaceId.Dwarf, RaceId.Catfolk, RaceId.GrassRiders],
        FavouriteColours = ["black", "crimson", "tan"],
        SkinColours = ["greyGreen", "deepOlive", "dunBrown"],
        EyeColours = ["yellow", "rustBrown"],
        HairColours = ["black"],
    };

    public static Race Hoarkin => R(RaceId.Hoarkin, "Hoarkin") with
    {
        AppreciatedRaces = [RaceId.Northmen],
        HatedRaces = [RaceId.Hearthbloods],
        FavouriteColours = ["white", "skyBlue", "grey"],
        SkinColours = ["frostPale"],
        EyeColours = ["rimmedPaleGrey"],
        HairColours = ["snowWhite", "ashGrey"],
    };

    public static Race Hearthbloods => R(RaceId.Hearthbloods, "Hearthbloods") with
    {
        NameStyle = NameStyle.Dark,
        HeightModifier = [new(100, 0.5), new(400, 1)],
        AppreciatedRaces = [RaceId.Dwarf, RaceId.Northmen, RaceId.Midlanders],
        HatedRaces = [RaceId.Hoarkin],
        FavouriteColours = ["orange", "red", "black"],
        SkinColours = ["flushedCopper"],
        EyeColours = ["emberDark"],
        HairColours = ["black", "darkRed"],
    };

    public static Race Widegaze => R(RaceId.Widegaze, "Widegaze") with
    {
        NameStyle = NameStyle.Dark,
        HeightModifier = [new(300, 1), new(500, 0)],
        AppreciatedRaces = [RaceId.GrassRiders, RaceId.Orc, RaceId.Northmen],
        HatedRaces = [RaceId.Catfolk],
        FavouriteColours = ["gold", "tan", "black"],
        SkinColours = ["tawny"],
        EyeColours = ["barPupilGold"],
        HairColours = ["sandy", "lightBrown", "darkBrown"],
    };

    public static Race Amberbloods => R(RaceId.Amberbloods, "Amberbloods") with
    {
        NameStyle = NameStyle.Exotic,
        AppreciatedRaces = [RaceId.Elf, RaceId.Stillfaces],
        HatedRaces = [RaceId.Dwarf, RaceId.Midlanders, RaceId.Hearthbloods],
        FavouriteColours = ["ochre", "forestGreen", "brown"],
        SkinColours = ["resinFreckledGold"],
        EyeColours = ["beadAmber"],
        HairColours = ["chestnut", "copperRed", "barkBrown"],
    };

    public static Race Brinefolk => R(RaceId.Brinefolk, "Brinefolk") with
    {
        NameStyle = NameStyle.Dark,
        AppreciatedRaces = [RaceId.SaltroadFolk, RaceId.GrassRiders, RaceId.Shoalfolk],
        HatedRaces = [RaceId.CanalFolk],
        FavouriteColours = ["white", "rose", "russet"],
        SkinColours = ["shellGreyWhite"],
        EyeColours = ["veryLightGrey", "veryLightGreen"],
        HairColours = ["saltPale"],
    };

    public static Race Duskreaders => R(RaceId.Duskreaders, "Duskreaders") with
    {
        NameStyle = NameStyle.Dark,
        AppreciatedRaces = [RaceId.Noonfolk, RaceId.SaltroadFolk],
        HatedRaces = [RaceId.Midlanders, RaceId.Catfolk],
        FavouriteColours = ["black", "grey", "indigo"],
        SkinColours = ["deepBrownGrey"],
        EyeColours = ["allBlack"],
        HairColours = ["black"],
    };

    public static Race Noonfolk => R(RaceId.Noonfolk, "Noonfolk") with
    {
        NameStyle = NameStyle.Exotic,
        AppreciatedRaces = [RaceId.Duskreaders, RaceId.Sunlanders, RaceId.Catfolk, RaceId.Swiftborn, RaceId.Flinchless],
        HatedRaces = [RaceId.Midlanders, RaceId.Northmen],
        FavouriteColours = ["yellow", "olive", "cream"],
        SkinColours = ["copperBrownGreenVeined", "deepOliveGreenVeined"],
        EyeColours = ["green", "gold"],
        HairColours = [],
    };

    public static Race Boughwalkers => R(RaceId.Boughwalkers, "Boughwalkers") with
    {
        NameStyle = NameStyle.Exotic,
        AppreciatedRaces = [RaceId.Rainkeepers, RaceId.Sunlanders, RaceId.Shoalfolk],
        HatedRaces = [RaceId.Bitterbloods],
        FavouriteColours = ["brown", "white", "purple"],
        SkinColours = ["darkBrownWarm", "deepRedBrown"],
        EyeColours = ["hazelGreen"],
        HairColours = ["black"],
    };

    public static Race Shoalfolk => R(RaceId.Shoalfolk, "Shoalfolk") with
    {
        NameStyle = NameStyle.Exotic,
        HeightModifier = [new(20, 1), new(80, 0)],
        AppreciatedRaces = [RaceId.Boughwalkers, RaceId.Brinefolk, RaceId.Northmen],
        HatedRaces = [RaceId.CanalFolk, RaceId.Bitterbloods],
        FavouriteColours = ["teal", "cream", "rose"],
        SkinColours = ["greyCastBrown", "greenCastBrown"],
        EyeColours = ["earthBrown", "jet"],
        HairColours = ["black"],
    };

    public static Race Swiftborn => R(RaceId.Swiftborn, "Swiftborn") with
    {
        AppreciatedRaces = [RaceId.Elf, RaceId.Gnome, RaceId.Halfling, RaceId.Noonfolk, RaceId.Flinchless, RaceId.Bitterbloods],
        HatedRaces = [RaceId.Midlanders],
        FavouriteColours = ["purple", "olive", "orange"],
        SkinColours = ["olive", "mediumBrownNeutral", "deepOlive"],
        EyeColours = ["earthBrown", "clearBrown", "hazelGreen"],
        HairColours = ["ringedDarkAndPale"],
    };

    public static Race Flinchless => R(RaceId.Flinchless, "Flinchless") with
    {
        AppreciatedRaces = [RaceId.Midlanders, RaceId.Noonfolk, RaceId.Swiftborn, RaceId.Bitterbloods],
        HatedRaces = [RaceId.Orc],
        FavouriteColours = ["silver", "white", "crimson"],
        SkinColours = ["fairNeutral", "lightBeigeWarm", "olive", "lightBrownGolden", "mediumBrownNeutral", "veryFairCool", "ruddyFair", "goldenTan", "weatheredBronze", "redBrown", "darkBrownWarm", "deepBrownCool"],
        EyeColours = ["silverGrey"],
        HairColours = ["darkBrown", "black", "lightBrown", "chestnut", "softBlack", "sandy", "goldenBlond", "flaxen", "copperRed", "auburn"],
    };

    public static Race Lanternkin => R(RaceId.Lanternkin, "Lanternkin") with
    {
        AppreciatedRaces = [RaceId.Gnome, RaceId.CanalFolk, RaceId.SaltroadFolk],
        HatedRaces = [RaceId.Midlanders],
        FavouriteColours = ["teal", "silver", "black"],
        SkinColours = ["clearPale"],
        EyeColours = ["lightGreyBlue"],
        HairColours = ["ashGrey"],
    };

    public static Race Stillfaces => R(RaceId.Stillfaces, "Stillfaces") with
    {
        NameStyle = NameStyle.Exotic,
        AppreciatedRaces = [RaceId.Amberbloods, RaceId.Catfolk],
        HatedRaces = [RaceId.Bitterbloods],
        FavouriteColours = ["grey", "brown", "olive"],
        SkinColours = ["tawnyGrey"],
        EyeColours = ["earthBrown", "jet"],
        HairColours = ["brindledBrownGrey"],
    };

    public static Race Twofold => R(RaceId.Twofold, "Twofold") with
    {
        NameStyle = NameStyle.Exotic,
        AppreciatedRaces = [RaceId.Sunlanders, RaceId.Rainkeepers],
        HatedRaces = [RaceId.CanalFolk],
        FavouriteColours = ["saffron", "indigo", "gold"],
        SkinColours = ["mediumBrownNeutral", "darkBrownWarm"],
        EyeColours = ["earthBrown", "jet"],
        HairColours = ["black"],
    };

    public static Race Bitterbloods => R(RaceId.Bitterbloods, "Bitterbloods") with
    {
        NameStyle = NameStyle.Dark,
        AppreciatedRaces = [RaceId.Noonfolk, RaceId.Swiftborn, RaceId.Flinchless],
        HatedRaces = [RaceId.Stillfaces],
        FavouriteColours = ["skyBlue", "yellow", "orange"],
        SkinColours = ["oliveBrownBrightPatched"],
        EyeColours = ["yellowRingedDark"],
        HairColours = ["black"],
    };

    public static Race Catfolk => R(RaceId.Catfolk, "Catfolk") with
    {
        NameStyle = NameStyle.Exotic,
        AppreciatedRaces = [RaceId.Halfling, RaceId.Noonfolk, RaceId.Sunlanders, RaceId.Stillfaces, RaceId.Midlanders],
        HatedRaces = [RaceId.Orc, RaceId.Duskreaders],
        FavouriteColours = ["tan", "russet", "cream", "gold"],
        SkinColours = ["lightBeigeWarm", "tawny", "fairNeutral", "redBrown", "lightBrownGolden", "darkBrownWarm", "smokeGrey", "deepBrownCool"],
        EyeColours = ["slitPupilAmber", "slitPupilGold", "slitPupilGreen", "slitPupilCopper", "slitPupilPaleBlue", "oddSlitPupilEyes"],
        HairColours = ["black", "darkBrown", "sandy", "copperRed", "patchedTwoColour", "ashGrey", "snowWhite"],
    };

#pragma warning disable CS8524

    private static Dictionary<Biome, double> Habitat(RaceId id) => id switch
    {
        RaceId.Northmen => Weights(3, /*       */ 1, 2, 1, 3, 0, 1, 0, 3, 1, 2, 0, 0, 0, 0, 0, 0, 0),
        RaceId.Midlanders => Weights(5, /*     */ 0, 0, 1, 1, 0, 3, 2, 2, 3, 2, 0, 0, 0, 0, 0, 0, 0),
        RaceId.SaltroadFolk => Weights(3, /*   */ 0, 0, 0, 0, 2, 1, 2, 0, 0, 0, 3, 3, 2, 1, 0, 0, 0),
        RaceId.Sunlanders => Weights(4, /*     */ 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 2, 3, 3, 2, 1, 0),
        RaceId.GrassRiders => Weights(3, /*    */ 0, 1, 3, 1, 2, 3, 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0),
        RaceId.Rainkeepers => Weights(4, /*    */ 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 1, 2, 3, 2, 2, 0),
        RaceId.CanalFolk => Weights(5, /*      */ 0, 0, 1, 0, 0, 2, 1, 2, 3, 3, 0, 0, 0, 2, 1, 1, 0),
        RaceId.Elf => Weights(2, /*            */ 0, 0, 0, 2, 0, 1, 1, 3, 3, 3, 0, 0, 0, 1, 2, 0, 0),
        RaceId.Dwarf => Weights(2.3, /*        */ 1, 2, 1, 2, 1, 1, 1, 2, 1, 1, 0, 0, 0, 0, 0, 0, 3),
        RaceId.Halfling => Weights(2, /*       */ 0, 0, 1, 1, 0, 3, 3, 2, 2, 1, 0, 0, 1, 1, 1, 0, 0),
        RaceId.Gnome => Weights(1, /*          */ 0, 1, 1, 2, 1, 1, 2, 2, 3, 1, 0, 1, 1, 1, 0, 0, 0),
        RaceId.Orc => Weights(2, /*            */ 0, 1, 3, 1, 2, 2, 2, 1, 1, 1, 2, 2, 2, 1, 0, 0, 0),
        RaceId.Hoarkin => Weights(1, /*        */ 3, 2, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0),
        RaceId.Hearthbloods => Weights(0.5, /* */ 2, 3, 1, 2, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0),
        RaceId.Widegaze => Weights(1, /*       */ 0, 0, 3, 0, 1, 3, 0, 0, 0, 0, 0, 1, 2, 0, 0, 0, 0),
        RaceId.Amberbloods => Weights(1, /*    */ 0, 0, 0, 3, 0, 0, 0, 3, 2, 2, 0, 0, 0, 0, 0, 0, 0),
        RaceId.Brinefolk => Weights(1, /*      */ 0, 0, 1, 0, 3, 0, 0, 0, 0, 0, 2, 1, 0, 0, 0, 1, 0),
        RaceId.Duskreaders => Weights(1, /*    */ 0, 0, 0, 0, 2, 0, 0, 0, 0, 0, 3, 2, 1, 0, 0, 0, 0),
        RaceId.Noonfolk => Weights(1, /*       */ 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 2, 3, 3, 1, 0, 0, 0),
        RaceId.Boughwalkers => Weights(1, /*   */ 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 2, 3, 1, 0),
        RaceId.Shoalfolk => Weights(1, /*      */ 0, 0, 0, 1, 0, 0, 1, 0, 0, 2, 0, 0, 0, 1, 1, 3, 0),
        RaceId.Swiftborn => Weights(1, /*      */ 0, 0, 0, 0, 0, 2, 3, 1, 2, 0, 0, 1, 1, 0, 0, 0, 0),
        RaceId.Flinchless => Weights(0.5, /*   */ 0, 0, 1, 0, 0, 2, 2, 1, 2, 0, 0, 0, 1, 0, 0, 0, 0),
        RaceId.Lanternkin => Weights(0.5, /*   */ 0, 0, 0, 0, 0, 1, 1, 1, 1, 2, 0, 0, 1, 2, 2, 1, 0),
        RaceId.Stillfaces => Weights(1, /*     */ 0, 0, 0, 2, 0, 0, 1, 3, 2, 1, 0, 0, 0, 0, 0, 0, 0),
        RaceId.Twofold => Weights(1, /*        */ 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 2, 3, 2, 1, 0),
        RaceId.Bitterbloods => Weights(0.5, /* */ 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 1, 3, 3, 0),
        RaceId.Catfolk => Weights(1, /*        */ 0, 0, 1, 0, 1, 2, 1, 1, 1, 1, 2, 2, 3, 2, 2, 1, 0),
    };

    private static PerFactionType<double> Leaning(RaceId id) => id switch
    {
        RaceId.Northmen => /*     */ new(2, 1, 2, 1, 1, 3),
        RaceId.Midlanders => /*   */ new(3, 1, 2, 2, 1, 2),
        RaceId.SaltroadFolk => /* */ new(2, 2, 3, 2, 1, 1),
        RaceId.Sunlanders => /*   */ new(3, 2, 2, 2, 1, 2),
        RaceId.GrassRiders => /*  */ new(2, 3, 1, 1, 1, 0),
        RaceId.Rainkeepers => /*  */ new(2, 1, 2, 3, 1, 2),
        RaceId.CanalFolk => /*    */ new(2, 1, 3, 1, 1, 1),
        RaceId.Elf => /*          */ new(2, 3, 1, 1, 2, 1),
        RaceId.Dwarf => /*        */ new(1, 3, 3, 1, 1, 1),
        RaceId.Halfling => /*     */ new(2, 1, 1, 1, 0, 3),
        RaceId.Gnome => /*        */ new(1, 1, 3, 1, 2, 2),
        RaceId.Orc => /*          */ new(1, 3, 2, 1, 1, 0),
        RaceId.Hoarkin => /*      */ new(1, 2, 2, 1, 1, 3),
        RaceId.Hearthbloods => /* */ new(2, 2, 1, 1, 1, 2),
        RaceId.Widegaze => /*     */ new(1, 2, 2, 1, 2, 2),
        RaceId.Amberbloods => /*  */ new(1, 2, 2, 2, 1, 2),
        RaceId.Brinefolk => /*    */ new(1, 1, 3, 2, 1, 2),
        RaceId.Duskreaders => /*  */ new(2, 1, 2, 1, 2, 2),
        RaceId.Noonfolk => /*     */ new(0, 1, 2, 2, 1, 3),
        RaceId.Boughwalkers => /* */ new(2, 2, 2, 1, 1, 2),
        RaceId.Shoalfolk => /*    */ new(1, 1, 2, 1, 1, 3),
        RaceId.Swiftborn => /*    */ new(0, 1, 2, 1, 1, 3),
        RaceId.Flinchless => /*   */ new(1, 1, 3, 1, 1, 1),
        RaceId.Lanternkin => /*   */ new(1, 1, 3, 1, 2, 1),
        RaceId.Stillfaces => /*   */ new(1, 2, 2, 1, 2, 1),
        RaceId.Twofold => /*      */ new(3, 1, 1, 2, 1, 1),
        RaceId.Bitterbloods => /* */ new(1, 2, 3, 1, 2, 2),
        RaceId.Catfolk => /*      */ new(1, 2, 2, 2, 1, 1),
    };

#pragma warning restore CS8524

    private static Race R(RaceId id, string name) => new(id, name, Habitat(id))
    {
        FactionLeaning = Leaning(id),
        Description = DefaultTexts.Of(DefaultTexts.Races, id).Description,
        Lore = DefaultTexts.Of(DefaultTexts.Races, id).Lore,
    };

    private static Dictionary<Biome, double> Weights(double common, params ReadOnlySpan<int> habitat)
    {
        var biomes = Enum.GetValues<Biome>();
        if (habitat.Length != biomes.Length)
            throw new ArgumentException($"A race needs one habitat weight per biome: {biomes.Length}, not {habitat.Length}.", nameof(habitat));
        var frequency = new Dictionary<Biome, double>();
        for (var k = 0; k < biomes.Length; k++)
        {
            if (habitat[k] != 0) frequency[biomes[k]] = Math.Round(common * habitat[k], 10);
        }
        return frequency;
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Human { get; init; }

    public NameStyle NameStyle { get; init; } = NameStyle.Common;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<HeightFactorPoint>? HeightModifier { get; init; }

    public PerFactionType<double> FactionLeaning { get; init; } = new(1, 1, 1, 1, 1, 1);

    public IReadOnlyList<RaceId> AppreciatedRaces { get; init; } = [];

    public IReadOnlyList<RaceId> HatedRaces { get; init; } = [];

    public IReadOnlyList<string> FavouriteColours { get; init; } = [];

    public IReadOnlyList<string> SkinColours { get; init; } = [];

    public IReadOnlyList<string> EyeColours { get; init; } = [];

    public IReadOnlyList<string> HairColours { get; init; } = [];

    public string Description { get; init; } = DefaultTexts.Missing;

    public string Lore { get; init; } = DefaultTexts.Missing;

    public double FrequencyIn(Biome biome) => BiomeFrequency.GetValueOrDefault(biome);

    public static IReadOnlyList<HeightFactorPoint> OnlyFrom(double heightM) => [new(heightM, 0), new(heightM, 1)];

    public static IReadOnlyList<HeightFactorPoint> OnlyBelow(double heightM) => [new(heightM, 1), new(heightM, 0)];
}
