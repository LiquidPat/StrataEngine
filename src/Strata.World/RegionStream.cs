namespace Strata.World;

/// <summary>Loads requested authored data and discards regions no longer resident.</summary>
public sealed class RegionStream(WorldCatalog catalog)
{
    private Dictionary<RegionId, RegionData> loaded = new();
    public IReadOnlyDictionary<RegionId, RegionData> Loaded => loaded;
    public long Loads { get; private set; }
    public long Unloads { get; private set; }

    public void SetRegions(IEnumerable<RegionId> requested) => Commit(Prepare(requested));

    internal Change Prepare(IEnumerable<RegionId> requested)
    {
        var wanted = requested.Where(catalog.Contains).ToHashSet();
        if (wanted.SetEquals(loaded.Keys)) return new Change(loaded, 0, 0);
        var replacement = new Dictionary<RegionId, RegionData>(wanted.Count);
        int loads = 0;
        foreach (var id in wanted.OrderBy(id => id.X).ThenBy(id => id.Z))
        {
            if (loaded.TryGetValue(id, out var region))
                replacement.Add(id, region);
            else
            {
                replacement.Add(id, catalog.LoadRegion(id));
                loads++;
            }
        }
        return new Change(replacement, loads, loaded.Count - (wanted.Count - loads));
    }

    internal void Commit(Change change)
    {
        // All reads and validation succeeded before replacing the old resident set.
        Unloads += change.Unloads;
        Loads += change.Loads;
        loaded = change.Regions;
    }

    internal sealed record Change(Dictionary<RegionId, RegionData> Regions, int Loads, int Unloads);
}
