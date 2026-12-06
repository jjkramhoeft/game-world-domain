namespace JJK.GW.Model;

public sealed record HairColour(
    string Id,
    string Name,
    string? Greying,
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

    public static HairColour Black => new(
        "black", "Black",
        Greying: "greyingDark",
        Description: "jet black hair with a faint blue sheen");
    public static HairColour SoftBlack => new(
        "softBlack", "Soft black",
        Greying: "greyingDark",
        Description: "off-black hair that shows dark brown in sunlight");
    public static HairColour DarkBrown => new(
        "darkBrown", "Dark brown",
        Greying: "greyingDark",
        Description: "dark brown hair");
    public static HairColour Chestnut => new(
        "chestnut", "Chestnut",
        Greying: "greyingDark",
        Description: "chestnut brown hair with a reddish cast");
    public static HairColour LightBrown => new(
        "lightBrown", "Light brown",
        Greying: "greyingDark",
        Description: "light ash-brown hair");
    public static HairColour Sandy => new(
        "sandy", "Sandy",
        Greying: "greyingFair",
        Description: "sandy dark-blond hair");
    public static HairColour GoldenBlond => new(
        "goldenBlond", "Golden blond",
        Greying: "greyingFair",
        Description: "golden blond hair");
    public static HairColour Flaxen => new(
        "flaxen", "Flaxen",
        Greying: "greyingFair",
        Description: "pale flaxen blond hair, the colour of dry straw");
    public static HairColour CopperRed => new(
        "copperRed", "Copper red",
        Greying: "greyingFair",
        Description: "bright copper-red hair");
    public static HairColour Auburn => new(
        "auburn", "Auburn",
        Greying: "greyingFair",
        Description: "dark auburn hair, red-brown");
    public static HairColour GreyingDark => new(
        "greyingDark", "Greying dark",
        Greying: "ironGrey",
        Description: "dark hair streaked with grey at the temples and through the length");
    public static HairColour GreyingFair => new(
        "greyingFair", "Greying fair",
        Greying: "white",
        Description: "faded blond or red hair turning ash-white at the temples");
    public static HairColour IronGrey => new(
        "ironGrey", "Iron grey",
        Greying: "white",
        Description: "fully iron-grey hair");
    public static HairColour White => new(
        "white", "White",
        Greying: null,
        Description: "thin white hair of old age");
    public static HairColour SilverWhite => new(
        "silverWhite", "Silver-white",
        Greying: null,
        Description: "smooth, shining silver-white hair on a young face");
    public static HairColour AshGrey => new(
        "ashGrey", "Ash grey",
        Greying: null,
        Description: "pale ash-grey hair, even in colour from root to tip, on a young face");
    public static HairColour SnowWhite => new(
        "snowWhite", "Snow white",
        Greying: null,
        Description: "dense pure white hair with no yellow in it, on an unlined face");
    public static HairColour DarkRed => new(
        "darkRed", "Dark red",
        Greying: "greyingDark",
        Description: "deep dark red hair, near black in shadow and wine-red in the light");
    public static HairColour BarkBrown => new(
        "barkBrown", "Bark brown",
        Greying: "greyingDark",
        Description: "dull grey-brown hair, the colour of tree bark");
    public static HairColour SaltPale => new(
        "saltPale", "Salt pale",
        Greying: null,
        Description: "pale, stiff hair bleached almost white, with a dull straw cast");
    public static HairColour RingedDarkAndPale => new(
        "ringedDarkAndPale", "Ringed dark and pale",
        Greying: null,
        Description: "long hair banded along its whole length in rings of dark brown and pale blond, each ring a hand's width");
    public static HairColour BrindledBrownGrey => new(
        "brindledBrownGrey", "Brindled brown-grey",
        Greying: null,
        Description: "thick hair streaked unevenly in brown and grey");
    public static HairColour PatchedTwoColour => new(
        "patchedTwoColour", "Patched two-colour",
        Greying: null,
        Description: "hair of two colours, black broken by uneven patches and streaks of ginger");
}
