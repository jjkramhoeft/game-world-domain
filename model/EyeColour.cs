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

    public static class Ids
    {
        public const string Blue = "blue";
        public const string Grey = "grey";
        public const string Green = "green";
        public const string HazelGreen = "hazelGreen";
        public const string ClearBrown = "clearBrown";
        public const string EarthBrown = "earthBrown";
        public const string Jet = "jet";
        public const string Amber = "amber";
        public const string Gold = "gold";
        public const string Yellow = "yellow";
        public const string RustBrown = "rustBrown";
        public const string RimmedPaleGrey = "rimmedPaleGrey";
        public const string EmberDark = "emberDark";
        public const string BarPupilGold = "barPupilGold";
        public const string BeadAmber = "beadAmber";
        public const string VeryLightGrey = "veryLightGrey";
        public const string VeryLightGreen = "veryLightGreen";
        public const string AllBlack = "allBlack";
        public const string SilverGrey = "silverGrey";
        public const string LightGreyBlue = "lightGreyBlue";
        public const string YellowRingedDark = "yellowRingedDark";
        public const string SlitPupilAmber = "slitPupilAmber";
        public const string SlitPupilGold = "slitPupilGold";
        public const string SlitPupilCopper = "slitPupilCopper";
        public const string SlitPupilGreen = "slitPupilGreen";
        public const string SlitPupilPaleBlue = "slitPupilPaleBlue";
        public const string OddSlitPupilEyes = "oddSlitPupilEyes";
    }

    public static EyeColour Blue => new(
        Ids.Blue, "Blue",
        Description: "clear blue eyes");

    public static EyeColour Grey => new(
        Ids.Grey, "Grey",
        Description: "clear grey eyes");

    public static EyeColour Green => new(
        Ids.Green, "Green",
        Description: "green eyes");

    public static EyeColour HazelGreen => new(
        Ids.HazelGreen, "Hazel-green",
        Description: "hazel-green eyes, green at the rim and brown around the pupil");

    public static EyeColour ClearBrown => new(
        Ids.ClearBrown, "Clear brown",
        Description: "clear light brown eyes");

    public static EyeColour EarthBrown => new(
        Ids.EarthBrown, "Earth brown",
        Description: "dark brown eyes");

    public static EyeColour Jet => new(
        Ids.Jet, "Jet",
        Description: "eyes so dark that iris and pupil read as one black");

    public static EyeColour Amber => new(
        Ids.Amber, "Amber",
        Description: "amber eyes, a clear golden brown");

    public static EyeColour Gold => new(
        Ids.Gold, "Gold",
        Description: "clear gold eyes");

    public static EyeColour Yellow => new(
        Ids.Yellow, "Yellow",
        Description: "small yellow eyes");

    public static EyeColour RustBrown => new(
        Ids.RustBrown, "Rust brown",
        Description: "small red-brown eyes");

    public static EyeColour RimmedPaleGrey => new(
        Ids.RimmedPaleGrey, "Rimmed pale grey",
        Description: "pale grey eyes with a dark rim around the iris");

    public static EyeColour EmberDark => new(
        Ids.EmberDark, "Ember dark",
        Description: "dark eyes with a ruddy light in them, like a coal seen through ash");

    public static EyeColour BarPupilGold => new(
        Ids.BarPupilGold, "Bar-pupil gold",
        Description: "pale gold eyes whose pupil is a dark horizontal bar, level with the ground");

    public static EyeColour BeadAmber => new(
        Ids.BeadAmber, "Bead amber",
        Description: "amber-gold eyes that catch the light like a bead of resin held to the sun");

    public static EyeColour VeryLightGrey => new(
        Ids.VeryLightGrey, "Very light grey",
        Description: "very light grey eyes, almost without colour");

    public static EyeColour VeryLightGreen => new(
        Ids.VeryLightGreen, "Very light green",
        Description: "very light green eyes, almost without colour");

    public static EyeColour AllBlack => new(
        Ids.AllBlack, "All black",
        Description: "large eyes that are wholly black from lid to lid, with no white and no iris, glossy as wet stone");

    public static EyeColour SilverGrey => new(
        Ids.SilverGrey, "Silver-grey",
        Description: "pale silver-grey eyes");

    public static EyeColour LightGreyBlue => new(
        Ids.LightGreyBlue, "Light grey-blue",
        Description: "light grey-blue eyes");

    public static EyeColour YellowRingedDark => new(
        Ids.YellowRingedDark, "Yellow-ringed dark",
        Description: "dark eyes with a narrow yellow ring around the iris");

    public static EyeColour SlitPupilAmber => new(
        Ids.SlitPupilAmber, "Slit-pupil amber",
        Description: "bright amber eyes whose pupil is a narrow upright slit, like a cat's");

    public static EyeColour SlitPupilGold => new(
        Ids.SlitPupilGold, "Slit-pupil gold",
        Description: "bright gold eyes whose pupil is a narrow upright slit, like a cat's");

    public static EyeColour SlitPupilCopper => new(
        Ids.SlitPupilCopper, "Slit-pupil copper",
        Description: "bright copper eyes, a red-gold, whose pupil is a narrow upright slit, like a cat's");
        
    public static EyeColour SlitPupilGreen => new(
        Ids.SlitPupilGreen, "Slit-pupil green",
        Description: "bright green eyes whose pupil is a narrow upright slit, like a cat's");

    public static EyeColour SlitPupilPaleBlue => new(
        Ids.SlitPupilPaleBlue, "Slit-pupil pale blue",
        Description: "bright pale blue eyes whose pupil is a narrow upright slit, like a cat's");

    public static EyeColour OddSlitPupilEyes => new(
        Ids.OddSlitPupilEyes, "Odd slit-pupil eyes",
        Description: "one bright amber eye and one bright pale blue eye, each with a pupil that is a narrow upright slit, like a cat's");
}
