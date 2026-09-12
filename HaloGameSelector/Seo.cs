namespace HaloGameSelector;

/// <summary>
/// Structured data shared by more than one page. Kept in one place so the author
/// identity a search engine reads is the same wherever it appears.
/// </summary>
public static class Seo
{
	public const string TwitterUrl = "https://x.com/elietebchrani";

	public const string TikTokUrl = "https://tiktok.com/@DecoderSPK7";

	public const string RepositoryUrl = "https://github.com/elietebchrani/HaloGameSelector";

	/// <summary>schema.org Person for Elie Tebchrani, linked to the accounts that prove it.</summary>
	public static Dictionary<string, object> Author() => new()
	{
		["@type"] = "Person",
		["name"] = "Elie Tebchrani",
		["alternateName"] = "Decoder",
		["sameAs"] = new[] { TwitterUrl, TikTokUrl }
	};
}
