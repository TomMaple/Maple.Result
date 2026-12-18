// Spike of #390: the contract of the extension items of #389, with stand-in types. Not merged.

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace ExtensionContract;

/// <summary>What the collection stores and enumerates: the instance members of every item.</summary>
public interface IErrorExtension
{
    /// <summary>The written value, in any format; the item owns its encoding.</summary>
    string? Write();

    /// <summary>Whether <see cref="Write" /> returns JSON text (<c>$json</c>) or an opaque text (<c>$text</c>).</summary>
    bool WritesJson => false;
}

/// <summary>Every item: membership, and the round trip between .NET processes.</summary>
public interface IErrorExtension<TSelf> : IErrorExtension
    where TSelf : class, IErrorExtension<TSelf>
{
    static abstract bool TryRead(string? value, [NotNullWhen(true)] out TSelf? item);

    /// <summary>From the raw members of a problem details body; an item that is not public reads nothing.</summary>
    static virtual bool TryReadMembers(IReadOnlyDictionary<string, object?> members, [NotNullWhen(true)] out TSelf? item)
    {
        item = default;
        return false;
    }
}

/// <summary>Opt-in: the item appears in the public representation (problem details).</summary>
public interface IPublicErrorExtension
{
    IReadOnlyDictionary<string, object?> GetMembers();
}

public interface IPublicErrorExtension<TSelf> : IErrorExtension<TSelf>, IPublicErrorExtension
    where TSelf : class, IPublicErrorExtension<TSelf>
{
    // Reabstraction: a public item has to say how it is read from its members.
    static abstract bool IErrorExtension<TSelf>.TryReadMembers(IReadOnlyDictionary<string, object?> members, [NotNullWhen(true)] out TSelf? item);
}

/// <summary>The JSON helper: an item names its type info, and the members of the contract are derived from it.</summary>
public interface IJsonErrorExtension<TSelf> : IErrorExtension<TSelf>
    where TSelf : class, IJsonErrorExtension<TSelf>
{
    static abstract JsonTypeInfo<TSelf> JsonTypeInfo { get; }

    string? IErrorExtension.Write()
    {
        return JsonSerializer.Serialize((TSelf)this, TSelf.JsonTypeInfo);
    }

    bool IErrorExtension.WritesJson => true;

    static bool IErrorExtension<TSelf>.TryRead(string? value, [NotNullWhen(true)] out TSelf? item)
    {
        item = default;
        if (value is null)
            return false;

        try
        {
            item = JsonSerializer.Deserialize(value, TSelf.JsonTypeInfo);
        }
        catch (JsonException)
        {
            // An item never makes a read throw: the entry stays unresolved.
        }

        return item is not null;
    }
}

/// <summary>The JSON helper of a public item: it also names its member.</summary>
public interface IPublicJsonErrorExtension<TSelf> : IJsonErrorExtension<TSelf>, IPublicErrorExtension<TSelf>
    where TSelf : class, IPublicJsonErrorExtension<TSelf>
{
    static abstract string MemberName { get; }

    IReadOnlyDictionary<string, object?> IPublicErrorExtension.GetMembers()
    {
        var element = JsonSerializer.SerializeToElement((TSelf)this, TSelf.JsonTypeInfo);

        return new Dictionary<string, object?> { [TSelf.MemberName] = element };
    }

    static bool IErrorExtension<TSelf>.TryReadMembers(IReadOnlyDictionary<string, object?> members, [NotNullWhen(true)] out TSelf? item)
    {
        item = default;
        if (!members.TryGetValue(TSelf.MemberName, out var value) || value is not JsonElement element)
            return false;

        try
        {
            item = element.Deserialize(TSelf.JsonTypeInfo);
        }
        catch (JsonException)
        {
        }

        return item is not null;
    }
}
