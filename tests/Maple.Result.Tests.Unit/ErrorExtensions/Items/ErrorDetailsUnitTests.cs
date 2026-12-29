// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Helpers;
using System;
using System.Collections.Generic;
using System.Text.Json;
using Sut = Maple.Results.ErrorDetails;

namespace Maple.Results.Tests.Unit.ErrorExtensions.Items;

public sealed class ErrorDetailsUnitTests
{
    #region consts

    private static readonly ErrorDetail Email = new("#/email", "The email is required.");
    private static readonly ErrorDetail Name = new(null, "The name is too long.", new TemplatedMessage("name.tooLong", ("max", 50), ("unit", "characters")));

    #endregion

    #region Empty

    [Fact]
    public void Empty_Always_HasNoItems()
    {
        // Act
        var sut = Sut.Empty;

        // Assert
        sut.Items.ShouldBeEmpty();
        sut.Write().ShouldBe("[]");
    }

    #endregion

    #region Items

    [Fact]
    public void Items_CastToMutableList_CannotBeChanged()
    {
        // Arrange
        var sut = Sut.Empty.With(Email);

        // Act
        var exception = Record.Exception(() => ((IList<ErrorDetail>)sut.Items).Add(Name));

        // Assert
        exception.ShouldBeOfType<NotSupportedException>();
    }

    #endregion

    #region With

    [Fact]
    public void With_ErrorDetail_ReturnsACopyWithItAtTheEndAndLeavesTheItemUntouched()
    {
        // Arrange
        var sut = Sut.Empty.With(Email);

        // Act
        var result = sut.With(Name);

        // Assert
        result.Items.ShouldBe([Email, Name]);
        sut.Items.ShouldBe([Email]);
        Sut.Empty.Items.ShouldBeEmpty();
    }

    [Fact]
    public void With_SameErrorDetailTwice_KeepsBoth()
    {
        // Act
        var sut = Sut.Empty.With(Email).With(Email);

        // Assert
        sut.Items.Count.ShouldBe(2);
    }

