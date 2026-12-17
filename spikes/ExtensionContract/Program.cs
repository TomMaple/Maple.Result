// Spike of #390: the checks. Exits with 0 when every check passes. Not merged.

using ExtensionContract;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

var failures = 0;

void Check(string name, bool condition)
{
    Console.WriteLine($"{(condition ? "PASS" : "FAIL")}  {name}");
    if (!condition)
        failures++;
}

// 1. Default implementations of the static and instance members, through the JSON helper.
var quota = new QuotaDetails(100, 0);
IErrorExtension quotaAsItem = quota;
var written = quotaAsItem.Write();

Check("JSON helper: Write() gives the JSON of the item", written == """{"Limit":100,"Remaining":0}""");
Check("JSON helper: WritesJson is true", quotaAsItem.WritesJson);
Check("JSON helper: TryRead gives the item back", Read<QuotaDetails>(written) == quota);
Check("JSON helper: TryRead of a broken value gives false and does not throw", Read<QuotaDetails>("{\"Limit\":") is null);
Check("JSON helper: TryRead of a value of another shape gives false", Read<QuotaDetails>("[1,2]") is null);
Check("JSON helper: TryRead of null gives false", Read<QuotaDetails>(null) is null);

// 2. A public item: its members, and the way back from raw members.
IPublicErrorExtension quotaAsPublic = quota;
var members = quotaAsPublic.GetMembers();

Check("Public item: one member with the declared name", members.Count == 1 && members.ContainsKey("quota"));
Check("Public item: the value is a JsonElement", members["quota"] is JsonElement { ValueKind: JsonValueKind.Object });
Check("Public item: TryReadMembers gives the item back", ReadMembers<QuotaDetails>(members) == quota);
Check("Public item: TryReadMembers without the member gives false", ReadMembers<QuotaDetails>(new Dictionary<string, object?>()) is null);

// 3. An item with the base contract and its own encoding.
var marker = new LegacyMarker(100, 0);
IErrorExtension markerAsItem = marker;

Check("Base contract: Write() gives the text of the item", markerAsItem.Write() == "100;0");
Check("Base contract: WritesJson is false by default", !markerAsItem.WritesJson);
Check("Base contract: TryRead gives the item back", Read<LegacyMarker>("100;0") == marker);
Check("Base contract: an internal item is not a public item", markerAsItem is not IPublicErrorExtension);

// 4. The collection: one instance per type, and the order of addition.
var collection = ErrorExtensionCollection.Empty
    .With(new QuotaDetails(1, 1))
    .With(marker)
    .With(quota);

Check("Collection: With replaces the instance of the type", collection.TryGet<QuotaDetails>(out var found) && found == quota);
Check("Collection: TryGet gives the same instance, with no parsing", ReferenceEquals(found, quota));
Check("Collection: the order of addition is kept, a replaced item moves to the end",
    collection.Items.Select(item => item.GetType().Name).SequenceEqual(["LegacyMarker", "QuotaDetails"]));
Check("Collection: TryGet of a type that is not there gives false", !ErrorExtensionCollection.Empty.TryGet<QuotaDetails>(out _));

// 5. The round trip with nothing registered: typing on demand.
var payload = collection.WriteJson();
Console.WriteLine($"      payload: {payload}");

var read = ErrorExtensionCollection.ReadJson(payload);

Check("Payload: $json holds JSON, not an escaped string", payload.Contains("""$json":{"Limit":100"""));
Check("Payload: $text holds the opaque value", payload.Contains("""$text":"100;0"""));
Check("On demand: nothing is typed by the read", !read.Items.Any() && read.Unresolved.Count == 2);
Check("On demand: TryGet types the JSON item", read.TryGet<QuotaDetails>(out var readQuota) && readQuota == quota);
Check("On demand: TryGet types the opaque item", read.TryGet<LegacyMarker>(out var readMarker) && readMarker == marker);
Check("On demand: an unresolved collection is written back unchanged", read.WriteJson() == payload);

// 6. Equality across the typed and the unresolved form.
Check("Equality: typed equals unresolved", collection.Equals(read) && read.Equals(collection));
Check("Equality: the hash codes are equal", collection.GetHashCode() == read.GetHashCode());
Check("Equality: an indented payload is the same value",
    ErrorExtensionCollection.ReadJson(collection.WriteJson(indented: true)).Equals(collection));
