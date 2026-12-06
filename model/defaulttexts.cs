namespace JJK.GW.Model;

public static partial class DefaultTexts
{
    public const string Missing = "**missing description**";

    public static bool IsMissing(string? text) => string.IsNullOrWhiteSpace(text) || text == Missing;

    internal static (string Description, string Lore) Of<TKey>(Dictionary<TKey, (string Description, string Lore)> texts, TKey id)
        where TKey : notnull =>
        texts.TryGetValue(id, out var text) ? text : (Missing, Missing);
}
