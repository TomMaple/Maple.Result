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
using System;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Maple.Results.Tests.Unit.ErrorExtensions.Items;

public sealed class MetadataTypeRegistryUnitTests
{
    #region IsReadOnly

    [Fact]
    public void IsReadOnly_NewRegistry_ReturnsFalse()
    {
        // Act
        var sut = new MetadataTypeRegistry();

        // Assert
        sut.IsReadOnly.ShouldBeFalse();
    }

    [Fact]
    public void IsReadOnly_AfterWrite_ReturnsTrue()
    {
        // Arrange
        var sut = new MetadataTypeRegistry();

        // Act
        Metadata.Empty.Write(sut);

        // Assert
        sut.IsReadOnly.ShouldBeTrue();
    }

    [Fact]
    public void IsReadOnly_AfterGetValue_ReturnsTrue()
    {
        // Arrange
        var sut = new MetadataTypeRegistry();

        // Act
        Metadata.Empty.GetValue(sut);

        // Assert
        sut.IsReadOnly.ShouldBeTrue();
    }

    [Fact]
    public void IsReadOnly_AfterTryRead_ReturnsTrue()
    {
        // Arrange
        var sut = new MetadataTypeRegistry();

        // Act
        Metadata.TryRead("{}", sut, out _);

        // Assert
        sut.IsReadOnly.ShouldBeTrue();
    }

    #endregion

    #region MakeReadOnly

    [Fact]
    public void MakeReadOnly_CalledTwice_StaysReadOnly()
    {
        // Arrange
        var sut = new MetadataTypeRegistry();

        // Act
        sut.MakeReadOnly();
        sut.MakeReadOnly();

        // Assert
        sut.IsReadOnly.ShouldBeTrue();
    }

    #endregion

    #region Register

    [Fact]
    public void Register_EachForm_ReturnsTheRegistry()
    {
        // Arrange
        var sut = new MetadataTypeRegistry();

        // Act
        var parsable = sut.Register<Money>();
        var json = sut.Register(MetadataValueJsonContext.Default.TariffPlan);
        var functions = sut.Register<Version>(static version => version.ToString(), Version.Parse);

        // Assert
        parsable.ShouldBeSameAs(sut);
        json.ShouldBeSameAs(sut);
        functions.ShouldBeSameAs(sut);
    }

    [Fact]
    public void Register_NullJsonTypeInfo_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = new MetadataTypeRegistry();

        // Act
        var exception = Record.Exception(() => sut.Register((JsonTypeInfo<TariffPlan>)null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("jsonTypeInfo");
    }

    [Fact]
    public void Register_NullFormat_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = new MetadataTypeRegistry();

        // Act
        var exception = Record.Exception(() => sut.Register<Version>(null!, Version.Parse));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("format");
    }

    [Fact]
    public void Register_NullParse_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = new MetadataTypeRegistry();

        // Act
        var exception = Record.Exception(() => sut.Register<Version>(static version => version.ToString(), null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("parse");
    }

    [Fact]
    public void Register_NumericType_ThrowsArgumentException()
    {
        // Arrange
        var sut = new MetadataTypeRegistry();

        // Act
        var exception = Record.Exception(() => sut.Register<int>());

        // Assert
        exception.ShouldBeOfType<ArgumentException>().Message.ShouldContain("System.Int32");
    }

    [Fact]
    public void Register_TypeThatJsonHolds_ThrowsArgumentException()
    {
        // Arrange
        var sut = new MetadataTypeRegistry();

        // Act
        var textException = Record.Exception(() => sut.Register<string>(static text => text, static text => text));
        var booleanException = Record.Exception(() => sut.Register<bool>(static flag => flag.ToString(), bool.Parse));
        var elementException = Record.Exception(() => sut.Register<JsonElement>(static element => element.GetRawText(), static _ => default));

        // Assert
        textException.ShouldBeOfType<ArgumentException>();
        booleanException.ShouldBeOfType<ArgumentException>();
        elementException.ShouldBeOfType<ArgumentException>();
    }

    [Fact]
    public void Register_UnresolvedMetadataValue_ThrowsArgumentException()
    {
        // Arrange
        var sut = new MetadataTypeRegistry();

        // Act
        var exception = Record.Exception(() => sut.Register<UnresolvedMetadataValue>(static value => value.Text, static _ => null!));

        // Assert
        exception.ShouldBeOfType<ArgumentException>();
    }

    [Fact]
    public void Register_ReadOnlyRegistry_ThrowsInvalidOperationException()
    {
        // Arrange
        var sut = new MetadataTypeRegistry();
        sut.MakeReadOnly();

        // Act
        var exception = Record.Exception(() => sut.Register<Money>());

        // Assert
        exception.ShouldBeOfType<InvalidOperationException>();
    }

    [Fact]
    public void Register_TypeThatIsRegistered_ReplacesTheEarlierEntry()
    {
        // Arrange
        var sut = new MetadataTypeRegistry()
            .Register<Version>(static _ => "first", Version.Parse)
            .Register<Version>(static _ => "second", Version.Parse);

        // Act
        var result = Metadata.Empty.With("version", new Version(1, 2)).GetValue(sut);

        // Assert
        result["version"].ShouldBe("second");
    }

    #endregion

    #region WriteEnumsAsNumbers

    [Fact]
    public void WriteEnumsAsNumbers_NewRegistry_IsFalse()
    {
        // Act
        var sut = new MetadataTypeRegistry();

        // Assert
        sut.WriteEnumsAsNumbers.ShouldBeFalse();
    }

    [Fact]
    public void WriteEnumsAsNumbers_ReadOnlyRegistry_ThrowsInvalidOperationException()
    {
        // Arrange
        var sut = new MetadataTypeRegistry();
        sut.MakeReadOnly();

        // Act
        var exception = Record.Exception(() => sut.WriteEnumsAsNumbers = true);

        // Assert
        exception.ShouldBeOfType<InvalidOperationException>();
    }

    #endregion
}
