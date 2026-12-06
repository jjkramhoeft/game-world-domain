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

    public static class Ids
    {
        public const string Black = "black";
        public const string SoftBlack = "softBlack";
        public const string DarkBrown = "darkBrown";
        public const string Chestnut = "chestnut";
        public const string LightBrown = "lightBrown";
        public const string Sandy = "sandy";
        public const string GoldenBlond = "goldenBlond";
        public const string Flaxen = "flaxen";
        public const string CopperRed = "copperRed";
        public const string Auburn = "auburn";
        public const string GreyingDark = "greyingDark";
        public const string GreyingFair = "greyingFair";
        public const string IronGrey = "ironGrey";
        public const string White = "white";
        public const string SilverWhite = "silverWhite";
        public const string AshGrey = "ashGrey";
        public const string SnowWhite = "snowWhite";
        public const string DarkRed = "darkRed";
        public const string BarkBrown = "barkBrown";
        public const string SaltPale = "saltPale";
        public const string RingedDarkAndPale = "ringedDarkAndPale";
        public const string BrindledBrownGrey = "brindledBrownGrey";
        public const string PatchedTwoColour = "patchedTwoColour";
    }

    public static HairColour Black => new(
        Ids.Black, "Black",
        Greying: Ids.GreyingDark,
        Description: "jet black hair with a faint blue sheen");
    public static HairColour SoftBlack => new(
        Ids.SoftBlack, "Soft black",
        Greying: Ids.GreyingDark,
        Description: "off-black hair that shows dark brown in sunlight");
    public static HairColour DarkBrown => new(
        Ids.DarkBrown, "Dark brown",
        Greying: Ids.GreyingDark,
        Description: "dark brown hair");
    public static HairColour Chestnut => new(
        Ids.Chestnut, "Chestnut",
        Greying: Ids.GreyingDark,
        Description: "chestnut brown hair with a reddish cast");
    public static HairColour LightBrown => new(
        Ids.LightBrown, "Light brown",
        Greying: Ids.GreyingDark,
        Description: "light ash-brown hair");
    public static HairColour Sandy => new(
        Ids.Sandy, "Sandy",
        Greying: Ids.GreyingFair,
        Description: "sandy dark-blond hair");
    public static HairColour GoldenBlond => new(
        Ids.GoldenBlond, "Golden blond",
        Greying: Ids.GreyingFair,
        Description: "golden blond hair");
    public static HairColour Flaxen => new(
        Ids.Flaxen, "Flaxen",
        Greying: Ids.GreyingFair,
        Description: "pale flaxen blond hair, the colour of dry straw");
    public static HairColour CopperRed => new(
        Ids.CopperRed, "Copper red",
        Greying: Ids.GreyingFair,
        Description: "bright copper-red hair");
    public static HairColour Auburn => new(
        Ids.Auburn, "Auburn",
        Greying: Ids.GreyingFair,
        Description: "dark auburn hair, red-brown");
    public static HairColour GreyingDark => new(
        Ids.GreyingDark, "Greying dark",
        Greying: Ids.IronGrey,
        Description: "dark hair streaked with grey at the temples and through the length");
    public static HairColour GreyingFair => new(
        Ids.GreyingFair, "Greying fair",
        Greying: Ids.White,
        Description: "faded blond or red hair turning ash-white at the temples");
    public static HairColour IronGrey => new(
        Ids.IronGrey, "Iron grey",
        Greying: Ids.White,
        Description: "fully iron-grey hair");
    public static HairColour White => new(
        Ids.White, "White",
        Greying: null,
        Description: "thin white hair of old age");
    public static HairColour SilverWhite => new(
        Ids.SilverWhite, "Silver-white",
        Greying: null,
        Description: "smooth, shining silver-white hair on a young face");
    public static HairColour AshGrey => new(
        Ids.AshGrey, "Ash grey",
        Greying: null,
        Description: "pale ash-grey hair, even in colour from root to tip, on a young face");
    public static HairColour SnowWhite => new(
        Ids.SnowWhite, "Snow white",
        Greying: null,
        Description: "dense pure white hair with no yellow in it, on an unlined face");
    public static HairColour DarkRed => new(
        Ids.DarkRed, "Dark red",
        Greying: Ids.GreyingDark,
        Description: "deep dark red hair, near black in shadow and wine-red in the light");
    public static HairColour BarkBrown => new(
        Ids.BarkBrown, "Bark brown",
        Greying: Ids.GreyingDark,
        Description: "dull grey-brown hair, the colour of tree bark");
    public static HairColour SaltPale => new(
        Ids.SaltPale, "Salt pale",
        Greying: null,
        Description: "pale, stiff hair bleached almost white, with a dull straw cast");
    public static HairColour RingedDarkAndPale => new(
        Ids.RingedDarkAndPale, "Ringed dark and pale",
        Greying: null,
        Description: "long hair banded along its whole length in rings of dark brown and pale blond, each ring a hand's width");
    public static HairColour BrindledBrownGrey => new(
        Ids.BrindledBrownGrey, "Brindled brown-grey",
        Greying: null,
        Description: "thick hair streaked unevenly in brown and grey");
    public static HairColour PatchedTwoColour => new(
        Ids.PatchedTwoColour, "Patched two-colour",
        Greying: null,
        Description: "hair of two colours, black broken by uneven patches and streaks of ginger");
}
