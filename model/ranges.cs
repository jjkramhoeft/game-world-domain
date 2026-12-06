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
        "flatLand" => FlatLand,
        "lowland" => Lowland,
        "hills" => Hills,
        "mountains" => Mountains,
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
        "family" => Family,
        "race" => Race,
        "vocation" => Vocation,
        "belief" => Belief,
        "magic" => Magic,
        "place" => Place,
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
        "iceAndSnow" => IceAndSnow,
        "tundra" => Tundra,
        "coldSteppe" => ColdSteppe,
        "borealForest" => BorealForest,
        "coldDesert" => ColdDesert,
        "temperateGrassland" => TemperateGrassland,
        "woodlandAndShrubland" => WoodlandAndShrubland,
        "temperateMixedForest" => TemperateMixedForest,
        "temperateBroadleafForest" => TemperateBroadleafForest,
        "temperateRainForest" => TemperateRainForest,
        "hotDesert" => HotDesert,
        "thornScrub" => ThornScrub,
        "savanna" => Savanna,
        "tropicalDryForest" => TropicalDryForest,
        "tropicalRainForest" => TropicalRainForest,
        "mangrove" => Mangrove,
        "volcano" => Volcano,
        _ => throw new ArgumentOutOfRangeException(nameof(biome), biome.Id, null),
    };
}