    [Fact]
    public void With_Null_ThrowsArgumentNullException()
    {
        // Act
        var exception = Record.Exception(() => Sut.Empty.With(null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("errorDetail");
    }

    #endregion

    #region Write

    [Fact]
    public void Write_ErrorDetails_WritesThemInTheirOrderWithTheNamesOfTheFormat()
    {
        // Arrange
        var sut = Sut.Empty.With(Email).With(Name);

        // Act
        var result = sut.Write();

        // Assert
        result.ShouldBe(
            """[{"detail":"The email is required.","pointer":"#/email"},"""
            + """{"detail":"The name is too long.","detailTemplated":{"params":{"max":50,"unit":"characters"},"templateId":"name.tooLong"}}]""");
    }

    [Fact]
    public void Write_TemplateWithoutParameters_WritesItsIdentifierOnly()
    {
        // Arrange
        var sut = Sut.Empty.With(new ErrorDetail(null, "Required.", new TemplatedMessage("required")));

        // Act
        var result = sut.Write();

        // Assert
        result.ShouldBe("""[{"detail":"Required.","detailTemplated":{"templateId":"required"}}]""");
    }

    [Fact]
    public void Write_ParameterOfATypeThatAMetadataValueCannotHold_WritesItsInvariantText()
    {
        // Arrange
        var template = new TemplatedMessage("t", ("version", new Version(1, 2)), ("day", DayOfWeek.Friday), ("none", null), ("price", 1.5m));
        var sut = Sut.Empty.With(new ErrorDetail(null, "D", template));

        // Act
        var result = sut.Write();

        // Assert
        result.ShouldBe(
            """[{"detail":"D","detailTemplated":{"params":{"day":"Friday","none":null,"price":1.5,"version":"1.2"},"templateId":"t"}}]""");
    }

    // A number is written as the plain value that a response gets, so a large double has its digits and a small one its exponent.
    [Fact]
    public void Write_NumberParameters_WritesThemAsTheirPlainValues()
    {
        // Arrange
        var template = new TemplatedMessage("t", ("count", 3), ("price", 12.50m), ("large", 1E+20), ("tiny", 1E-30), ("ratio", 0.5f));
        var sut = Sut.Empty.With(new ErrorDetail(null, "D", template));

        // Act
        var result = sut.Write();

        // Assert
        const string ExpectedParameters = """{"count":3,"large":100000000000000000000,"price":12.50,"ratio":0.5,"tiny":1E-30}""";
        result.ShouldBe("""[{"detail":"D","detailTemplated":{"params":""" + ExpectedParameters + ""","templateId":"t"}}]""");
    }

    [Fact]
    public void Write_ErrorDetails_IsTheJsonOfItsValue()
    {
        // Arrange
        var template = new TemplatedMessage("t", ("id", Guid.Parse("6f9619ff-8b86-d011-b42d-00c04fc964ff")), ("tags", new[] { "a", "b" }), ("none", null));
        var sut = Sut.Empty.With(Email).With(Name).With(new ErrorDetail("#/id", "D", template));
        var errors = sut.GetValue();

        // Act
        var result = sut.Write();

        // Assert
        result.ShouldBe(MetadataValue.ToJson(errors));
    }

    [Theory]
    [InlineData(60, "[[")]
    [InlineData(61, "\"System.Object[]\"")]
    public void Write_ParameterNestedAsDeepAsAnItemWrites_WritesItOrItsText(int nestedLists, string expectedStart)
    {
        // Arrange
        object value = 1;

        for (var level = 0; level < nestedLists; level++)
            value = new[] { value };

        var template = new TemplatedMessage("t", ("deep", value));
        var sut = Sut.Empty.With(new ErrorDetail(null, "D", template));

        // Act
        var result = sut.Write();

        // Assert
        result.ShouldStartWith("""[{"detail":"D","detailTemplated":{"params":{"deep":""" + expectedStart);
    }

    #endregion

    #region TryRead

    [Fact]
    public void TryRead_WrittenText_ReadsTheSameErrorDetails()
    {
        // Arrange
        var written = Sut.Empty.With(Email).With(Name);

        // Act
        var result = Sut.TryRead(written.Write(), out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Items.Count.ShouldBe(2);
        sut.Items[0].ShouldBe(Email);
        sut.Items[1].PropertyPointer.ShouldBeNull();
        sut.Items[1].Detail.ShouldBe("The name is too long.");
        sut.Items[1].DetailTemplated!.TemplateId.ShouldBe("name.tooLong");
        sut.Items[1].DetailTemplated!.Parameters!["max"].ShouldBe(50L);
        sut.Items[1].DetailTemplated!.Parameters!["unit"].ShouldBe("characters");
        sut.Write().ShouldBe(written.Write());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t\r\n")]
    [InlineData("{}")]
    [InlineData("[")]
    [InlineData("[1]")]
    [InlineData("[{}]")]
    [InlineData("""[{"detail":" "}]""")]
    [InlineData("""[{"detail":5}]""")]
    [InlineData("""[{"detail":"D","pointer":"no pointer"}]""")]
    [InlineData("""[{"detail":"D","pointer":5}]""")]
    [InlineData("""[{"detail":"D","detailTemplated":5}]""")]
    [InlineData("""[{"detail":"D","detailTemplated":{}}]""")]
    [InlineData("""[{"detail":"D","detailTemplated":{"templateId":" "}}]""")]
    [InlineData("""[{"detail":"D","detailTemplated":{"templateId":"t","params":5}}]""")]
    [InlineData("""[{"detail":"D","detailTemplated":{"templateId":"t","params":{" a":1}}}]""")]
    public void TryRead_TextThatIsNotAListOfErrorDetails_ReturnsFalse(string? value)
    {
        // Act
        var result = Sut.TryRead(value, out var sut);

        // Assert
        result.ShouldBeFalse();
        sut.ShouldBeNull();
    }

    [Fact]
    public void TryRead_EmptyList_ReadsAnItemWithoutErrorDetails()
    {
        // Act
        var result = Sut.TryRead("[]", out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Items.ShouldBeEmpty();
    }

    [Fact]
    public void TryRead_NullPointerAndNullTemplate_ReadsTheErrorDetailWithoutThem()
    {
        // Act
        var result = Sut.TryRead("""[{"detail":"D","pointer":null,"detailTemplated":null,"other":1}]""", out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Items.ShouldHaveSingleItem().ShouldBe(new ErrorDetail(null, "D"));
    }

    #endregion

    #region MemberName

    [Fact]
    public void MemberName_Always_IsErrors()
    {
        // Arrange
        IPublicErrorExtension sut = Sut.Empty.With(Email);

        // Act
        var result = sut.MemberName;

        // Assert
        result.ShouldBe("errors");
        Sut.MemberName.ShouldBe("errors");
    }

    #endregion

    #region GetValue

    [Fact]
    public void GetValue_ErrorDetails_ReturnsThemAsPlainValues()
    {
        // Arrange
        var sut = Sut.Empty.With(Email).With(Name);

        // Act
        var result = sut.GetValue();

        // Assert
        result.Count.ShouldBe(2);
        result[0].Count.ShouldBe(2);
        result[0]["detail"].ShouldBe("The email is required.");
        result[0]["pointer"].ShouldBe("#/email");
        result[1].ContainsKey("pointer").ShouldBeFalse();
        result[1]["detailTemplated"].ShouldBeAssignableTo<IReadOnlyDictionary<string, object?>>()!["templateId"].ShouldBe("name.tooLong");
    }

    [Fact]
    public void GetValue_NoErrorDetails_ReturnsAnEmptyList()
    {
        // Act
        var result = Sut.Empty.GetValue();

        // Assert
        result.ShouldBeEmpty();
    }

    [Fact]
    public void GetValue_TemplateParameters_ReturnsThemAsPlainValues()
    {
        // Arrange
        var id = Guid.Parse("6f9619ff-8b86-d011-b42d-00c04fc964ff");
        var template = new TemplatedMessage("t", ("count", 3), ("id", id), ("version", new Version(1, 2)), ("none", null), ("tags", new[] { "a" }));
        var sut = Sut.Empty.With(new ErrorDetail(null, "D", template));

        // Act
        var result = sut.GetValue();

        // Assert
        var templated = result[0]["detailTemplated"].ShouldBeAssignableTo<IReadOnlyDictionary<string, object?>>()!;
        templated["templateId"].ShouldBe("t");
        var parameters = templated["params"].ShouldBeAssignableTo<IReadOnlyDictionary<string, object?>>()!;
        parameters.Count.ShouldBe(5);
        parameters["count"].ShouldBe(3L);
        parameters["id"].ShouldBe("6f9619ff-8b86-d011-b42d-00c04fc964ff");
        parameters["version"].ShouldBe("1.2");
        parameters["none"].ShouldBeNull();
        parameters["tags"].ShouldBeAssignableTo<IReadOnlyList<object?>>()!.ShouldBe(["a"]);
    }

    // A library that does not know the type of the item gets the same list, as a list of plain values that cannot be changed.
    [Fact]
    public void GetValue_ItemOfATypeThatIsNotKnown_ReturnsAReadOnlyListOfReadOnlyDictionaries()
    {
        // Arrange
        IPublicErrorExtension sut = Sut.Empty.With(Email);

        // Act
        var result = sut.GetValue();

        // Assert
        var errors = result.ShouldBeAssignableTo<IReadOnlyList<object?>>()!;
        var detail = errors[0].ShouldBeAssignableTo<IDictionary<string, object?>>()!;
        result.ShouldBeAssignableTo<System.Collections.IList>()!.IsReadOnly.ShouldBeTrue();
        detail.IsReadOnly.ShouldBeTrue();
    }

    #endregion

    #region TryReadValue

    [Fact]
    public void TryReadValue_ErrorsOfAResponse_ReadsTheErrorDetails()
    {
        // Arrange
        using var document = JsonDocument.Parse("""[{"detail":"The email is required.","pointer":"#/email"},{"detail":"Other."}]""");

        // Act
        var result = Sut.TryReadValue(document.RootElement, out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Items.ShouldBe([Email, new ErrorDetail(null, "Other.")]);
    }

    [Fact]
    public void TryReadValue_OwnValue_ReadsTheSameErrorDetails()
    {
        // Arrange
        var written = Sut.Empty.With(Email).With(Name);

        // Act
        var result = Sut.TryReadValue(written.GetValue(), out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Write().ShouldBe(written.Write());
    }

    [Fact]
    public void TryReadValue_EntriesThatAreNoErrorDetails_LeavesThemOut()
    {
        // Arrange
        using var document = JsonDocument.Parse(
            """[5,{"detail":""},{"detail":"Kept.","pointer":"no pointer"},{"detail":"Also kept.","detailTemplated":{"templateId":" "}}]""");

        // Act
        var result = Sut.TryReadValue(document.RootElement, out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Items.ShouldBe([new ErrorDetail(null, "Kept."), new ErrorDetail(null, "Also kept.")]);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("\"text\"")]
    [InlineData("""{"email":["The email is required."]}""")]
    [InlineData("[]")]
    [InlineData("[5]")]
    public void TryReadValue_NoErrorDetails_ReturnsFalse(string json)
    {
        // Arrange
        using var document = JsonDocument.Parse(json);

        // Act
        var result = Sut.TryReadValue(document.RootElement, out var sut);

        // Assert
        result.ShouldBeFalse();
        sut.ShouldBeNull();
    }

    [Fact]
    public void TryReadValue_ValueOfATypeThatIsNotRead_ReturnsFalse()
    {
        // Act
        var result = Sut.TryReadValue(new Version(1, 0), out var sut);

        // Assert
        result.ShouldBeFalse();
        sut.ShouldBeNull();
    }

    [Fact]
    public void TryReadValue_Null_ReturnsFalse()
    {
        // Act
        var result = Sut.TryReadValue(null, out var sut);

        // Assert
        result.ShouldBeFalse();
        sut.ShouldBeNull();
    }

    #endregion

    #region reading the raw members of a response

    [Fact]
    public void TryGet_RawMemberErrorsOfAResponse_ReadsTheErrorDetails()
    {
        // Arrange
        using var document = JsonDocument.Parse("""[{"detail":"The email is required.","pointer":"#/email"}]""");
        var error = ErrorBuilder
            .Validation(ErrorUri.Tag("tag:test.com,2024:Test"), "Test title")
            .SetRawMember("limit", 100L)
            .SetRawMember("errors", document.RootElement.Clone())
            .Build();

        // Act
        var result = error.TryGet<Sut>(out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Items.ShouldBe([Email]);
    }

    [Fact]
    public void TryGet_RawMembersWithoutErrors_ReturnsFalse()
    {
        // Arrange
        var error = ErrorBuilder
            .Validation(ErrorUri.Tag("tag:test.com,2024:Test"), "Test title")
            .SetRawMember("limit", 100L)
            .Build();

        // Act
        var result = error.TryGet<Sut>(out var sut);

        // Assert
        result.ShouldBeFalse();
        sut.ShouldBeNull();
    }

    #endregion
}
