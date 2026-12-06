namespace JJK.GW.Model;

public sealed record Catalogue
{
    public IReadOnlyList<Elevation> Elevations { get; init; } = Elevation.All;
    public IReadOnlyList<Biome> Biomes { get; init; } = Biome.All;
    public IReadOnlyList<Bedrock> Bedrocks { get; init; } = Bedrock.All;
    public IReadOnlyList<Race> Races { get; init; } = Race.All;
    public IReadOnlyList<Vocation> Vocations { get; init; } = Vocation.All;
    public IReadOnlyList<Tool> Tools { get; init; } = Tool.All;
    public IReadOnlyList<Color> Colors { get; init; } = Color.All;
    public IReadOnlyList<SkinColour> SkinColours { get; init; } = SkinColour.All;
    public IReadOnlyList<EyeColour> EyeColours { get; init; } = EyeColour.All;
    public IReadOnlyList<HairColour> HairColours { get; init; } = HairColour.All;
    public IReadOnlyList<Hairstyle> Hairstyles { get; init; } = Hairstyle.All;
    public IReadOnlyList<Outfit> Outfits { get; init; } = Outfit.All;
    public IReadOnlyList<Accessory> Accessories { get; init; } = Accessory.All;
    public IReadOnlyList<Flora> Flora { get; init; } = JJK.GW.Model.Flora.All;
    public IReadOnlyList<Fauna> Fauna { get; init; } = JJK.GW.Model.Fauna.All;
    public IReadOnlyList<Resource> Resources { get; init; } = Resource.All;
    public IReadOnlyList<FactionType> FactionTypes { get; init; } = FactionType.All;
    public IReadOnlyList<FactionForm> FactionForms { get; init; } = FactionForm.All;
    public IReadOnlyList<SettlementKind> SettlementKinds { get; init; } = SettlementKind.All;
    public IReadOnlyList<SettlementTier> SettlementTiers { get; init; } = SettlementTier.All;

    public static Catalogue Default { get; } = new();
}
