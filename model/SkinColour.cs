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

    public static SkinColour VeryFairCool => new(
        "veryFairCool", "Very fair, cool",
        Description: "very fair skin with a cool pink undertone, lightly freckled");
    public static SkinColour FairNeutral => new(
        "fairNeutral", "Fair, neutral",
        Description: "fair skin with a neutral ivory undertone");
    public static SkinColour RuddyFair => new(
        "ruddyFair", "Ruddy fair",
        Description: "fair skin with a ruddy, wind-reddened flush across the cheeks and nose");
    public static SkinColour LightBeigeWarm => new(
        "lightBeigeWarm", "Light beige, warm",
        Description: "light beige skin with a warm yellow undertone");
    public static SkinColour Olive => new(
        "olive", "Olive",
        Description: "light olive skin, a light brown with a muted green-grey undertone");
    public static SkinColour GoldenTan => new(
        "goldenTan", "Golden tan",
        Description: "golden-tan skin with a warm yellow-gold undertone");
    public static SkinColour WeatheredBronze => new(
        "weatheredBronze", "Weathered bronze",
        Description: "sun-weathered bronze skin with a warm red-brown cast, creased at the eyes");
    public static SkinColour LightBrownGolden => new(
        "lightBrownGolden", "Light brown, golden",
        Description: "light brown skin with a warm golden undertone");
    public static SkinColour RedBrown => new(
        "redBrown", "Red-brown",
        Description: "medium red-brown skin with a warm copper undertone");
    public static SkinColour MediumBrownNeutral => new(
        "mediumBrownNeutral", "Medium brown, neutral",
        Description: "medium brown skin with a neutral undertone");
    public static SkinColour DarkBrownWarm => new(
        "darkBrownWarm", "Dark brown, warm",
        Description: "dark brown skin with a warm red undertone");
    public static SkinColour DeepBrownCool => new(
        "deepBrownCool", "Deep brown, cool",
        Description: "very deep brown skin, near black, with a cool blue sheen in the highlights");
    public static SkinColour DeepRedBrown => new(
        "deepRedBrown", "Deep red-brown",
        Description: "deep red-brown skin with a warm copper undertone");
    public static SkinColour DeepOlive => new(
        "deepOlive", "Deep olive",
        Description: "deep olive skin, a medium brown with a muted green undertone");
    public static SkinColour SeamedRuddy => new(
        "seamedRuddy", "Seamed ruddy",
        Description: "ruddy, wind-reddened skin, thick and deeply creased like worked leather");
    public static SkinColour SeamedBrown => new(
        "seamedBrown", "Seamed brown",
        Description: "medium brown skin, thick and deeply creased like worked leather");
    public static SkinColour GreyGreen => new(
        "greyGreen", "Grey-green",
        Description: "dull grey-green skin, the colour of weathered slate with a moss cast");
    public static SkinColour DunBrown => new(
        "dunBrown", "Dun brown",
        Description: "dull grey-brown skin with no warmth in it");
    public static SkinColour FrostPale => new(
        "frostPale", "Frost pale",
        Description: "very pale white skin with a cold cast, shading to blue-grey at the lips, the eyelids, the nails and the tips of the ears");
    public static SkinColour FlushedCopper => new(
        "flushedCopper", "Flushed copper",
        Description: "flushed copper-red skin, as if just in from a hard run");
    public static SkinColour Tawny => new(
        "tawny", "Tawny",
        Description: "tawny skin, a light yellow-brown");
    public static SkinColour ResinFreckledGold => new(
        "resinFreckledGold", "Resin-freckled gold",
        Description: "brown-gold skin scattered with small freckles the colour of clear amber resin");
    public static SkinColour ShellGreyWhite => new(
        "shellGreyWhite", "Shell grey-white",
        Description: "smooth grey-white skin with the faint pearly sheen of the inside of a shell");
    public static SkinColour DeepBrownGrey => new(
        "deepBrownGrey", "Deep brown, grey",
        Description: "deep brown skin with a cool grey undertone");
    public static SkinColour CopperBrownGreenVeined => new(
        "copperBrownGreenVeined", "Copper-brown, green-veined",
        Description: "copper-brown skin with a fine tracery of green-bronze lines, like the veins of a leaf, across the shoulders and upper arms");
    public static SkinColour DeepOliveGreenVeined => new(
        "deepOliveGreenVeined", "Deep olive, green-veined",
        Description: "deep olive skin with a fine tracery of green-bronze lines, like the veins of a leaf, across the shoulders and upper arms");
    public static SkinColour GreyCastBrown => new(
        "greyCastBrown", "Grey-cast brown",
        Description: "smooth medium brown skin with a grey cast and a faint oiled sheen");
    public static SkinColour GreenCastBrown => new(
        "greenCastBrown", "Green-cast brown",
        Description: "smooth medium brown skin with a green cast and a faint oiled sheen");
    public static SkinColour ClearPale => new(
        "clearPale", "Clear pale",
        Description: "very pale, thin skin that seems almost clear, with a faint blue-green tracery of veins at the wrists, the throat and the temples");
    public static SkinColour TawnyGrey => new(
        "tawnyGrey", "Tawny-grey",
        Description: "tawny-grey skin, a light yellow-brown dulled with grey");
    public static SkinColour OliveBrownBrightPatched => new(
        "oliveBrownBrightPatched", "Olive-brown, bright-patched",
        Description: "dark olive-brown skin broken by patches of bright colour, sky blue and sulphur yellow, across the throat, the shoulders and the outer arms");
    public static SkinColour SmokeGrey => new(
        "smokeGrey", "Smoke grey",
        Description: "smooth, even grey skin with a cool cast, the colour of wood smoke");
}
