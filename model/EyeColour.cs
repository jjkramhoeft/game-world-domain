namespace JJK.GW.Model;

public sealed record EyeColour(
    string Id,
    string Name,
    string Description)
{
    public static IReadOnlyList<EyeColour> All { get; } =
    [
        Blue,             Grey,            Green,            HazelGreen,        ClearBrown,
        EarthBrown,       Jet,             Amber,            Gold,              Yellow,
        RustBrown,        RimmedPaleGrey,  EmberDark,        BarPupilGold,
        BeadAmber,        VeryLightGrey,   VeryLightGreen,   AllBlack,
        SilverGrey,       LightGreyBlue,   YellowRingedDark, SlitPupilAmber,
        SlitPupilGold,    SlitPupilCopper, SlitPupilGreen,   SlitPupilPaleBlue,
        OddSlitPupilEyes,
    ];

    public static EyeColour Blue => new(
        "blue", "Blue",
        Description: "clear blue eyes");

    public static EyeColour Grey => new(
        "grey", "Grey",
        Description: "clear grey eyes");

    public static EyeColour Green => new(
        "green", "Green",
        Description: "green eyes");

    public static EyeColour HazelGreen => new(
        "hazelGreen", "Hazel-green",
        Description: "hazel-green eyes, green at the rim and brown around the pupil");

    public static EyeColour ClearBrown => new(
        "clearBrown", "Clear brown",
        Description: "clear light brown eyes");

    public static EyeColour EarthBrown => new(
        "earthBrown", "Earth brown",
        Description: "dark brown eyes");

    public static EyeColour Jet => new(
        "jet", "Jet",
        Description: "eyes so dark that iris and pupil read as one black");

    public static EyeColour Amber => new(
        "amber", "Amber",
        Description: "amber eyes, a clear golden brown");

    public static EyeColour Gold => new(
        "gold", "Gold",
        Description: "clear gold eyes");

    public static EyeColour Yellow => new(
        "yellow", "Yellow",
        Description: "small yellow eyes");

    public static EyeColour RustBrown => new(
        "rustBrown", "Rust brown",
        Description: "small red-brown eyes");

    public static EyeColour RimmedPaleGrey => new(
        "rimmedPaleGrey", "Rimmed pale grey",
        Description: "pale grey eyes with a dark rim around the iris");

    public static EyeColour EmberDark => new(
        "emberDark", "Ember dark",
        Description: "dark eyes with a ruddy light in them, like a coal seen through ash");

    public static EyeColour BarPupilGold => new(
        "barPupilGold", "Bar-pupil gold",
        Description: "pale gold eyes whose pupil is a dark horizontal bar, level with the ground");

    public static EyeColour BeadAmber => new(
        "beadAmber", "Bead amber",
        Description: "amber-gold eyes that catch the light like a bead of resin held to the sun");

    public static EyeColour VeryLightGrey => new(
        "veryLightGrey", "Very light grey",
        Description: "very light grey eyes, almost without colour");

    public static EyeColour VeryLightGreen => new(
        "veryLightGreen", "Very light green",
        Description: "very light green eyes, almost without colour");

    public static EyeColour AllBlack => new(
        "allBlack", "All black",
        Description: "large eyes that are wholly black from lid to lid, with no white and no iris, glossy as wet stone");

    public static EyeColour SilverGrey => new(
        "silverGrey", "Silver-grey",
        Description: "pale silver-grey eyes");

    public static EyeColour LightGreyBlue => new(
        "lightGreyBlue", "Light grey-blue",
        Description: "light grey-blue eyes");

    public static EyeColour YellowRingedDark => new(
        "yellowRingedDark", "Yellow-ringed dark",
        Description: "dark eyes with a narrow yellow ring around the iris");

    public static EyeColour SlitPupilAmber => new(
        "slitPupilAmber", "Slit-pupil amber",
        Description: "bright amber eyes whose pupil is a narrow upright slit, like a cat's");

    public static EyeColour SlitPupilGold => new(
        "slitPupilGold", "Slit-pupil gold",
        Description: "bright gold eyes whose pupil is a narrow upright slit, like a cat's");

    public static EyeColour SlitPupilCopper => new(
        "slitPupilCopper", "Slit-pupil copper",
        Description: "bright copper eyes, a red-gold, whose pupil is a narrow upright slit, like a cat's");
        
    public static EyeColour SlitPupilGreen => new(
        "slitPupilGreen", "Slit-pupil green",
        Description: "bright green eyes whose pupil is a narrow upright slit, like a cat's");

    public static EyeColour SlitPupilPaleBlue => new(
        "slitPupilPaleBlue", "Slit-pupil pale blue",
        Description: "bright pale blue eyes whose pupil is a narrow upright slit, like a cat's");

    public static EyeColour OddSlitPupilEyes => new(
        "oddSlitPupilEyes", "Odd slit-pupil eyes",
        Description: "one bright amber eye and one bright pale blue eye, each with a pupil that is a narrow upright slit, like a cat's");
}
