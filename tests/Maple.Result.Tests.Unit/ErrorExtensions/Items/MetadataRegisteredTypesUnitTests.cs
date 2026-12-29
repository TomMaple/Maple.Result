// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Tests.Unit.TestingInfrastructure.Fakes;
using Maple.Results.Tests.Unit.TestingInfrastructure.TestData;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Sut = Maple.Results.Metadata;

namespace Maple.Results.Tests.Unit.ErrorExtensions.Items;

/// <summary>
///     The values of the types of an application: those of a <see cref="MetadataTypeRegistry" />, the enums, and the values of a type that
///     is not known.
/// </summary>
public sealed class MetadataRegisteredTypesUnitTests
{
    #region consts

    private const string BracketType = "Maple.Results.Tests.Unit.TestingInfrastructure.Fakes.Bracket`1";
    private const string MoneyType = "Maple.Results.Tests.Unit.TestingInfrastructure.Fakes.Money";
    private const string PlanType = "Maple.Results.Tests.Unit.TestingInfrastructure.Fakes.TariffPlan";

    #endregion

    #region GetValue

    [Fact]
    public void GetValue_NullRegistry_ThrowsArgumentNullException()
    {
        // Act
        var exception = Record.Exception(() => Sut.Empty.GetValue(null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("registry");
    }

    [Fact]
    public void GetValue_RegisteredTypes_GivesATextOrTheMembersOfTheJson()
    {
        // Arrange
        var sut = Sut.Empty.With("price", new Money(12.50m, "CAD")).With("plan", new TariffPlan("basic", 5)).With("version", new Version(1, 2));

        // Act
        var result = sut.GetValue(CreateRegistry());

        // Assert
        result["price"].ShouldBe("12.50 CAD");
        result["version"].ShouldBe("1.2");
        var plan = result["plan"].ShouldBeAssignableTo<IReadOnlyDictionary<string, object?>>()!;
        plan["Name"].ShouldBe("basic");
        plan["Limit"].ShouldBe(5L);
    }

    [Fact]
    public void GetValue_RegisteredTypesInAListAndADictionary_AreWritten()
    {
        // Arrange
        var sut = Sut.Empty
            .With("list", new List<Money> { new(1m, "CAD"), new(2m, "EUR") })
            .With("map", new Dictionary<string, Money> { ["a"] = new(3m, "USD") });

        // Act
        var result = sut.GetValue(CreateRegistry());

        // Assert
        result["list"].ShouldBeAssignableTo<IReadOnlyList<object?>>()!.ShouldBe(["1 CAD", "2 EUR"]);
        result["map"].ShouldBeAssignableTo<IReadOnlyDictionary<string, object?>>()!["a"].ShouldBe("3 USD");
    }

    [Fact]
    public void GetValue_TypeThatIsNotRegistered_LeavesTheValueOut()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100).With("uri", new Uri("https://example.com"));

        // Act
        var result = sut.GetValue(CreateRegistry());

        // Assert
        result.Keys.ShouldBe(["limit"]);
    }

    [Fact]
    public void GetValue_EnumWithoutOptions_GivesTheNumber()
    {
        // Arrange
        var sut = Sut.Empty.With("day", DayOfWeek.Friday);

        // Act
        var plain = sut.GetValue();
        var registered = sut.GetValue(CreateRegistry());

        // Assert
        plain["day"].ShouldBe(5L);
        registered["day"].ShouldBe(5L);
    }

    [Fact]
    public void GetValue_EnumWithDefaultOptions_GivesTheNumber()
    {
        // Arrange
        var sut = Sut.Empty.With("day", DayOfWeek.Friday);
        var options = new JsonSerializerOptions { TypeInfoResolver = new DefaultJsonTypeInfoResolver() };

        // Act
        var result = sut.GetValue(CreateRegistry(), options);

        // Assert
        result["day"].ShouldBe(5L);
    }