Check("Equality: another value is not equal", !collection.With(new QuotaDetails(100, 1)).Equals(read));
Check("Equality: a missing item is not equal", !ErrorExtensionCollection.Empty.With(quota).Equals(read));

// 7. Registration: typed while the payload is read, and never a throw.
var registry = new ExtensionRegistry().Add<QuotaDetails>();
var registered = ErrorExtensionCollection.ReadJson(payload, registry);

Check("Registered: the registered type is typed by the read", registered.Items.Single() is QuotaDetails);
Check("Registered: the other type stays unresolved", registered.Unresolved.Single().TypeName == typeof(LegacyMarker).FullName);
Check("Registered: a response writer sees the public members",
    registered.Items.OfType<IPublicErrorExtension>().Single().GetMembers().ContainsKey("quota"));
Check("Registered: equal to the typed and to the unresolved form", registered.Equals(collection) && registered.Equals(read));

var broken = payload.Replace("\"Limit\":100", "\"Limit\":\"many\"", StringComparison.Ordinal);
var brokenRead = ErrorExtensionCollection.ReadJson(broken, registry);

Check("Registered: a value that cannot be read stays unresolved, nothing throws", !brokenRead.Items.Any() && brokenRead.Unresolved.Count == 2);
Check("Registered: TryGet of that entry gives false", !brokenRead.TryGet<QuotaDetails>(out _));
Check("Registered: the entry is written back unchanged", brokenRead.WriteJson() == broken);

// 8. A type name that this process does not know.
var unknown = payload.Replace(typeof(LegacyMarker).FullName!, "OtherApp.Unknown", StringComparison.Ordinal);
var unknownRead = ErrorExtensionCollection.ReadJson(unknown, registry);

Check("Unknown type: kept, and written back unchanged", unknownRead.WriteJson().Contains("OtherApp.Unknown") && unknownRead.Unresolved.Count == 1);

// 9. A problem details body: raw members, typed on demand by the public item.
var body = """{"type":"about:blank","quota":{"Limit":100,"Remaining":0},"traceId":"abc"}""";
var raw = new Dictionary<string, object?>();
using (var document = JsonDocument.Parse(body))
{
    foreach (var member in document.RootElement.EnumerateObject())
        raw[member.Name] = member.Value.Clone();
}

var fromBody = ErrorExtensionCollection.Empty.WithRawMembers(raw);

Check("Raw members: TryGet of the type gives false, there is no entry of the type", !fromBody.TryGet<QuotaDetails>(out _));
Check("Raw members: the public item is typed from its member", fromBody.TryGetPublic<QuotaDetails>(out var fromRaw) && fromRaw == quota);

Console.WriteLine(failures == 0 ? "All checks passed." : $"{failures} check(s) failed.");

return failures == 0 ? 0 : 1;

static T? Read<T>(string? value)
    where T : class, IErrorExtension<T>
{
    return T.TryRead(value, out var item)
        ? item
        : null;
}

static T? ReadMembers<T>(IReadOnlyDictionary<string, object?> members)
    where T : class, IPublicErrorExtension<T>
{
    return T.TryReadMembers(members, out var item)
        ? item
        : null;
}

/// <summary>An item with the JSON helper: two members, and everything else comes from the interface.</summary>
public sealed record QuotaDetails(int Limit, int Remaining) : IPublicJsonErrorExtension<QuotaDetails>
{
    public static JsonTypeInfo<QuotaDetails> JsonTypeInfo => SpikeJsonContext.Default.QuotaDetails;

    public static string MemberName => "quota";
}

/// <summary>An internal item with the base contract and its own encoding.</summary>
public sealed record LegacyMarker(int Limit, int Remaining) : IErrorExtension<LegacyMarker>
{
    public string Write() => $"{Limit};{Remaining}";

    public static bool TryRead(string? value, [NotNullWhen(true)] out LegacyMarker? item)
    {
        item = null;

        var parts = value?.Split(';');
        if (parts is not { Length: 2 } || !int.TryParse(parts[0], out var limit) || !int.TryParse(parts[1], out var remaining))
            return false;

        item = new LegacyMarker(limit, remaining);

        return true;
    }
}

[JsonSerializable(typeof(QuotaDetails))]
internal sealed partial class SpikeJsonContext : JsonSerializerContext;
