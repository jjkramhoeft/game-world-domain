namespace JJK.GW.Model;

public sealed record Color(
    string Id,
    string Name,
    string Hex)
{
    public static IReadOnlyList<Color> All { get; } =
    [
        White,  Cream,       Silver,
        Grey,   Black,       Tan,
        Brown,  Russet,      Ochre,
        Gold,   Yellow,      Saffron,
        Orange, Red,         Crimson,
        Rose,   Purple,      Indigo,
        Blue,   SkyBlue,     Teal,
        Green,  ForestGreen, Olive,
    ];

    public static class Ids
    {
        public const string White = "white";
        public const string Cream = "cream";
        public const string Silver = "silver";
        public const string Grey = "grey";
        public const string Black = "black";
        public const string Tan = "tan";
        public const string Brown = "brown";
        public const string Russet = "russet";
        public const string Ochre = "ochre";
        public const string Gold = "gold";
        public const string Yellow = "yellow";
        public const string Saffron = "saffron";
        public const string Orange = "orange";
        public const string Red = "red";
        public const string Crimson = "crimson";
        public const string Rose = "rose";
        public const string Purple = "purple";
        public const string Indigo = "indigo";
        public const string Blue = "blue";
        public const string SkyBlue = "skyBlue";
        public const string Teal = "teal";
        public const string Green = "green";
        public const string ForestGreen = "forestGreen";
        public const string Olive = "olive";
    }

    public static Color White => new(Ids.White, "White", "#F2F0E6");
    public static Color Cream => new(Ids.Cream, "Cream", "#E8DCC0");
    public static Color Silver => new(Ids.Silver, "Silver", "#C0C4C8");
    public static Color Grey => new(Ids.Grey, "Grey", "#8A8D8F");
    public static Color Black => new(Ids.Black, "Black", "#1E1E22");
    public static Color Tan => new(Ids.Tan, "Tan", "#C8A977");
    public static Color Brown => new(Ids.Brown, "Brown", "#6B4423");
    public static Color Russet => new(Ids.Russet, "Russet", "#8B3A1E");
    public static Color Ochre => new(Ids.Ochre, "Ochre", "#C98A2B");
    public static Color Gold => new(Ids.Gold, "Gold", "#D4A017");
    public static Color Yellow => new(Ids.Yellow, "Yellow", "#F2CB05");
    public static Color Saffron => new(Ids.Saffron, "Saffron", "#F28C0F");
    public static Color Orange => new(Ids.Orange, "Orange", "#E0651A");
    public static Color Red => new(Ids.Red, "Red", "#C1272D");
    public static Color Crimson => new(Ids.Crimson, "Crimson", "#8C1127");
    public static Color Rose => new(Ids.Rose, "Rose", "#D9778B");
    public static Color Purple => new(Ids.Purple, "Purple", "#6A2C8C");
    public static Color Indigo => new(Ids.Indigo, "Indigo", "#2B2D6E");
    public static Color Blue => new(Ids.Blue, "Blue", "#1F5FA8");
    public static Color SkyBlue => new(Ids.SkyBlue, "Sky blue", "#7FB6DE");
    public static Color Teal => new(Ids.Teal, "Teal", "#1F7A7A");
    public static Color Green => new(Ids.Green, "Green", "#2E8B3D");
    public static Color ForestGreen => new(Ids.ForestGreen, "Forest green", "#1F4D2B");
    public static Color Olive => new(Ids.Olive, "Olive", "#6B7A2A");
}