namespace JJK.GW.Model;

public sealed record Elevation(
    string Id,
    string Name,
    string Description,
    string Lore)
{
    public static IReadOnlyList<Elevation> All { get; } =
    [
        Ocean, FlatLand, Lowland, Hills, Mountains,
    ];

    public static class Ids
    {
        public const string Ocean = "ocean";
        public const string FlatLand = "flatLand";
        public const string Lowland = "lowland";
        public const string Hills = "hills";
        public const string Mountains = "mountains";
    }

    public static Elevation Ocean => new(
        Ids.Ocean, "Ocean",
        Description: "Open salt water to the horizon: grey-green swell, white surf on the shore, gulls and a far sail. No one lives on it, but ships cross it and fishers work its edge.",
        Lore: "The Northmen call it the whale road and the Shoalfolk call it home. To everyone else it is the edge of the world, and what comes over it is trade or raiders.");
    public static Elevation FlatLand => new(
        Ids.FlatLand, "Flat land",
        Description: "Level land under a wide sky, with a far, straight horizon: plains, river flats and marsh. Rivers wind slowly across it, roads run straight, and a tower is seen from a day away.",
        Lore: "There is nowhere to hide and nothing to stop an army or a flood. The people of the plain build mounds, dikes and walls, and watch the horizon.");
    public static Elevation Lowland => new(
        Ids.Lowland, "Lowland",
        Description: "Gently rolling country of low rises and broad, shallow valleys, easy to plough and to cross. Fields, hedges and woods cover the swells, and a village lies in every hollow.",
        Lore: "The settled land, where the Old Realms laid their roads and the kingdoms of the Scattered Age hold their courts. Every field has a name and an owner.");
    public static Elevation Hills => new(
        Ids.Hills, "Hills",
        Description: "Steep, rounded heights and narrow valleys with quick streams. Pasture and wood on the slopes, rock showing at the crests, winding roads, and a fort or a tower on many a hilltop.",
        Lore: "The hill people keep sheep, feuds and their own counsel. The plains have always called them thieves, and have always hired them as soldiers.");
    public static Elevation Mountains => new(
        Ids.Mountains, "Mountains",
        Description: "High ranges of bare rock, with snow on the peaks, cliffs, scree and deep gorges. Forest clings to the lower slopes, torrents fall white to the valleys, and the few roads cross by high passes.",
        Lore: "The gods live on the peaks and the Dwarves under them. A pass is a kingdom's gate, and the peoples of the heights have never been ruled for long.");
}