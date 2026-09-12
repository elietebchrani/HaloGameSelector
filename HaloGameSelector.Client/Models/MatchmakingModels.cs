namespace HaloGameSelector.Client.Models;

/// <summary>Which half of the matchmaking screen is showing.</summary>
public enum MatchMode
{
	Unranked,
	Ranked,
	Random
}

/// <summary>
/// A team size the player can search in. <see cref="Key"/> is what every other record
/// lists in its own <c>Sizes</c> string, so it doubles as the join column.
/// </summary>
public sealed record TeamSize(string Key, string Label, int Players);

/// <summary>A game mode. <see cref="Sizes"/> is <c>*</c> for "every team size".</summary>
public sealed record Objective(string Key, string Name, string Detail, string Sizes);

public sealed record HaloMap(string Key, string Name, string Kind, string Sizes);

public sealed record RankedPlaylist(string Name, string Detail, string Rank);

/// <summary>One rolled game: what "Random Game" shows before searching.</summary>
public sealed record Roll(TeamSize Size, Objective Objective, HaloMap Map);

/// <summary>The objectives and maps ticked for a single team size.</summary>
public sealed class SizeSelection
{
	public HashSet<string> Objectives { get; init; } = [];

	public HashSet<string> Maps { get; init; } = [];

	public SizeSelection Clone() => new()
	{
		Objectives = [.. Objectives],
		Maps = [.. Maps]
	};
}

/// <summary>
/// A saved preset: which team sizes are in the search, and what is ticked inside each one.
/// A size missing from <see cref="Selections"/> falls back to everything that fits it.
/// </summary>
public sealed class MatchmakingLibrary
{
	public required string Name { get; init; }

	public required HashSet<string> SizesOn { get; init; }

	public Dictionary<string, SizeSelection>? Selections { get; init; }

	/// <summary>Expands the preset into a selection for every team size, filling the gaps.</summary>
	public Dictionary<string, SizeSelection> Expand()
	{
		Dictionary<string, SizeSelection> expanded = [];

		foreach (TeamSize size in MatchmakingCatalog.Sizes)
			expanded[size.Key] = Selections is not null && Selections.TryGetValue(size.Key, out SizeSelection? seeded)
				? seeded.Clone()
				: MatchmakingCatalog.FullSelection(size.Key);

		return expanded;
	}

	/// <summary>The team sizes this preset covers, for the one-line summary on its chip.</summary>
	public string Summary => string.Join(" · ", MatchmakingCatalog.Sizes
		.Where(size => SizesOn.Contains(size.Key))
		.Select(size => size.Key));
}
