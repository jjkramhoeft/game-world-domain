namespace JJK.GW.Model;

public sealed record Catalogue
{
    public IReadOnlyList<BedrockType> Bedrocks { get; init; } = BedrockType.All;

    public IReadOnlyList<Race> Races { get; init; } = Race.All;

    public IReadOnlyList<Vocation> Vocations { get; init; } = Vocation.All;

    public IReadOnlyList<Tool> Tools { get; init; } = Tool.All;

    public IReadOnlyList<Colour> Colours { get; init; } = Colour.All;

    public IReadOnlyList<SkinColour> SkinColours { get; init; } = SkinColour.All;

    public IReadOnlyList<EyeColour> EyeColours { get; init; } = EyeColour.All;

    public IReadOnlyList<HairColour> HairColours { get; init; } = HairColour.All;

    public IReadOnlyList<Hairstyle> Hairstyles { get; init; } = Hairstyle.All;

    public IReadOnlyList<Outfit> Outfits { get; init; } = Outfit.All;

    public IReadOnlyList<Accessory> Accessories { get; init; } = Accessory.All;

    public IReadOnlyList<FloraKind> Flora { get; init; } = FloraKind.All;

    public IReadOnlyList<FaunaKind> Fauna { get; init; } = FaunaKind.All;

    public IReadOnlyList<ResourceText> Resources { get; init; } = ResourceText.All;

    public IReadOnlyList<KindText<Biome>> Biomes { get; init; } = KindTexts.Biomes.All;

    public IReadOnlyList<KindText<ElevationType>> ElevationTypes { get; init; } = KindTexts.ElevationTypes.All;

    public IReadOnlyList<KindText<FactionType>> FactionTypes { get; init; } = KindTexts.FactionTypes.All;

    public IReadOnlyList<KindText<FactionForm>> FactionForms { get; init; } = KindTexts.FactionForms.All;

    public IReadOnlyList<KindText<SettlementKind>> SettlementKinds { get; init; } = KindTexts.SettlementKinds.All;

    public IReadOnlyList<KindText<SettlementTier>> SettlementTiers { get; init; } = KindTexts.SettlementTiers.All;

    public static Catalogue Default { get; } = new();
}