    [Fact]
    public void GetValue_EnumWithOptionsThatWriteText_GivesTheTextOfTheOptions()
    {
        // Arrange
        var sut = Sut.Empty.With("day", DayOfWeek.Friday).With("days", new[] { DayOfWeek.Monday });
        var options = CreateTextEnumOptions(new DefaultJsonTypeInfoResolver());

        // Act
        var result = sut.GetValue(CreateRegistry(), options);

        // Assert
        result["day"].ShouldBe("friday");
        result["days"].ShouldBeAssignableTo<IReadOnlyList<object?>>()!.ShouldBe(["monday"]);
    }

    [Fact]
    public void GetValue_EnumWithOptionsThatDoNotKnowTheType_GivesTheNumber()
    {
        // Arrange
        var sut = Sut.Empty.With("day", DayOfWeek.Friday);
        var options = new JsonSerializerOptions { TypeInfoResolver = MetadataValueJsonContext.Default };

        // Act
        var result = sut.GetValue(CreateRegistry(), options);

        // Assert
        result["day"].ShouldBe(5L);
    }

    [Fact]
    public void GetValue_EnumWhoseConverterThrows_LeavesTheValueOut()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 1).With("day", DayOfWeek.Friday);
        var options = new JsonSerializerOptions { TypeInfoResolver = new DefaultJsonTypeInfoResolver(), Converters = { new ThrowingDayConverter() } };

        // Act
        var result = sut.GetValue(CreateRegistry(), options);

        // Assert
        result.Keys.ShouldBe(["limit"]);
    }

    [Fact]
    public void GetValue_EnumWhoseConverterCannotBeCreated_LeavesTheValueOut()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 1).With("day", DayOfWeek.Friday);
        var options = new JsonSerializerOptions { TypeInfoResolver = new DefaultJsonTypeInfoResolver(), Converters = { new EmptyConverterFactory() } };

        // Act
        var result = sut.GetValue(CreateRegistry(), options);

        // Assert
        result.Keys.ShouldBe(["limit"]);
    }

    [Fact]
    public void GetValue_EnumWithOptionsWithoutAResolver_GivesTheTextOfTheOptions()
    {
        // Arrange
        var sut = Sut.Empty.With("day", DayOfWeek.Friday);
        var options = new JsonSerializerOptions { Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) } };

        // Act
        var result = sut.GetValue(CreateRegistry(), options);

        // Assert
        result["day"].ShouldBe("friday");
    }

    [Fact]
    public void GetValue_WriteEnumsAsNumbers_DoesNotChangeTheResponse()
    {
        // Arrange
        var sut = Sut.Empty.With("day", DayOfWeek.Friday);
        var registry = new MetadataTypeRegistry { WriteEnumsAsNumbers = true };
        var options = CreateTextEnumOptions(new DefaultJsonTypeInfoResolver());

        // Act
        var result = sut.GetValue(registry, options);

        // Assert
        result["day"].ShouldBe("friday");
    }

    [Fact]
    public void GetValue_RegisteredEnum_GivesTheTextOfItsFunction()
    {
        // Arrange
        var sut = Sut.Empty.With("day", DayOfWeek.Friday);
        var registry = new MetadataTypeRegistry().Register<DayOfWeek>(static _ => "fri", static _ => DayOfWeek.Friday);

        // Act
        var result = sut.GetValue(registry);

        // Assert
        result["day"].ShouldBe("fri");
    }

    [Fact]
    public void GetValue_UnresolvedValue_GivesItsText()
    {
        // Arrange
        Sut.TryRead(Member("plan", "Acme.Plan", "basic"), out var sut);

        // Act
        var result = sut!.GetValue();

        // Assert
        result["plan"].ShouldBe("basic");
    }

    [Fact]
    public void GetValue_FunctionThatThrows_LeavesTheValueOut()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 1).With("version", new Version(1, 2));
        var registry = new MetadataTypeRegistry().Register<Version>(static _ => throw new InvalidDataException(), Version.Parse);

        // Act
        var result = sut.GetValue(registry);

        // Assert
        result.Keys.ShouldBe(["limit"]);
    }

    [Fact]
    public void GetValue_JsonTypeWhoseConverterThrows_LeavesTheValueOut()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 1).With("day", DayOfWeek.Friday);
        var options = new JsonSerializerOptions { TypeInfoResolver = new DefaultJsonTypeInfoResolver(), Converters = { new ThrowingDayConverter() } };
        var typeInfo = (JsonTypeInfo<DayOfWeek>)options.GetTypeInfo(typeof(DayOfWeek));
        var registry = new MetadataTypeRegistry().Register(typeInfo);

        // Act
        var result = sut.GetValue(registry);

        // Assert
        result.Keys.ShouldBe(["limit"]);
    }

    #endregion

    #region TryRead

    [Fact]
    public void TryRead_NullRegistry_ThrowsArgumentNullException()
    {
        // Act
        var exception = Record.Exception(() => Sut.TryRead("{}", null!, out _));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("registry");
    }

    [Fact]
    public void TryRead_WrittenWithTheRegistry_GivesAnEqualItem()
    {
        // Arrange
        var registry = CreateRegistry();
        var item = Sut.Empty
            .With("limit", 100)
            .With("price", new Money(12.50m, "CAD"))
            .With("plan", new TariffPlan("basic", 5))
            .With("versions", new[] { new Version(1, 2), new Version(3, 4) });

        // Act
        var result = Sut.TryRead(item.Write(registry), registry, out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Values["price"].ShouldBe(new Money(12.50m, "CAD"));
        sut.Values["plan"].ShouldBe(new TariffPlan("basic", 5));
        sut.ShouldBe(item);
    }

    [Fact]
    public void TryRead_GenericAndNestedTypes_GivesAnEqualItem()
    {
        // Arrange
        var registry = CreateGenericRegistry();
        var item = Sut.Empty
            .With("limit", new Bracket<int>(5))
            .With("plan", new Bracket<TariffPlan>(new TariffPlan("basic", 5)))
            .With("label", new Bracket<int>.Label("low"));

        // Act
        var isRead = Sut.TryRead(item.Write(registry), registry, out var result);

        // Assert
        isRead.ShouldBeTrue();
        result.ShouldBe(item);
    }

    [Fact]
    public void TryRead_OtherTypeArgumentThanTheRegisteredOne_KeepsTheTypeNameAndTheText()
    {
        // Arrange
        const string TypeName = $"{BracketType}[System.String]";
        var text = Member("limit", TypeName, "5");

        // Act
        var isRead = Sut.TryRead(text, CreateGenericRegistry(), out var result);

        // Assert
        isRead.ShouldBeTrue();
        var value = result!.Values["limit"].ShouldBeOfType<UnresolvedMetadataValue>();
        value.TypeName.ShouldBe(TypeName);
        value.Text.ShouldBe("5");
    }

    [Fact]
    public void TryRead_TypeNameThatIsNotRegistered_KeepsTheTypeNameAndTheText()
    {
        // Act
        var result = Sut.TryRead(Member("plan", "Acme.Plan", "basic"), CreateRegistry(), out var sut);

        // Assert
        result.ShouldBeTrue();
        var value = sut!.Values["plan"].ShouldBeOfType<UnresolvedMetadataValue>();
        value.TypeName.ShouldBe("Acme.Plan");
        value.Text.ShouldBe("basic");
    }

    [Theory]
    [InlineData(MoneyType, "free")]
    [InlineData(PlanType, "not JSON")]
    [InlineData(PlanType, "null")]
    [InlineData("System.Version", "one")]
    public void TryRead_TextThatTheRegisteredTypeCannotRead_KeepsTheTypeNameAndTheText(string typeName, string text)
    {
        // Act
        var result = Sut.TryRead(Member("value", typeName, text), CreateRegistry(), out var sut);

        // Assert
        result.ShouldBeTrue();
        var value = sut!.Values["value"].ShouldBeOfType<UnresolvedMetadataValue>();
        value.TypeName.ShouldBe(typeName);
        value.Text.ShouldBe(text);
    }

    [Fact]
    public void TryRead_NotAJsonObject_ReturnsFalse()
    {
        // Act
        var result = Sut.TryRead("[1]", CreateRegistry(), out var sut);

        // Assert
        result.ShouldBeFalse();
        sut.ShouldBeNull();
    }

    #endregion

    #region Write

    [Fact]
    public void Write_NullRegistry_ThrowsArgumentNullException()
    {
        // Act
        var exception = Record.Exception(() => Sut.Empty.Write(null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("registry");
    }

    [Fact]
    public void Write_RegisteredParsableType_WritesTheTypeNameAndTheText()
    {
        // Arrange
        var sut = Sut.Empty.With("price", new Money(12.50m, "CAD"));

        // Act
        var result = sut.Write(CreateRegistry());

        // Assert
        result.ShouldBe(Member("price", MoneyType, "12.50 CAD"));
    }

    [Fact]
    public void Write_TypeRegisteredWithJsonTypeInfo_WritesTheJsonAsAText()
    {
        // Arrange
        var sut = Sut.Empty.With("plan", new TariffPlan("basic", 5));

        // Act
        var result = sut.Write(CreateRegistry());

        // Assert
        using var document = JsonDocument.Parse(result);
        var plan = document.RootElement.GetProperty("plan");
        plan.GetProperty("$type").GetString().ShouldBe(PlanType);
        plan.GetProperty("$text").GetString().ShouldBe("""{"Name":"basic","Limit":5}""");
    }

    [Fact]
    public void Write_RegisteredTypeWithoutTheRegistry_LeavesTheValueOut()
    {
        // Arrange
        var sut = Sut.Empty.With("price", new Money(12.50m, "CAD"));

        // Act
        var result = sut.Write();

        // Assert
        result.ShouldBe("{}");
    }

    [Fact]
    public void Write_DerivedTypeOfARegisteredType_LeavesTheValueOut()
    {
        // Arrange
        var sut = Sut.Empty.With("stream", new MemoryStream());
        var registry = new MetadataTypeRegistry().Register<Stream>(static _ => "stream", static _ => Stream.Null);

        // Act
        var result = sut.Write(registry);

        // Assert
        result.ShouldBe("{}");
    }

    [Fact]
    public void Write_RegisteredGenericType_WritesTheTypeNameWithItsTypeArguments()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", new Bracket<int>(5));

        // Act
        var result = sut.Write(CreateGenericRegistry());

        // Assert
        result.ShouldBe(Member("limit", $"{BracketType}[System.Int32]", "5"));
    }

    [Fact]
    public void Write_RegisteredNestedType_WritesTheTypeNameWithTheTypeThatContainsIt()
    {
        // Arrange
        var sut = Sut.Empty.With("label", new Bracket<int>.Label("low"));

        // Act
        var result = sut.Write(CreateGenericRegistry());

        // Assert
        result.ShouldBe(Member("label", $"{BracketType}+Label[System.Int32]", "low"));
    }

    [Fact]
    public void Write_OtherTypeArgumentThanTheRegisteredOne_LeavesTheValueOut()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", new Bracket<string>("5"));

        // Act
        var result = sut.Write(CreateGenericRegistry());

        // Assert
        result.ShouldBe("{}");
    }

    [Fact]
    public void Write_FunctionThatThrows_LeavesTheValueOut()
    {
        // Arrange
        var sut = Sut.Empty.With("version", new Version(1, 2));
        var registry = new MetadataTypeRegistry().Register<Version>(static _ => throw new InvalidDataException(), Version.Parse);

        // Act
        var result = sut.Write(registry);

        // Assert
        result.ShouldBe("{}");
    }

    [Fact]
    public void Write_FunctionThatReturnsNull_LeavesTheValueOut()
    {
        // Arrange
        var sut = Sut.Empty.With("version", new Version(1, 2));
        var registry = new MetadataTypeRegistry().Register<Version>(static _ => null!, Version.Parse);

        // Act
        var result = sut.Write(registry);

        // Assert
        result.ShouldBe("{}");
    }

    [Fact]
    public void Write_Enum_WritesTheNameWithAndWithoutARegistry()
    {
        // Arrange
        var sut = Sut.Empty.With("day", DayOfWeek.Friday);

        // Act
        var plain = sut.Write();
        var registered = sut.Write(CreateRegistry());

        // Assert
        plain.ShouldBe(Member("day", "System.DayOfWeek", "Friday"));
        registered.ShouldBe(plain);
    }

    [Fact]
    public void Write_EnumWithWriteEnumsAsNumbers_WritesTheNumber()
    {
        // Arrange
        var sut = Sut.Empty.With("day", DayOfWeek.Friday);
        var registry = new MetadataTypeRegistry { WriteEnumsAsNumbers = true };

        // Act
        var result = sut.Write(registry);

        // Assert
        result.ShouldBe(Member("day", "System.DayOfWeek", "5"));
    }

    [Fact]
    public void Write_UnresolvedValue_WritesItUnchanged()
    {
        // Arrange
        var text = Member("plan", "Acme.Plan", "basic");
        Sut.TryRead(text, out var sut);

        // Act
        var plain = sut!.Write();
        var registered = sut.Write(CreateRegistry());

        // Assert
        plain.ShouldBe(text);
        registered.ShouldBe(text);
    }

    [Fact]
    public void Write_UnresolvedValueOfAChangedError_KeepsTheTypeName()
    {
        // Arrange
        var typeName = ErrorExtensionCollection.GetTypeName<Sut>();
        var error = ErrorBuilder.Failure(ErrorUri.None, "Failed.")
            .SetUnresolved(typeName, Member("plan", "Acme.Plan", "basic"))
            .Build();

        // Act
        var changed = error.WithMetadata("unit", "reports");

        // Assert
        changed.Extensions.Entries[0].Value.ShouldBe("""{"plan":{"$type":"Acme.Plan","$text":"basic"},"unit":"reports"}""");
    }

    #endregion

    #region InternalMetadata

    [Fact]
    public void InternalMetadata_WrittenWithTheRegistry_IsReadAsAnEqualItem()
    {
        // Arrange
        var registry = CreateRegistry();
        var item = InternalMetadata.Empty.With("price", new Money(12.50m, "CAD"));

        // Act
        var text = item.Write(registry);
        var result = InternalMetadata.TryRead(text, registry, out var sut);

        // Assert
        text.ShouldBe(Member("price", MoneyType, "12.50 CAD"));
        result.ShouldBeTrue();
        sut.ShouldBe(item);
    }

    [Fact]
    public void InternalMetadata_NotAJsonObject_IsNotRead()
    {
        // Act
        var result = InternalMetadata.TryRead("[1]", CreateRegistry(), out var sut);

        // Assert
        result.ShouldBeFalse();
        sut.ShouldBeNull();
    }

    [Fact]
    public void InternalMetadata_NullRegistry_ThrowsArgumentNullException()
    {
        // Act
        var writeException = Record.Exception(() => InternalMetadata.Empty.Write(null!));
        var readException = Record.Exception(() => InternalMetadata.TryRead("{}", null!, out _));

        // Assert
        writeException.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("registry");
        readException.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("registry");
    }

    #endregion

    #region TryGetMetadata

    [Theory]
    [InlineData("Friday")]
    [InlineData("friday")]
    [InlineData("5")]
    [InlineData(5)]
    [InlineData(5L)]
    public void TryGetMetadata_NameOrNumberReadAsEnum_ReturnsValue(object stored)
    {
        // Arrange
        var sut = CreateError().WithMetadata("day", stored);

        // Act
        var found = sut.TryGetMetadata<DayOfWeek>("day", out var value);
        var nullableFound = sut.TryGetMetadata<DayOfWeek?>("day", out var nullable);

        // Assert
        found.ShouldBeTrue();
        value.ShouldBe(DayOfWeek.Friday);
        nullableFound.ShouldBeTrue();
        nullable.ShouldBe(DayOfWeek.Friday);
    }

    [Theory]
    [InlineData("Someday")]
    [InlineData("Monday, Tuesday")]
    [InlineData("")]
    [InlineData(2.5)]
    [InlineData(true)]
    [InlineData(99999999999L)]
    public void TryGetMetadata_ValueThatIsNotOfTheEnum_ReturnsFalse(object stored)
    {
        // Arrange
        var sut = CreateError().WithMetadata("day", stored);

        // Act
        var found = sut.TryGetMetadata<DayOfWeek>("day", out var value);

        // Assert
        found.ShouldBeFalse();
        value.ShouldBe(default);
    }

    [Fact]
    public void TryGetMetadata_FlagsAfterAnotherProcess_ReturnsAllOfThem()
    {
        // Arrange
        const FileAccess Access = FileAccess.Read | (FileAccess)4;
        var item = Sut.Empty.With("access", FileAccess.ReadWrite).With("undefined", Access).With("attributes", FileAttributes.Hidden | FileAttributes.System);
        Sut.TryRead(item.Write(), out var read);
        var sut = CreateError().With(read!);

        // Act
        sut.TryGetMetadata<FileAccess>("access", out var access);
        sut.TryGetMetadata<FileAccess>("undefined", out var undefined);
        sut.TryGetMetadata<FileAttributes>("attributes", out var attributes);

        // Assert
        access.ShouldBe(FileAccess.ReadWrite);
        undefined.ShouldBe(Access);
        attributes.ShouldBe(FileAttributes.Hidden | FileAttributes.System);
    }

    [Fact]
    public void TryGetMetadata_EnumReadAsText_ReturnsItsName()
    {
        // Arrange
        var sut = CreateError().WithMetadata("day", DayOfWeek.Friday);

        // Act
        var found = sut.TryGetMetadata<string>("day", out var value);

        // Assert
        found.ShouldBeTrue();
        value.ShouldBe("Friday");
    }

    [Fact]
    public void TryGetMetadata_UnresolvedValue_ReturnsItsText()
    {
        // Arrange
        Sut.TryRead(Member("id", "Acme.Id", "6f9619ff-8b86-d011-b42d-00c04fc964ff"), out var read);
        var sut = CreateError().With(read!);

        // Act
        var textFound = sut.TryGetMetadata<string>("id", out var text);
        var guidFound = sut.TryGetMetadata<Guid>("id", out var guid);
        var valueFound = sut.TryGetMetadata<UnresolvedMetadataValue>("id", out var value);

        // Assert
        textFound.ShouldBeTrue();
        text.ShouldBe("6f9619ff-8b86-d011-b42d-00c04fc964ff");
        guidFound.ShouldBeTrue();
        guid.ShouldBe(Guid.Parse("6f9619ff-8b86-d011-b42d-00c04fc964ff"));
        valueFound.ShouldBeTrue();
        value!.TypeName.ShouldBe("Acme.Id");
    }

    #endregion

    #region helper methods

    private static Error CreateError()
    {
        return Error.Failure(ErrorUri.None, "Failed.");
    }

    private static MetadataTypeRegistry CreateGenericRegistry()
    {
        return new MetadataTypeRegistry()
            .Register<Bracket<int>>(
                static bracket => bracket.Value.ToString(CultureInfo.InvariantCulture),
                static text => new Bracket<int>(int.Parse(text, CultureInfo.InvariantCulture)))
            .Register(MetadataValueJsonContext.Default.BracketTariffPlan)
            .Register<Bracket<int>.Label>(static label => label.Text, static text => new Bracket<int>.Label(text));
    }

    private static MetadataTypeRegistry CreateRegistry()
    {
        return new MetadataTypeRegistry()
            .Register<Money>()
            .Register(MetadataValueJsonContext.Default.TariffPlan)
            .Register<Version>(static version => version.ToString(), Version.Parse);
    }

    private static JsonSerializerOptions CreateTextEnumOptions(IJsonTypeInfoResolver resolver)
    {
        return new JsonSerializerOptions { TypeInfoResolver = resolver, Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) } };
    }

    private static string Member(string key, string typeName, string text)
    {
        return $$"""{"{{key}}":{{MetadataValueTestData.Typed(typeName, text)}}}""";
    }

    #endregion

    #region nested types

    private sealed class EmptyConverterFactory : JsonConverterFactory
    {
        public override bool CanConvert(Type typeToConvert)
        {
            return typeToConvert.IsEnum;
        }

        public override JsonConverter? CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            return null;
        }
    }

    private sealed class ThrowingDayConverter : JsonConverter<DayOfWeek>
    {
        public override DayOfWeek Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            throw new NotSupportedException();
        }

        public override void Write(Utf8JsonWriter writer, DayOfWeek value, JsonSerializerOptions options)
        {
            throw new InvalidDataException();
        }
    }

    #endregion
}
