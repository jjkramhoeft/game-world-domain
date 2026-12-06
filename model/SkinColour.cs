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

    public static class Ids
    {
        public const string VeryFairCool = "veryFairCool";
        public const string FairNeutral = "fairNeutral";
        public const string RuddyFair = "ruddyFair";
        public const string LightBeigeWarm = "lightBeigeWarm";
        public const string Olive = "olive";
        public const string GoldenTan = "goldenTan";
        public const string WeatheredBronze = "weatheredBronze";
        public const string LightBrownGolden = "lightBrownGolden";
        public const string RedBrown = "redBrown";
        public const string MediumBrownNeutral = "mediumBrownNeutral";
        public const string DarkBrownWarm = "darkBrownWarm";
        public const string DeepBrownCool = "deepBrownCool";
        public const string DeepRedBrown = "deepRedBrown";
        public const string DeepOlive = "deepOlive";
        public const string SeamedRuddy = "seamedRuddy";
        public const string SeamedBrown = "seamedBrown";
        public const string GreyGreen = "greyGreen";
        public const string DunBrown = "dunBrown";
        public const string FrostPale = "frostPale";
        public const string FlushedCopper = "flushedCopper";
        public const string Tawny = "tawny";
        public const string ResinFreckledGold = "resinFreckledGold";
        public const string ShellGreyWhite = "shellGreyWhite";
        public const string DeepBrownGrey = "deepBrownGrey";
        public const string CopperBrownGreenVeined = "copperBrownGreenVeined";
        public const string DeepOliveGreenVeined = "deepOliveGreenVeined";
        public const string GreyCastBrown = "greyCastBrown";
        public const string GreenCastBrown = "greenCastBrown";
        public const string ClearPale = "clearPale";
        public const string TawnyGrey = "tawnyGrey";
        public const string OliveBrownBrightPatched = "oliveBrownBrightPatched";
        public const string SmokeGrey = "smokeGrey";
    }

    public static SkinColour VeryFairCool => new(
        Ids.VeryFairCool, "Very fair, cool",
        Description: "very fair skin with a cool pink undertone, lightly freckled");
    public static SkinColour FairNeutral => new(
        Ids.FairNeutral, "Fair, neutral",
        Description: "fair skin with a neutral ivory undertone");
    public static SkinColour RuddyFair => new(
        Ids.RuddyFair, "Ruddy fair",
        Description: "fair skin with a ruddy, wind-reddened flush across the cheeks and nose");
    public static SkinColour LightBeigeWarm => new(
        Ids.LightBeigeWarm, "Light beige, warm",
        Description: "light beige skin with a warm yellow undertone");
    public static SkinColour Olive => new(
        Ids.Olive, "Olive",
        Description: "light olive skin, a light brown with a muted green-grey undertone");
    public static SkinColour GoldenTan => new(
        Ids.GoldenTan, "Golden tan",
        Description: "golden-tan skin with a warm yellow-gold undertone");
    public static SkinColour WeatheredBronze => new(
        Ids.WeatheredBronze, "Weathered bronze",
        Description: "sun-weathered bronze skin with a warm red-brown cast, creased at the eyes");
    public static SkinColour LightBrownGolden => new(
        Ids.LightBrownGolden, "Light brown, golden",
        Description: "light brown skin with a warm golden undertone");
    public static SkinColour RedBrown => new(
        Ids.RedBrown, "Red-brown",
        Description: "medium red-brown skin with a warm copper undertone");
    public static SkinColour MediumBrownNeutral => new(
        Ids.MediumBrownNeutral, "Medium brown, neutral",
        Description: "medium brown skin with a neutral undertone");
    public static SkinColour DarkBrownWarm => new(
        Ids.DarkBrownWarm, "Dark brown, warm",
        Description: "dark brown skin with a warm red undertone");
    public static SkinColour DeepBrownCool => new(
        Ids.DeepBrownCool, "Deep brown, cool",
        Description: "very deep brown skin, near black, with a cool blue sheen in the highlights");
    public static SkinColour DeepRedBrown => new(
        Ids.DeepRedBrown, "Deep red-brown",
        Description: "deep red-brown skin with a warm copper undertone");
    public static SkinColour DeepOlive => new(
        Ids.DeepOlive, "Deep olive",
        Description: "deep olive skin, a medium brown with a muted green undertone");
    public static SkinColour SeamedRuddy => new(
        Ids.SeamedRuddy, "Seamed ruddy",
        Description: "ruddy, wind-reddened skin, thick and deeply creased like worked leather");
    public static SkinColour SeamedBrown => new(
        Ids.SeamedBrown, "Seamed brown",
        Description: "medium brown skin, thick and deeply creased like worked leather");
    public static SkinColour GreyGreen => new(
        Ids.GreyGreen, "Grey-green",
        Description: "dull grey-green skin, the colour of weathered slate with a moss cast");
    public static SkinColour DunBrown => new(
        Ids.DunBrown, "Dun brown",
        Description: "dull grey-brown skin with no warmth in it");
    public static SkinColour FrostPale => new(
        Ids.FrostPale, "Frost pale",
        Description: "very pale white skin with a cold cast, shading to blue-grey at the lips, the eyelids, the nails and the tips of the ears");
    public static SkinColour FlushedCopper => new(
        Ids.FlushedCopper, "Flushed copper",
        Description: "flushed copper-red skin, as if just in from a hard run");
    public static SkinColour Tawny => new(
        Ids.Tawny, "Tawny",
        Description: "tawny skin, a light yellow-brown");
    public static SkinColour ResinFreckledGold => new(
        Ids.ResinFreckledGold, "Resin-freckled gold",
        Description: "brown-gold skin scattered with small freckles the colour of clear amber resin");
    public static SkinColour ShellGreyWhite => new(
        Ids.ShellGreyWhite, "Shell grey-white",
        Description: "smooth grey-white skin with the faint pearly sheen of the inside of a shell");
    public static SkinColour DeepBrownGrey => new(
        Ids.DeepBrownGrey, "Deep brown, grey",
        Description: "deep brown skin with a cool grey undertone");
    public static SkinColour CopperBrownGreenVeined => new(
        Ids.CopperBrownGreenVeined, "Copper-brown, green-veined",
        Description: "copper-brown skin with a fine tracery of green-bronze lines, like the veins of a leaf, across the shoulders and upper arms");
    public static SkinColour DeepOliveGreenVeined => new(
        Ids.DeepOliveGreenVeined, "Deep olive, green-veined",
        Description: "deep olive skin with a fine tracery of green-bronze lines, like the veins of a leaf, across the shoulders and upper arms");
    public static SkinColour GreyCastBrown => new(
        Ids.GreyCastBrown, "Grey-cast brown",
        Description: "smooth medium brown skin with a grey cast and a faint oiled sheen");
    public static SkinColour GreenCastBrown => new(
        Ids.GreenCastBrown, "Green-cast brown",
        Description: "smooth medium brown skin with a green cast and a faint oiled sheen");
    public static SkinColour ClearPale => new(
        Ids.ClearPale, "Clear pale",
        Description: "very pale, thin skin that seems almost clear, with a faint blue-green tracery of veins at the wrists, the throat and the temples");
    public static SkinColour TawnyGrey => new(
        Ids.TawnyGrey, "Tawny-grey",
        Description: "tawny-grey skin, a light yellow-brown dulled with grey");
    public static SkinColour OliveBrownBrightPatched => new(
        Ids.OliveBrownBrightPatched, "Olive-brown, bright-patched",
        Description: "dark olive-brown skin broken by patches of bright colour, sky blue and sulphur yellow, across the throat, the shoulders and the outer arms");
    public static SkinColour SmokeGrey => new(
        Ids.SmokeGrey, "Smoke grey",
        Description: "smooth, even grey skin with a cool cast, the colour of wood smoke");
}
