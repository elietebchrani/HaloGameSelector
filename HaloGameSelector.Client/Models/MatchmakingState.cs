namespace HaloGameSelector.Client.Models;

/// <summary>
/// Everything the selector remembers, plus the moves the player can make. The board
/// component owns one instance and re-renders on <see cref="Changed"/>, so the panels
/// below it can call a method here instead of forwarding a dozen event callbacks.
/// </summary>
public sealed class MatchmakingState : IDisposable
{
	/// <summary>How long a search runs before it claims to have found a game.</summary>
	private const int MatchFoundAfterSeconds = 12;

	private readonly List<MatchmakingLibrary> libraries = [.. MatchmakingCatalog.Libraries];
	private Timer? timer;

	public MatchmakingState()
	{
		Apply(libraries[0]);
		Reroll();
	}

	/// <summary>Raised after any move, so the owning component can re-render.</summary>
	public event Action? Changed;

	public MatchMode Mode { get; private set; } = MatchMode.Unranked;

	public IReadOnlyList<MatchmakingLibrary> Libraries => libraries;

	public string ActiveLibrary { get; private set; } = string.Empty;

	/// <summary>True once the ticks no longer match the library they were loaded from.</summary>
	public bool Dirty { get; private set; }

	/// <summary>The team sizes included in the search.</summary>
	public HashSet<string> SizesOn { get; private set; } = [];

	/// <summary>The team size whose objectives and maps are on screen.</summary>
	public string ActiveTab { get; private set; } = string.Empty;

	private Dictionary<string, SizeSelection> selections = [];

	public bool Searching { get; private set; }

	public int Elapsed { get; private set; }

	public Roll? Roll { get; private set; }

	// Derived ------------------------------------------------------------------

	public SizeSelection Current => selections[ActiveTab];

	public IEnumerable<TeamSize> ActiveSizes =>
		MatchmakingCatalog.Sizes.Where(size => SizesOn.Contains(size.Key));

	public TeamSize? ActiveSize => MatchmakingCatalog.SizeByKey(ActiveTab);

	/// <summary>True when the visible team size is not part of the search, which greys it out.</summary>
	public bool ActiveTabDisabled => !SizesOn.Contains(ActiveTab);

	public IReadOnlyList<Objective> ActiveObjectives => [.. MatchmakingCatalog.ObjectivesFor(ActiveTab)];

	public IReadOnlyList<HaloMap> ActiveMaps => [.. MatchmakingCatalog.MapsFor(ActiveTab)];

	/// <summary>Ticked objectives across every team size in the search.</summary>
	public int TotalObjectives => ActiveSizes
		.Sum(size => MatchmakingCatalog.ObjectivesFor(size.Key)
			.Count(objective => selections[size.Key].Objectives.Contains(objective.Key)));

	/// <summary>Ticked maps across every team size in the search.</summary>
	public int TotalMaps => ActiveSizes
		.Sum(size => MatchmakingCatalog.MapsFor(size.Key)
			.Count(map => selections[size.Key].Maps.Contains(map.Key)));

	/// <summary>Whether the search has anything at all to look for.</summary>
	public bool CanSearch => SizesOn.Count > 0;

	public bool MatchFound => Elapsed >= MatchFoundAfterSeconds;

	// Mode ---------------------------------------------------------------------

	public void SetMode(MatchMode mode)
	{
		Mode = mode;
		StopSearch();
		Notify();
	}

	// Libraries ----------------------------------------------------------------

	public void PickLibrary(MatchmakingLibrary library)
	{
		Apply(library);
		Notify();
	}

	/// <summary>Stores the current ticks as a new library and switches to it.</summary>
	public void SaveLibrary()
	{
		MatchmakingLibrary saved = new()
		{
			Name = $"Library {libraries.Count + 1}",
			SizesOn = [.. SizesOn],
			Selections = selections.ToDictionary(entry => entry.Key, entry => entry.Value.Clone())
		};

		libraries.Add(saved);
		ActiveLibrary = saved.Name;
		Dirty = false;
		Notify();
	}

	// Team sizes ---------------------------------------------------------------

	/// <summary>Adds or removes a team size from the search, and brings it on screen.</summary>
	public void ToggleSize(string sizeKey)
	{
		if (!SizesOn.Remove(sizeKey))
			SizesOn.Add(sizeKey);

		ActiveTab = sizeKey;
		Dirty = true;
		Notify();
	}

	public void SelectTab(string sizeKey)
	{
		ActiveTab = sizeKey;
		Notify();
	}

	public void EnableActiveTab()
	{
		SizesOn.Add(ActiveTab);
		Dirty = true;
		Notify();
	}

	// Objectives and maps ------------------------------------------------------

	public void ToggleObjective(string objectiveKey) => Mutate(selection =>
	{
		if (!selection.Objectives.Remove(objectiveKey))
			selection.Objectives.Add(objectiveKey);
	});

	public void AllObjectives() => Mutate(selection =>
	{
		selection.Objectives.Clear();
		selection.Objectives.UnionWith(ActiveObjectives.Select(objective => objective.Key));
	});

	public void NoObjectives() => Mutate(selection => selection.Objectives.Clear());

	public void ToggleMap(string mapKey) => Mutate(selection =>
	{
		if (!selection.Maps.Remove(mapKey))
			selection.Maps.Add(mapKey);
	});

	public void AllMaps() => Mutate(selection =>
	{
		selection.Maps.Clear();
		selection.Maps.UnionWith(ActiveMaps.Select(map => map.Key));
	});

	public void NoMaps() => Mutate(selection => selection.Maps.Clear());

	// Random game --------------------------------------------------------------

	/// <summary>Rolls one game out of every team size, mode and map.</summary>
	public void Reroll()
	{
		TeamSize size = Pick(MatchmakingCatalog.Sizes);

		Roll = new(
			size,
			Pick([.. MatchmakingCatalog.ObjectivesFor(size.Key)]),
			Pick([.. MatchmakingCatalog.MapsFor(size.Key)]));

		StopSearch();
		Notify();
	}

	// Searching ----------------------------------------------------------------

	public void StartSearch()
	{
		if (Mode == MatchMode.Unranked && !CanSearch)
			return;

		timer?.Dispose();
		Searching = true;
		Elapsed = 0;

		// Fires on a thread pool thread; the board marshals back onto the renderer.
		timer = new Timer(_ =>
		{
			Elapsed++;
			Notify();
		}, null, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1));

		Notify();
	}

	public void CancelSearch()
	{
		StopSearch();
		Notify();
	}

	public void Dispose() => timer?.Dispose();

	// Internals ----------------------------------------------------------------

	private void Apply(MatchmakingLibrary library)
	{
		SizesOn = [.. library.SizesOn];
		selections = library.Expand();
		ActiveLibrary = library.Name;
		Dirty = false;

		// Land on a size the library actually uses, so the grid below is never empty.
		ActiveTab = MatchmakingCatalog.Sizes.FirstOrDefault(size => SizesOn.Contains(size.Key))?.Key
			?? MatchmakingCatalog.Sizes[0].Key;
	}

	private void Mutate(Action<SizeSelection> change)
	{
		change(Current);
		Dirty = true;
		Notify();
	}

	private void StopSearch()
	{
		timer?.Dispose();
		timer = null;
		Searching = false;
		Elapsed = 0;
	}

	private static T Pick<T>(IReadOnlyList<T> items) => items[Random.Shared.Next(items.Count)];

	private void Notify() => Changed?.Invoke();
}
