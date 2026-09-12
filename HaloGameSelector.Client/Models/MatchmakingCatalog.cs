namespace HaloGameSelector.Client.Models;

/// <summary>
/// The static catalog behind the selector: team sizes, objectives, maps, the ranked
/// playlists shown for contrast, and the presets the library bar starts with.
/// </summary>
public static class MatchmakingCatalog
{
	public static IReadOnlyList<TeamSize> Sizes { get; } =
	[
		new("1v1", "Duel", 2),
		new("2v2", "Doubles", 4),
		new("4v4", "Arena", 8),
		new("6v6", "Squad Battle", 12),
		new("12v12", "Big Team Battle", 24)
	];

	public static IReadOnlyList<Objective> Objectives { get; } =
	[
		new("slayer", "Slayer", "First to the kill limit", "*"),
		new("fiesta", "Fiesta", "Random loadout every respawn", "*"),
		new("elim", "Elimination", "No respawns, round based", "1v1,2v2,4v4"),
		new("oddball", "Oddball", "Hold the skull, bank the time", "1v1,2v2,4v4,6v6"),
		new("koth", "King of the Hill", "Contest a moving zone", "2v2,4v4,6v6,12v12"),
		new("ctf", "Capture the Flag", "Three caps to win", "4v4,6v6,12v12"),
		new("oneflag", "One Flag", "Attack and defend, alternating", "4v4,6v6"),
		new("strong", "Strongholds", "Hold three of five points", "4v4,6v6,12v12"),
		new("extract", "Extraction", "Arm and defend sites", "4v4,6v6"),
		new("control", "Total Control", "All three zones at once", "6v6,12v12"),
		new("landgrab", "Land Grab", "Rolling zone captures", "12v12"),
		new("infect", "Infection", "Survivors versus the turned", "12v12")
	];

	public static IReadOnlyList<HaloMap> Maps { get; } =
	[
		new("aquarius", "Aquarius", "ARENA", "1v1,2v2,4v4"),
		new("recharge", "Recharge", "ARENA", "1v1,2v2,4v4"),
		new("livefire", "Live Fire", "ARENA", "1v1,2v2,4v4"),
		new("solitude", "Solitude", "ARENA", "1v1,2v2,4v4"),
		new("streets", "Streets", "ARENA", "1v1,2v2,4v4"),
		new("bazaar", "Bazaar", "ARENA", "2v2,4v4"),
		new("empyrean", "Empyrean", "ARENA", "2v2,4v4,6v6"),
		new("forbidden", "Forbidden", "ARENA", "4v4,6v6"),
		new("argyle", "Argyle", "ARENA", "4v4,6v6"),
		new("launchsite", "Launch Site", "OPEN", "6v6,12v12"),
		new("fragmentation", "Fragmentation", "OPEN", "6v6,12v12"),
		new("highpower", "Highpower", "OPEN", "6v6,12v12"),
		new("behemoth", "Behemoth", "OPEN", "6v6,12v12"),
		new("deadlock", "Deadlock", "OPEN", "12v12"),
		new("breaker", "Breaker", "OPEN", "12v12")
	];

	public static IReadOnlyList<RankedPlaylist> RankedPlaylists { get; } =
	[
		new("Solo / Duo", "Arena 4v4 · Slayer, CTF, Strongholds, Oddball", "DIAMOND 3 · 1482"),
		new("Open Crossplay", "Arena 4v4 · full objective rotation", "PLATINUM 1 · 1210"),
		new("Tactical Slayer", "4v4 · precision starts, no radar", "UNRANKED · 4 / 10"),
		new("Squad Battle", "6v6 · objective rotation, vehicles", "GOLD 5 · 1044")
	];

	/// <summary>The presets the library bar offers before the player saves any of their own.</summary>
	public static IReadOnlyList<MatchmakingLibrary> Libraries { get; } =
	[
		new()
		{
			Name = "Casual Nights",
			SizesOn = ["4v4", "6v6"],
			Selections = new()
			{
				["4v4"] = Seed(["slayer", "ctf", "strong", "oddball"], ["aquarius", "streets", "recharge", "livefire", "bazaar"]),
				["6v6"] = Seed(["slayer", "ctf", "koth"], ["fragmentation", "launchsite", "highpower", "behemoth"])
			}
		},
		new()
		{
			Name = "Sweaty Duos",
			SizesOn = ["1v1", "2v2"],
			Selections = new()
			{
				["1v1"] = Seed(["slayer", "elim"], ["recharge", "aquarius"]),
				["2v2"] = Seed(["slayer", "elim", "oddball"], ["recharge", "aquarius", "streets"])
			}
		},
		new()
		{
			Name = "Big Team Only",
			SizesOn = ["12v12"],
			Selections = new() { ["12v12"] = FullSelection("12v12") }
		},
		new()
		{
			Name = "Anything Goes",
			SizesOn = ["1v1", "2v2", "4v4", "6v6", "12v12"],
			Selections = null
		}
	];

	/// <summary>Whether an objective or map is playable at the given team size.</summary>
	public static bool Fits(string sizes, string sizeKey) =>
		sizes == "*" || sizes.Split(',').Contains(sizeKey);

	public static IEnumerable<Objective> ObjectivesFor(string sizeKey) =>
		Objectives.Where(objective => Fits(objective.Sizes, sizeKey));

	public static IEnumerable<HaloMap> MapsFor(string sizeKey) =>
		Maps.Where(map => Fits(map.Sizes, sizeKey));

	public static TeamSize? SizeByKey(string sizeKey) =>
		Sizes.FirstOrDefault(size => size.Key == sizeKey);

	/// <summary>Everything that fits the given team size, ticked.</summary>
	public static SizeSelection FullSelection(string sizeKey) => new()
	{
		Objectives = [.. ObjectivesFor(sizeKey).Select(objective => objective.Key)],
		Maps = [.. MapsFor(sizeKey).Select(map => map.Key)]
	};

	private static SizeSelection Seed(string[] objectiveKeys, string[] mapKeys) => new()
	{
		Objectives = [.. objectiveKeys],
		Maps = [.. mapKeys]
	};
}
