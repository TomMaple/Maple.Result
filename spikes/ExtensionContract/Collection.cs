// Spike of #390: a stand-in for ErrorExtensionCollection and for the converters. Not merged.

using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;

namespace ExtensionContract;

/// <summary>What a converter read and no code has typed yet: the type name, the kind and the value.</summary>
public sealed record UnresolvedEntry(string TypeName, bool IsJson, string? Value);

/// <summary>The types that a converter types while it reads; without one, every entry stays unresolved.</summary>
public sealed class ExtensionRegistry
{
    private readonly Dictionary<string, Func<string?, IErrorExtension?>> _readers = new(StringComparer.Ordinal);

    public ExtensionRegistry Add<T>()
        where T : IErrorExtension<T>
    {
        _readers[typeof(T).FullName!] = static value => T.TryRead(value, out var item)
            ? item
            : null;

        return this;
    }

    internal IErrorExtension? TryRead(UnresolvedEntry entry)
    {
        return _readers.TryGetValue(entry.TypeName, out var reader)
            ? reader(entry.Value)
            : null;
    }
}

/// <summary>Typed items by type, unresolved entries by type name, raw members by member name; the order of addition is kept.</summary>
public sealed class ErrorExtensionCollection : IEquatable<ErrorExtensionCollection>
{
    public static readonly ErrorExtensionCollection Empty = new([], [], new Dictionary<string, object?>());

    private readonly List<(string TypeName, IErrorExtension Item)> _typed;
    private readonly List<UnresolvedEntry> _unresolved;
    private readonly IReadOnlyDictionary<string, object?> _rawMembers;

    private ErrorExtensionCollection(List<(string, IErrorExtension)> typed, List<UnresolvedEntry> unresolved,
        IReadOnlyDictionary<string, object?> rawMembers)
    {
        _typed = typed;
        _unresolved = unresolved;
        _rawMembers = rawMembers;
    }

    public IEnumerable<IErrorExtension> Items => _typed.Select(entry => entry.Item);

    public IReadOnlyList<UnresolvedEntry> Unresolved => _unresolved;

    public ErrorExtensionCollection With<T>(T item)
        where T : IErrorExtension<T>
    {
        var name = typeof(T).FullName!;
        var typed = _typed.Where(entry => entry.TypeName != name).ToList();
        typed.Add((name, item));

        var unresolved = _unresolved.Where(entry => entry.TypeName != name).ToList();

        return new ErrorExtensionCollection(typed, unresolved, _rawMembers);
    }

    public ErrorExtensionCollection WithRawMembers(IReadOnlyDictionary<string, object?> members)
    {
        return new ErrorExtensionCollection(_typed, _unresolved, members);
    }

    public bool TryGet<T>([NotNullWhen(true)] out T? item)
        where T : IErrorExtension<T>
    {
        var name = typeof(T).FullName!;

        // Added in this process, or typed by a registered reader: the instance itself.
        foreach (var entry in _typed)
        {
            if (entry.TypeName == name)
            {
                item = (T)entry.Item;
                return true;
            }
        }

        // Read by a converter: the entry named after T, typed by T.
        foreach (var entry in _unresolved)
        {
            if (entry.TypeName == name)
                return T.TryRead(entry.Value, out item);
        }

        item = default;
        return false;
    }

    /// <summary>For a public item only: also from the raw members of a problem details body.</summary>
    public bool TryGetPublic<T>([NotNullWhen(true)] out T? item)
        where T : IErrorExtension<T>, IPublicErrorExtension<T>
    {
        return TryGet(out item) || T.TryReadMembers(_rawMembers, out item);
    }

    #region the stand-in for a converter

    public string WriteJson(bool indented = false)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = indented }))
        {
            writer.WriteStartArray();

            foreach (var (typeName, item) in _typed)
                WriteEntry(writer, new UnresolvedEntry(typeName, item.WritesJson, item.Write()));

            foreach (var entry in _unresolved)
                WriteEntry(writer, entry);

            writer.WriteEndArray();
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }

    public static ErrorExtensionCollection ReadJson(string json, ExtensionRegistry? registry = null)
    {
        var typed = new List<(string, IErrorExtension)>();
        var unresolved = new List<UnresolvedEntry>();

        using var document = JsonDocument.Parse(json);
        foreach (var element in document.RootElement.EnumerateArray())
        {
            var typeName = element.GetProperty("$type").GetString()!;
            var entry = element.TryGetProperty("$json", out var jsonValue)
                ? new UnresolvedEntry(typeName, true, jsonValue.GetRawText())
                : new UnresolvedEntry(typeName, false, element.GetProperty("$text").GetString());

            // A registered type is typed while the payload is read; when that fails, the entry stays unresolved.
            if (registry?.TryRead(entry) is { } item)
                typed.Add((typeName, item));
            else
                unresolved.Add(entry);
        }

        return new ErrorExtensionCollection(typed, unresolved, new Dictionary<string, object?>());
    }

    private static void WriteEntry(Utf8JsonWriter writer, UnresolvedEntry entry)
    {
        writer.WriteStartObject();
        writer.WriteString("$type", entry.TypeName);

        if (entry.IsJson)
        {
            writer.WritePropertyName("$json");
            writer.WriteRawValue(entry.Value!);
        }
        else
        {
            writer.WriteString("$text", entry.Value);
        }

        writer.WriteEndObject();
    }

    #endregion

    #region equality through the written values

    public bool Equals(ErrorExtensionCollection? other)
    {
        if (other is null)
            return false;

        var left = Written();
        var right = other.Written();
        if (left.Count != right.Count)
            return false;

        foreach (var (typeName, entry) in left)
        {
            if (!right.TryGetValue(typeName, out var otherEntry) || !ValueEquals(entry, otherEntry))
                return false;
        }

        return true;
    }

    public override bool Equals(object? obj) => Equals(obj as ErrorExtensionCollection);

    /// <summary>Only the type names: two JSON texts can be equal as JSON and differ as text.</summary>
    public override int GetHashCode()
    {
        var hashCode = 0;
        foreach (var typeName in Written().Keys)
            hashCode ^= StringComparer.Ordinal.GetHashCode(typeName);

        return hashCode;
    }

    private Dictionary<string, UnresolvedEntry> Written()
    {
        var written = new Dictionary<string, UnresolvedEntry>(StringComparer.Ordinal);
        foreach (var (typeName, item) in _typed)
            written[typeName] = new UnresolvedEntry(typeName, item.WritesJson, item.Write());

        foreach (var entry in _unresolved)
            written[entry.TypeName] = entry;

        return written;
    }

    private static bool ValueEquals(UnresolvedEntry left, UnresolvedEntry right)
    {
        if (left.IsJson != right.IsJson)
            return false;

        if (!left.IsJson || left.Value is null || right.Value is null)
            return string.Equals(left.Value, right.Value, StringComparison.Ordinal);

        if (string.Equals(left.Value, right.Value, StringComparison.Ordinal))
            return true;

        // The same JSON with other white space (e.g., an indented payload) is the same value.
        try
        {
            using var leftDocument = JsonDocument.Parse(left.Value);
            using var rightDocument = JsonDocument.Parse(right.Value);

            return JsonElement.DeepEquals(leftDocument.RootElement, rightDocument.RootElement);
        }
        catch (JsonException)
        {
            return false;
        }
    }

    #endregion
}
