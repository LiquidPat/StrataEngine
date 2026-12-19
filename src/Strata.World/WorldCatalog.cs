using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Strata.World;

public readonly record struct StaticBox(Vector3 Position, Vector3 Size, uint Color);
public sealed record RegionData(RegionId Id, string Name, uint FloorColor, IReadOnlyList<StaticBox> StaticBoxes);
public readonly record struct WorldObjectDefinition(int Id, WorldPosition Position, Vector3 Velocity, uint Color);

/// <summary>Indexes authored region files without reading their geometry until requested.</summary>
public sealed class WorldCatalog
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };
    private readonly Dictionary<RegionId, string> files = new();
    public IReadOnlyCollection<RegionId> Regions => files.Keys;
    public IReadOnlyList<WorldObjectDefinition> Objects { get; }

    public WorldCatalog(string directory)
    {
        foreach (string file in Directory.EnumerateFiles(Path.Combine(directory, "regions"), "*.json"))
        {
            string[] name = Path.GetFileNameWithoutExtension(file).Split('_');
            if (name.Length != 2 || !int.TryParse(name[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int x)
                || !int.TryParse(name[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int z))
                throw new InvalidDataException($"Invalid region filename: {file}.");
            if (!files.TryAdd(new RegionId(x, z), file))
                throw new InvalidDataException($"Duplicate region {x},{z}.");
        }
        if (files.Count == 0)
            throw new InvalidDataException("The world must contain at least one authored region.");

        var manifest = Read<WorldFile>(Path.Combine(directory, "objects.json"));
        var objects = new List<WorldObjectDefinition>();
        var ids = new HashSet<int>();
        foreach (var spawn in manifest.Objects ?? throw new InvalidDataException("Missing objects array."))
        {
            var region = new RegionId(spawn.RegionX, spawn.RegionZ);
            var position = ReadVector(spawn.Position);
            if (spawn.Id < 0 || !ids.Add(spawn.Id) || !Contains(region) || position.X < 0 || position.X >= RegionId.Size ||
                position.Z < 0 || position.Z >= RegionId.Size || position.Y < 0.5f)
                throw new InvalidDataException($"Invalid or duplicate object {spawn.Id} in region {region}.");
            objects.Add(new WorldObjectDefinition(spawn.Id, WorldPosition.FromLocal(region, position),
                spawn.Velocity is null ? Vector3.Zero : ReadVector(spawn.Velocity), ReadColor(spawn.Color)));
        }
        Objects = objects.AsReadOnly();
    }

    public bool Contains(RegionId id) => files.ContainsKey(id);

    public IEnumerable<RegionId> Query(RegionId minimum, RegionId maximum)
    {
        if (minimum.X > maximum.X || minimum.Z > maximum.Z)
            throw new ArgumentException("Invalid region query bounds.");
        long width = (long)maximum.X - minimum.X + 1;
        long depth = (long)maximum.Z - minimum.Z + 1;
        if (width > files.Count || depth > files.Count || width * depth > files.Count)
        {
            foreach (var id in files.Keys)
                if (id.X >= minimum.X && id.X <= maximum.X && id.Z >= minimum.Z && id.Z <= maximum.Z)
                    yield return id;
            yield break;
        }
        for (long z = minimum.Z; z <= maximum.Z; z++)
        for (long x = minimum.X; x <= maximum.X; x++)
        {
            var id = new RegionId((int)x, (int)z);
            if (Contains(id)) yield return id;
        }
    }

    public RegionData LoadRegion(RegionId id)
    {
        var file = Read<RegionFile>(files[id]);
        if (string.IsNullOrWhiteSpace(file.Name) || file.Statics is null)
            throw new InvalidDataException($"Region {id} needs a name and a statics array.");
        var boxes = new List<StaticBox>();
        foreach (var box in file.Statics)
        {
            var position = ReadVector(box.Position);
            var size = ReadVector(box.Size);
            var min = position - size / 2;
            var max = position + size / 2;
            if (size.X <= 0 || size.Y <= 0 || size.Z <= 0 || min.X < 0 || min.Z < 0 || min.Y < 0 ||
                max.X > RegionId.Size || max.Z > RegionId.Size || max.Y > RegionId.Size)
                throw new InvalidDataException($"Static box lies outside region {id}.");
            boxes.Add(new StaticBox(position, size, ReadColor(box.Color)));
        }
        return new RegionData(id, file.Name, ReadColor(file.FloorColor), boxes.AsReadOnly());
    }

    private static T Read<T>(string file) => JsonSerializer.Deserialize<T>(File.ReadAllText(file), JsonOptions)
        ?? throw new InvalidDataException($"Empty content file {file}.");

    private static Vector3 ReadVector(float[]? values)
    {
        if (values is not { Length: 3 } || values.Any(value => !float.IsFinite(value)))
            throw new InvalidDataException("Expected three finite vector components.");
        return new Vector3(values[0], values[1], values[2]);
    }

    private static uint ReadColor(string? color)
    {
        if (color is not { Length: 7 } || color[0] != '#' ||
            !uint.TryParse(color.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint value))
            throw new InvalidDataException("Expected a CSS-style #RRGGBB color.");
        return value;
    }

    private sealed record WorldFile(SpawnFile[]? Objects);
    private sealed record SpawnFile(int Id, int RegionX, int RegionZ, float[] Position, string Color, float[]? Velocity = null);
    private sealed record RegionFile(string Name, string FloorColor, StaticFile[]? Statics);
    private sealed record StaticFile(float[] Position, float[] Size, string Color);
}
