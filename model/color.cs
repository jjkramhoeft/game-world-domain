namespace JJK.GW.Model;

public sealed record Colour(
    string Id,
    string Name,
    string Hex)
{
    public static IReadOnlyList<Colour> All { get; } =
    [
        White,
        Cream,
        Silver,
        Grey,
        Black,
        Tan,
        Brown,
        Russet,
        Ochre,
        Gold,
        Yellow,
        Saffron,
        Orange,
        Red,
        Crimson,
        Rose,
        Purple,
        Indigo,
        Blue,
        SkyBlue,
        Teal,
        Green,
        ForestGreen,
        Olive,
    ];

    public static Color White => new("white", "White", "#F2F0E6");
    public static Color Cream => new("cream", "Cream", "#E8DCC0");
    public static Color Silver => new("silver", "Silver", "#C0C4C8");
    public static Color Grey => new("grey", "Grey", "#8A8D8F");
    public static Color Black => new("black", "Black", "#1E1E22");
    public static Color Tan => new("tan", "Tan", "#C8A977");
    public static Color Brown => new("brown", "Brown", "#6B4423");
    public static Color Russet => new("russet", "Russet", "#8B3A1E");
    public static Color Ochre => new("ochre", "Ochre", "#C98A2B");
    public static Color Gold => new("gold", "Gold", "#D4A017");
    public static Color Yellow => new("yellow", "Yellow", "#F2CB05");
    public static Color Saffron => new("saffron", "Saffron", "#F28C0F");
    public static Color Orange => new("orange", "Orange", "#E0651A");
    public static Color Red => new("red", "Red", "#C1272D");
    public static Color Crimson => new("crimson", "Crimson", "#8C1127");
    public static Color Rose => new("rose", "Rose", "#D9778B");
    public static Color Purple => new("purple", "Purple", "#6A2C8C");
    public static Color Indigo => new("indigo", "Indigo", "#2B2D6E");
    public static Color Blue => new("blue", "Blue", "#1F5FA8");
    public static Color SkyBlue => new("skyBlue", "Sky blue", "#7FB6DE");
    public static Color Teal => new("teal", "Teal", "#1F7A7A");
    public static Color Green => new("green", "Green", "#2E8B3D");
    public static Color ForestGreen => new("forestGreen", "Forest green", "#1F4D2B");
    public static Color Olive => new("olive", "Olive", "#6B7A2A");
}