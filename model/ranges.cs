namespace JJK.GW.Model;

public sealed record IntRange(
    int Min,
    int Max);

public sealed record PerElevationType<T>(
    T FlatLand,
    T Lowland,
    T Hills,
    T Mountains)
{
    public T this[Elevation elevation] => elevation.Id switch
    {
        Elevation.Ids.FlatLand => FlatLand,
        Elevation.Ids.Lowland => Lowland,
        Elevation.Ids.Hills => Hills,
        Elevation.Ids.Mountains => Mountains,
        _ => throw new ArgumentOutOfRangeException(nameof(elevation), elevation.Id, "Only land elevations carry a value."),
    };
}

public sealed record PerFactionType<T>(
    T Family,
    T Race,
    T Vocation,
    T Belief,
    T Magic,
    T Place)
{
    public T this[FactionType type] => type.Id switch
    {
        FactionType.Ids.Family => Family,
        FactionType.Ids.Race => Race,
        FactionType.Ids.Vocation => Vocation,
        FactionType.Ids.Belief => Belief,
        FactionType.Ids.Magic => Magic,
        FactionType.Ids.Place => Place,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type.Id, null),
    };
}

public sealed record PerBiome<T>(
    T IceAndSnow,
    T Tundra,
    T ColdSteppe,
    T BorealForest,
    T ColdDesert,
    T TemperateGrassland,
    T WoodlandAndShrubland,
    T TemperateMixedForest,
    T TemperateBroadleafForest,
    T TemperateRainForest,
    T HotDesert,
    T ThornScrub,
    T Savanna,
    T TropicalDryForest,
    T TropicalRainForest,
    T Mangrove,
    T Volcano)
{
    public T this[Biome biome] => biome.Id switch
    {
        Biome.Ids.IceAndSnow => IceAndSnow,
        Biome.Ids.Tundra => Tundra,
        Biome.Ids.ColdSteppe => ColdSteppe,
        Biome.Ids.BorealForest => BorealForest,
        Biome.Ids.ColdDesert => ColdDesert,
        Biome.Ids.TemperateGrassland => TemperateGrassland,
        Biome.Ids.WoodlandAndShrubland => WoodlandAndShrubland,
        Biome.Ids.TemperateMixedForest => TemperateMixedForest,
        Biome.Ids.TemperateBroadleafForest => TemperateBroadleafForest,
        Biome.Ids.TemperateRainForest => TemperateRainForest,
        Biome.Ids.HotDesert => HotDesert,
        Biome.Ids.ThornScrub => ThornScrub,
        Biome.Ids.Savanna => Savanna,
        Biome.Ids.TropicalDryForest => TropicalDryForest,
        Biome.Ids.TropicalRainForest => TropicalRainForest,
        Biome.Ids.Mangrove => Mangrove,
        Biome.Ids.Volcano => Volcano,
        _ => throw new ArgumentOutOfRangeException(nameof(biome), biome.Id, null),
    };
}
