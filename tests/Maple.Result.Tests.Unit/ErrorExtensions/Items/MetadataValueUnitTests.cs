// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System;
using System.Collections.Generic;
using System.Text.Json;
using Sut = Maple.Results.MetadataValue;

namespace Maple.Results.Tests.Unit.ErrorExtensions.Items;

public class MetadataValueUnitTests
{
    #region implicit operators

    [Fact]
    public void ImplicitOperator_Boolean_HoldsTheBoolean()
    {
        // Act
        Sut sut = true;

        // Assert
        sut.Kind.ShouldBe(MetadataValueKind.Boolean);
        sut.TryGet<bool>(out var value).ShouldBeTrue();
        value.ShouldBeTrue();
    }

    [Fact]
    public void ImplicitOperator_String_HoldsTheText()
    {
        // Act
        Sut sut = "reports";

        // Assert
        sut.Kind.ShouldBe(MetadataValueKind.String);
        sut.TryGet<string>(out var value).ShouldBeTrue();
        value.ShouldBe("reports");
    }

    [Fact]
    public void ImplicitOperator_NullString_IsNull()
    {
        // Act
        Sut sut = (string?)null;

        // Assert
        sut.Kind.ShouldBe(MetadataValueKind.Null);
        sut.ShouldBe(Sut.Null);
    }

    [Fact]
    public void ImplicitOperator_Char_HoldsATextOfOneCharacter()
    {
        // Act
        Sut sut = 'A';

        // Assert
        sut.Kind.ShouldBe(MetadataValueKind.String);
        sut.ShouldBe((Sut)"A");
        sut.TryGet<char>(out var value).ShouldBeTrue();
        value.ShouldBe('A');
    }

    [Fact]
    public void ImplicitOperator_Int32_HoldsTheNumber()
    {
        // Act
        Sut sut = -100;

        // Assert
        sut.Kind.ShouldBe(MetadataValueKind.Number);
        sut.ToString().ShouldBe("-100");
        sut.TryGet<int>(out var value).ShouldBeTrue();
        value.ShouldBe(-100);
    }

    [Fact]
    public void ImplicitOperator_SmallIntegerTypes_HoldTheNumber()
    {
        // Arrange
        const sbyte SignedByte = -8;
        const byte Byte = 8;
        const short Short = -16;
        const ushort UnsignedShort = 16;
        const uint UnsignedInt = 32;

        // Act
        Sut[] sut = [SignedByte, Byte, Short, UnsignedShort, UnsignedInt];

        // Assert
        sut.ShouldBe([(Sut)(-8), (Sut)8, (Sut)(-16), (Sut)16, (Sut)32]);
    }

    [Fact]
    public void ImplicitOperator_Int64_HoldsTheNumber()
    {
        // Act
        Sut sut = long.MinValue;

        // Assert
        sut.Kind.ShouldBe(MetadataValueKind.Number);
        sut.ToString().ShouldBe("-9223372036854775808");
        sut.TryGet<long>(out var value).ShouldBeTrue();
        value.ShouldBe(long.MinValue);
    }

    [Fact]
    public void ImplicitOperator_UInt64_HoldsTheNumber()
    {
        // Act
        Sut sut = ulong.MaxValue;

        // Assert
        sut.Kind.ShouldBe(MetadataValueKind.Number);
        sut.ToString().ShouldBe("18446744073709551615");
        sut.TryGet<ulong>(out var value).ShouldBeTrue();
        value.ShouldBe(ulong.MaxValue);
    }

    [Theory]
    [InlineData(0.1, "0.1")]
    [InlineData(1.0, "1")]
    [InlineData(-2.5, "-2.5")]
    [InlineData(1e300, "1E+300")]
    public void ImplicitOperator_Double_HoldsTheNumberThatReadsBackTheSame(double number, string expectedText)
    {
        // Act
        Sut sut = number;

        // Assert
        sut.Kind.ShouldBe(MetadataValueKind.Number);
        sut.ToString().ShouldBe(expectedText);
        sut.TryGet<double>(out var value).ShouldBeTrue();
        value.ShouldBe(number);
    }

    [Theory]
    [InlineData(double.NaN, "NaN")]
    [InlineData(double.PositiveInfinity, "Infinity")]
    [InlineData(double.NegativeInfinity, "-Infinity")]
    public void ImplicitOperator_DoubleThatIsNotFinite_HoldsItsNameAsText(double number, string expectedText)
    {
        // Act
        Sut sut = number;

        // Assert
        sut.Kind.ShouldBe(MetadataValueKind.String);
        sut.ShouldBe((Sut)expectedText);
        sut.TryGet<double>(out var value).ShouldBeTrue();
        value.ShouldBe(number);
    }

    [Fact]
    public void ImplicitOperator_Single_HoldsTheShortestNumber()
    {
        // Act
        Sut sut = 0.1f;

        // Assert
        sut.ToString().ShouldBe("0.1");
        sut.TryGet<float>(out var value).ShouldBeTrue();
        value.ShouldBe(0.1f);
    }

    [Fact]
    public void ImplicitOperator_SingleThatIsNotFinite_HoldsItsNameAsText()
    {
        // Act
        Sut sut = float.NaN;

        // Assert
        sut.ShouldBe((Sut)"NaN");
        sut.TryGet<float>(out var value).ShouldBeTrue();
        float.IsNaN(value).ShouldBeTrue();
    }

    [Fact]
    public void ImplicitOperator_Decimal_HoldsTheNumberWithItsScale()
    {
        // Act
        Sut sut = 12.50m;

        // Assert
        sut.Kind.ShouldBe(MetadataValueKind.Number);
        sut.ToString().ShouldBe("12.50");
        sut.TryGet<decimal>(out var value).ShouldBeTrue();
        value.ShouldBe(12.50m);
    }

    [Fact]
    public void ImplicitOperator_DateTimeOffset_HoldsTheIsoText()
    {
        // Arrange
        var moment = new DateTimeOffset(2026, 12, 18, 9, 30, 15, 250, TimeSpan.FromHours(1));

        // Act
        Sut sut = moment;

        // Assert
        sut.Kind.ShouldBe(MetadataValueKind.String);
        sut.ShouldBe((Sut)"2026-12-18T09:30:15.25+01:00");
        sut.TryGet<DateTimeOffset>(out var value).ShouldBeTrue();
        value.ShouldBe(moment);
        value.Offset.ShouldBe(TimeSpan.FromHours(1));
    }

    [Fact]
    public void ImplicitOperator_UtcDateTime_HoldsTheIsoTextWithZ()
    {
        // Arrange
        var moment = new DateTime(2026, 12, 18, 9, 30, 15, DateTimeKind.Utc);

        // Act
        Sut sut = moment;

        // Assert
        sut.ShouldBe((Sut)"2026-12-18T09:30:15Z");
        sut.TryGet<DateTime>(out var value).ShouldBeTrue();
        value.ShouldBe(moment);
        value.Kind.ShouldBe(DateTimeKind.Utc);
    }

    [Fact]
    public void ImplicitOperator_UnspecifiedDateTime_HoldsTheIsoTextWithoutAnOffset()
    {
        // Arrange
        var moment = new DateTime(2026, 12, 18, 9, 30, 15, DateTimeKind.Unspecified);

        // Act
        Sut sut = moment;

        // Assert
        sut.ShouldBe((Sut)"2026-12-18T09:30:15");
        sut.TryGet<DateTime>(out var value).ShouldBeTrue();
        value.ShouldBe(moment);
        value.Kind.ShouldBe(DateTimeKind.Unspecified);
    }

    [Fact]
    public void ImplicitOperator_DateOnly_HoldsTheIsoText()
    {
        // Arrange
        var date = new DateOnly(2026, 12, 18);

        // Act
        Sut sut = date;

        // Assert
        sut.ShouldBe((Sut)"2026-12-18");
        sut.TryGet<DateOnly>(out var value).ShouldBeTrue();
        value.ShouldBe(date);
    }

    [Theory]
    [InlineData(9, 30, 15, 0, "09:30:15")]
    [InlineData(23, 59, 59, 125, "23:59:59.125")]
    public void ImplicitOperator_TimeOnly_HoldsTheIsoText(int hour, int minute, int second, int millisecond, string expectedText)
    {
        // Arrange
        var time = new TimeOnly(hour, minute, second, millisecond);

        // Act
        Sut sut = time;

        // Assert
        sut.ShouldBe((Sut)expectedText);
        sut.TryGet<TimeOnly>(out var value).ShouldBeTrue();
        value.ShouldBe(time);
    }

    [Fact]
    public void ImplicitOperator_Guid_HoldsItsTextWithHyphens()
    {
        // Arrange
        var id = new Guid("d2719b0e-4b1c-4f6e-9a57-0c7f3f1f2a10");

        // Act
        Sut sut = id;

        // Assert
        sut.Kind.ShouldBe(MetadataValueKind.String);
        sut.ShouldBe((Sut)"d2719b0e-4b1c-4f6e-9a57-0c7f3f1f2a10");
        sut.TryGet<Guid>(out var value).ShouldBeTrue();
        value.ShouldBe(id);
    }

    [Theory]
    [InlineData(0, 0, 0, 30, 0, "00:00:30")]
    [InlineData(1, 2, 3, 4, 500, "1.02:03:04.5000000")]
    [InlineData(0, 0, 0, -90, 0, "-00:01:30")]
    public void ImplicitOperator_TimeSpan_HoldsTheConstantFormat(int days, int hours, int minutes, int seconds, int milliseconds, string expectedText)
    {
        // Arrange
        var duration = new TimeSpan(days, hours, minutes, seconds, milliseconds);

        // Act
        Sut sut = duration;

        // Assert
        sut.Kind.ShouldBe(MetadataValueKind.String);
        sut.ShouldBe((Sut)expectedText);
        sut.TryGet<TimeSpan>(out var value).ShouldBeTrue();
        value.ShouldBe(duration);
    }

    [Fact]
    public void ImplicitOperator_LocalDateTime_ReadsBackTheSameMoment()
    {
        // Arrange
        var moment = new DateTime(2026, 12, 18, 9, 30, 15, DateTimeKind.Local);

        // Act
        Sut sut = moment;

        // Assert
        sut.TryGet<DateTime>(out var value).ShouldBeTrue();
        value.ShouldBe(moment);
        value.Kind.ShouldBe(DateTimeKind.Local);
    }

    #endregion

    #region Null

    [Fact]
    public void Null_Default_IsTheNullValue()
    {
        // Act
        var sut = default(Sut);

        // Assert
        sut.Kind.ShouldBe(MetadataValueKind.Null);
        sut.ShouldBe(Sut.Null);
        sut.ToString().ShouldBe(string.Empty);
    }

    #endregion

    #region List

    [Fact]
    public void List_Items_HoldsThemInTheirOrder()
    {
        // Act
        var sut = Sut.List(1, "two", true, Sut.Null);

        // Assert
        sut.Kind.ShouldBe(MetadataValueKind.List);
        sut.TryGet<IReadOnlyList<Sut>>(out var items).ShouldBeTrue();
        items.ShouldBe([(Sut)1, (Sut)"two", (Sut)true, Sut.Null]);
    }

    [Fact]
    public void List_Sequence_HoldsACopy()
    {
        // Arrange
        var source = new List<Sut> { 1, 2 };

        // Act
        var sut = Sut.List(source);
        source.Add(3);

        // Assert
        sut.ShouldBe(Sut.List(1, 2));
    }

    [Fact]
    public void List_NullSequence_ThrowsArgumentNullException()
    {
        // Act
        var exception = Record.Exception(() => Sut.List((IEnumerable<Sut>)null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("items");
    }

    [Fact]
    public void List_ItemsCastToMutableList_CannotBeChanged()
    {
        // Arrange
        var sut = Sut.List(1, 2);
        sut.TryGet<IReadOnlyList<Sut>>(out var items);

        // Act
        var exception = Record.Exception(() => ((IList<Sut>)items!).Add(3));

        // Assert
        exception.ShouldBeOfType<NotSupportedException>();
    }

    #endregion

    #region Object

    [Fact]
    public void Object_Members_HoldsThemByName()
    {
        // Act
        var sut = Sut.Object(("limit", 100), ("unit", "reports"));

        // Assert
        sut.Kind.ShouldBe(MetadataValueKind.Object);
        sut.TryGet<IReadOnlyDictionary<string, Sut>>(out var members).ShouldBeTrue();
        members.Count.ShouldBe(2);
        members["limit"].ShouldBe((Sut)100);
        members["unit"].ShouldBe((Sut)"reports");
    }

    [Fact]
    public void Object_RepeatedName_KeepsTheLastValue()
    {
        // Act
        var sut = Sut.Object(("limit", 100), ("limit", 200));

        // Assert
        sut.ShouldBe(Sut.Object(("limit", 200)));
    }

    [Fact]
    public void Object_NamesThatDifferInCase_AreTwoMembers()
    {
        // Act
        var sut = Sut.Object(("limit", 100), ("Limit", 200));

        // Assert
        sut.TryGet<IReadOnlyDictionary<string, Sut>>(out var members).ShouldBeTrue();
        members.Count.ShouldBe(2);
    }

    [Fact]
    public void Object_Sequence_HoldsACopy()
    {
        // Arrange
        var source = new Dictionary<string, Sut> { ["limit"] = 100 };

        // Act
        var sut = Sut.Object(source);
        source["unit"] = "reports";

        // Assert
        sut.ShouldBe(Sut.Object(("limit", 100)));
    }

    [Fact]
    public void Object_NullSequence_ThrowsArgumentNullException()
    {
        // Act
        var exception = Record.Exception(() => Sut.Object((IEnumerable<KeyValuePair<string, Sut>>)null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("members");
    }

    [Fact]
    public void Object_NullName_ThrowsArgumentException()
    {
        // Act
        var exception = Record.Exception(() => Sut.Object((null!, 1)));

        // Assert
        exception.ShouldBeOfType<ArgumentException>().ParamName.ShouldBe("members");
    }

    [Fact]
    public void Object_SequenceWithNullName_ThrowsArgumentException()
    {
        // Arrange
        var members = new List<KeyValuePair<string, Sut>> { new("limit", 1), new(null!, 2) };

        // Act
        var exception = Record.Exception(() => Sut.Object(members));

        // Assert
        exception.ShouldBeOfType<ArgumentException>().ParamName.ShouldBe("members");
    }

    [Fact]
    public void Object_MembersCastToMutableDictionary_CannotBeChanged()
    {
        // Arrange
        var sut = Sut.Object(("limit", 100));
        sut.TryGet<IReadOnlyDictionary<string, Sut>>(out var members);

        // Act
        var exception = Record.Exception(() => ((IDictionary<string, Sut>)members!).Add("unit", "reports"));

        // Assert
        exception.ShouldBeOfType<NotSupportedException>();
    }

    #endregion

    #region TryGet

    [Fact]
    public void TryGet_NumberAsAnotherNumericType_ConvertsIt()
    {
        // Arrange
        Sut sut = 100;

        // Act & Assert
        sut.TryGet<long>(out var asLong).ShouldBeTrue();
        asLong.ShouldBe(100L);
        sut.TryGet<double>(out var asDouble).ShouldBeTrue();
        asDouble.ShouldBe(100d);
        sut.TryGet<decimal>(out var asDecimal).ShouldBeTrue();
        asDecimal.ShouldBe(100m);
        sut.TryGet<float>(out var asFloat).ShouldBeTrue();
        asFloat.ShouldBe(100f);
    }

    [Fact]
    public void TryGet_NumberAsASmallIntegerType_ConvertsIt()
    {
        // Arrange
        Sut sut = 100;

        // Act & Assert
        sut.TryGet<byte>(out var asByte).ShouldBeTrue();
        asByte.ShouldBe((byte)100);
        sut.TryGet<sbyte>(out var asSignedByte).ShouldBeTrue();
        asSignedByte.ShouldBe((sbyte)100);
        sut.TryGet<short>(out var asShort).ShouldBeTrue();
        asShort.ShouldBe((short)100);
        sut.TryGet<ushort>(out var asUnsignedShort).ShouldBeTrue();
        asUnsignedShort.ShouldBe((ushort)100);
        sut.TryGet<uint>(out var asUnsignedInt).ShouldBeTrue();
        asUnsignedInt.ShouldBe(100u);
        sut.TryGet<ulong>(out var asUnsignedLong).ShouldBeTrue();
        asUnsignedLong.ShouldBe(100ul);
    }

    [Theory]
    [InlineData("1E+2", 100)]
    [InlineData("100.0", 100)]
    [InlineData("-1e2", -100)]
    public void TryGet_IntegerWrittenWithAnExponentOrAFraction_ConvertsIt(string json, int expected)
    {
        // Arrange
        using var document = JsonDocument.Parse(json);
        var sut = Sut.FromElement(document.RootElement);

        // Act
        var result = sut.TryGet<int>(out var value);

        // Assert
        result.ShouldBeTrue();
        value.ShouldBe(expected);
    }

    [Fact]
    public void TryGet_NumberTooLargeForTheType_ReturnsFalse()
    {
        // Arrange
        using var document = JsonDocument.Parse("1E+400");
        var sut = Sut.FromElement(document.RootElement);

        // Act & Assert
        sut.TryGet<double>(out _).ShouldBeFalse();
        sut.TryGet<float>(out _).ShouldBeFalse();
        sut.TryGet<decimal>(out _).ShouldBeFalse();
        sut.TryGet<long>(out _).ShouldBeFalse();
    }

    [Fact]
    public void TryGet_NegativeNumberAsUnsignedType_ReturnsFalse()
    {
        // Arrange
        Sut sut = -1;

        // Act & Assert
        sut.TryGet<uint>(out _).ShouldBeFalse();
        sut.TryGet<ulong>(out _).ShouldBeFalse();
    }

    [Fact]
    public void TryGet_NumberWithAFractionAsInteger_ReturnsFalse()
    {
        // Arrange
        Sut sut = 2.5;

        // Act
        var result = sut.TryGet<int>(out var value);

        // Assert
        result.ShouldBeFalse();
        value.ShouldBe(0);
    }

    [Fact]
    public void TryGet_NumberOutOfTheRangeOfTheType_ReturnsFalse()
    {
        // Arrange
        Sut sut = 300;

        // Act & Assert
        sut.TryGet<byte>(out _).ShouldBeFalse();
        sut.TryGet<sbyte>(out _).ShouldBeFalse();
    }

    [Fact]
    public void TryGet_NumberAsText_ReturnsFalse()
    {
        // Arrange
        Sut sut = 100;

        // Act
        var result = sut.TryGet<string>(out var value);

        // Assert
        result.ShouldBeFalse();
        value.ShouldBeNull();
    }

    [Fact]
    public void TryGet_TextOfDigitsAsNumber_ReturnsFalse()
    {
        // Arrange
        Sut sut = "100";

        // Act & Assert
        sut.TryGet<int>(out _).ShouldBeFalse();
        sut.TryGet<double>(out _).ShouldBeFalse();
        sut.TryGet<decimal>(out _).ShouldBeFalse();
    }

    [Fact]
    public void TryGet_TextThatIsNoNumberAsNumber_ReturnsFalse()
    {
        // Arrange
        Sut sut = "reports";

        // Act & Assert
        sut.TryGet<double>(out _).ShouldBeFalse();
        sut.TryGet<float>(out _).ShouldBeFalse();
    }

    [Fact]
    public void TryGet_BooleanAsAnotherType_ReturnsFalse()
    {
        // Arrange
        Sut sut = true;

        // Act & Assert
        sut.TryGet<string>(out _).ShouldBeFalse();
        sut.TryGet<int>(out _).ShouldBeFalse();
        sut.TryGet<char>(out _).ShouldBeFalse();
    }

    [Theory]
    [InlineData("")]
    [InlineData("AB")]
    public void TryGet_TextThatIsNotOneCharacterAsChar_ReturnsFalse(string text)
    {
        // Arrange
        Sut sut = text;

        // Act & Assert
        sut.TryGet<char>(out _).ShouldBeFalse();
    }

    [Theory]
    [InlineData("tomorrow")]
    [InlineData("18/12/2026")]
    [InlineData("2026-12-18T09:30:15\" ")]
    [InlineData("2026-13-45")]
    public void TryGet_TextThatIsNotAnIsoDate_ReturnsFalse(string text)
    {
        // Arrange
        Sut sut = text;

        // Act & Assert
        sut.TryGet<DateTimeOffset>(out _).ShouldBeFalse();
        sut.TryGet<DateTime>(out _).ShouldBeFalse();
        sut.TryGet<DateOnly>(out _).ShouldBeFalse();
        sut.TryGet<TimeOnly>(out _).ShouldBeFalse();
        sut.TryGet<TimeSpan>(out _).ShouldBeFalse();
        sut.TryGet<Guid>(out _).ShouldBeFalse();
    }

    [Fact]
    public void TryGet_NumberAsADateOrAnIdentifier_ReturnsFalse()
    {
        // Arrange
        Sut sut = 20261218;

        // Act & Assert
        sut.TryGet<DateTimeOffset>(out _).ShouldBeFalse();
        sut.TryGet<DateTime>(out _).ShouldBeFalse();
        sut.TryGet<DateOnly>(out _).ShouldBeFalse();
        sut.TryGet<TimeOnly>(out _).ShouldBeFalse();
        sut.TryGet<TimeSpan>(out _).ShouldBeFalse();
        sut.TryGet<Guid>(out _).ShouldBeFalse();
    }

    [Fact]
    public void TryGet_DateTimeOffsetWrittenWithZ_ReadsItAsUtc()
    {
        // Arrange
        Sut sut = "2026-12-18T09:30:15Z";

        // Act
        var result = sut.TryGet<DateTimeOffset>(out var value);

        // Assert
        result.ShouldBeTrue();
        value.ShouldBe(new DateTimeOffset(2026, 12, 18, 9, 30, 15, TimeSpan.Zero));
    }

    [Fact]
    public void TryGet_DateTimeOffsetWithoutAnOffset_ReturnsFalse()
    {
        // Arrange
        Sut sut = "2026-12-18T09:30:15";

        // Act
        var result = sut.TryGet<DateTimeOffset>(out _);

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void TryGet_Null_ReturnsFalseForEveryType()
    {
        // Arrange
        var sut = Sut.Null;

        // Act & Assert
        sut.TryGet<string>(out _).ShouldBeFalse();
        sut.TryGet<int>(out _).ShouldBeFalse();
        sut.TryGet<bool>(out _).ShouldBeFalse();
        sut.TryGet<IReadOnlyList<Sut>>(out _).ShouldBeFalse();
    }

    [Fact]
    public void TryGet_TypeThatAValueNeverHolds_ReturnsFalse()
    {
        // Arrange
        Sut sut = "1.0";

        // Act
        var result = sut.TryGet<Version>(out var value);

        // Assert
        result.ShouldBeFalse();
        value.ShouldBeNull();
    }

    [Fact]
    public void TryGet_NullableOfAValueType_ReadsTheValue()
    {
        // Act & Assert
        ((Sut)100).TryGet<int?>(out var number).ShouldBeTrue();
        number.ShouldBe(100);
        ((Sut)true).TryGet<bool?>(out var boolean).ShouldBeTrue();
        boolean.ShouldBe(true);
        ((Sut)Guid.Empty).TryGet<Guid?>(out var identifier).ShouldBeTrue();
        identifier.ShouldBe(Guid.Empty);
    }

    [Fact]
    public void TryGet_NullableOfAValueTypeThatTheValueIsNot_ReturnsFalse()
    {
        // Act & Assert
        ((Sut)"100").TryGet<int?>(out var number).ShouldBeFalse();
        number.ShouldBeNull();
        Sut.Null.TryGet<int?>(out var nothing).ShouldBeFalse();
        nothing.ShouldBeNull();
    }

    [Fact]
    public void TryGet_MetadataValue_ReturnsTheValueItself()
    {
        // Arrange
        var sut = Sut.List(1, 2);

        // Act
        var result = sut.TryGet<Sut>(out var value);

        // Assert
        result.ShouldBeTrue();
        value.ShouldBe(sut);
    }

    [Fact]
    public void TryGet_ListAsObjectAndObjectAsList_ReturnFalse()
    {
        // Act & Assert
        Sut.List(1).TryGet<IReadOnlyDictionary<string, Sut>>(out _).ShouldBeFalse();
        Sut.Object(("limit", 1)).TryGet<IReadOnlyList<Sut>>(out _).ShouldBeFalse();
    }

    #endregion

    #region Equals

    [Fact]
    public void Equals_SameNumberOfDifferentIntegerTypes_AreEqual()
    {
        // Arrange
        Sut left = 100;
        Sut right = 100L;

        // Act & Assert
        left.Equals(right).ShouldBeTrue();
        (left == right).ShouldBeTrue();
        (left != right).ShouldBeFalse();
        left.GetHashCode().ShouldBe(right.GetHashCode());
    }

    [Fact]
    public void Equals_NumberAndTextOfTheSameDigits_AreNotEqual()
    {
        // Arrange
        Sut left = 100;
        Sut right = "100";

        // Act & Assert
        left.Equals(right).ShouldBeFalse();
        (left != right).ShouldBeTrue();
    }

    [Fact]
    public void Equals_DecimalsOfDifferentScale_AreNotEqual()
    {
        // Arrange
        Sut left = 1.0m;
        Sut right = 1.00m;

        // Act & Assert
        left.Equals(right).ShouldBeFalse();
    }

    [Fact]
    public void Equals_IntegerAndDoubleWithoutAFraction_AreEqual()
    {
        // Arrange
        Sut left = 100;
        Sut right = 100.0;

        // Act & Assert
        left.Equals(right).ShouldBeTrue();
        left.GetHashCode().ShouldBe(right.GetHashCode());
    }

    [Fact]
    public void Equals_IntegerAndDecimalWithAFractionOfZero_AreNotEqual()
    {
        // Arrange
        Sut left = 100;
        Sut right = 100.0m;

        // Act & Assert
        left.Equals(right).ShouldBeFalse();
    }

    [Fact]
    public void Equals_ListsWithTheSameItemsInAnotherOrder_AreNotEqual()
    {
        // Act & Assert
        Sut.List(1, 2).Equals(Sut.List(2, 1)).ShouldBeFalse();
        Sut.List(1, 2).Equals(Sut.List(1, 2)).ShouldBeTrue();
        Sut.List(1, 2).GetHashCode().ShouldBe(Sut.List(1, 2).GetHashCode());
    }

    [Fact]
    public void Equals_ObjectsWithTheSameMembersInAnotherOrder_AreEqual()
    {
        // Arrange
        var left = Sut.Object(("limit", 100), ("unit", "reports"));
        var right = Sut.Object(("unit", "reports"), ("limit", 100));

        // Act & Assert
        left.Equals(right).ShouldBeTrue();
        left.GetHashCode().ShouldBe(right.GetHashCode());
    }

    [Fact]
    public void Equals_ObjectsWithAnotherMemberOrValue_AreNotEqual()
    {
        // Arrange
        var sut = Sut.Object(("limit", 100));

        // Act & Assert
        sut.Equals(Sut.Object(("limit", 200))).ShouldBeFalse();
        sut.Equals(Sut.Object(("Limit", 100))).ShouldBeFalse();
        sut.Equals(Sut.Object(("limit", 100), ("unit", "reports"))).ShouldBeFalse();
    }

    [Fact]
    public void Equals_ValuesOfAnotherKind_AreNotEqual()
    {
        // Act & Assert
        Sut.Null.Equals(false).ShouldBeFalse();
        Sut.List().Equals(Sut.Object()).ShouldBeFalse();
        ((Sut)true).Equals(false).ShouldBeFalse();
        ((Sut)true).GetHashCode().ShouldNotBe(((Sut)false).GetHashCode());
        Sut.Null.GetHashCode().ShouldBe(default(Sut).GetHashCode());
    }

    [Fact]
    public void Equals_ListsOfAnotherLength_AreNotEqual()
    {
        // Act & Assert
        Sut.List(1, 2).Equals(Sut.List(1)).ShouldBeFalse();
    }

    [Fact]
    public void Equals_ObjectOfAnotherType_ReturnsFalse()
    {
        // Arrange
        Sut sut = 100;

        // Act & Assert
        sut.Equals((object)100).ShouldBeFalse();
        sut.Equals((object)(Sut)100).ShouldBeTrue();
        sut.Equals(null).ShouldBeFalse();
    }

    #endregion

    #region ToString

    [Fact]
    public void ToString_Text_ReturnsTheText()
    {
        // Arrange
        Sut sut = "a \"quoted\" text";

        // Act
        var result = sut.ToString();

        // Assert
        result.ShouldBe("a \"quoted\" text");
    }

    [Fact]
    public void ToString_ListAndObject_ReturnsTheirJson()
    {
        // Arrange
        var sut = Sut.Object(("unit", "reports"), ("limits", Sut.List(100, 2.5, true, Sut.Null)));

        // Act
        var result = sut.ToString();

        // Assert
        result.ShouldBe("""{"limits":[100,2.5,true,null],"unit":"reports"}""");
    }

    #endregion

    #region JSON and plain values

    [Theory]
    [InlineData("null")]
    [InlineData("true")]
    [InlineData("false")]
    [InlineData("12.50")]
    [InlineData("1E+2")]
    [InlineData("\"zażółć ' <b>\"")]
    [InlineData("""[1,"two",[3],{"four":4}]""")]
    [InlineData("""{"a":{"b":[null]},"c":"d"}""")]
    public void FromElement_Json_WritesTheSameJson(string json)
    {
        // Arrange
        using var document = JsonDocument.Parse(json);

        // Act
        var sut = Sut.FromElement(document.RootElement);
        var result = sut.ToJson();

        // Assert
        result.ShouldBe(json);
    }

    [Fact]
    public void ToJson_ObjectMembers_AreWrittenInTheOrderOfTheirNames()
    {
        // Arrange
        var sut = Sut.Object(("b", 2), ("a", 1), ("B", 3));

        // Act
        var result = sut.ToJson();

        // Assert
        result.ShouldBe("""{"B":3,"a":1,"b":2}""");
    }

    [Fact]
    public void TryFromObject_PlainValues_ConvertsThem()
    {
        // Arrange
        using var document = JsonDocument.Parse("""{"n":1}""");
        var plain = new Dictionary<string, object?>
        {
            ["text"] = "a",
            ["flag"] = true,
            ["count"] = 3,
            ["price"] = 1.5m,
            ["nothing"] = null,
            ["list"] = new List<object?> { 1L, "two" },
            ["json"] = document.RootElement,
            ["value"] = (Sut)'c',
            ["members"] = new Dictionary<string, object?> { ["a"] = 1 }
        };

        // Act
        var result = Sut.TryFromObject(plain, out var sut);

        // Assert
        result.ShouldBeTrue();
        sut.ShouldBe(Sut.Object(("text", "a"), ("flag", true), ("count", 3), ("price", 1.5m), ("nothing", Sut.Null), ("list", Sut.List(1, "two")),
            ("json", Sut.Object(("n", 1))), ("value", "c"), ("members", Sut.Object(("a", 1)))));
    }

    [Fact]
    public void TryFromObject_ValueOfEachSupportedType_ConvertsItAsItsImplicitConversionDoes()
    {
        // Arrange
        var moment = new DateTimeOffset(2026, 12, 18, 9, 30, 15, TimeSpan.Zero);
        object?[] plain =
        [
            'c', (sbyte)-1, (byte)1, (short)-2, (ushort)2, 3u, -4L, 4ul, 0.5f, 0.25, moment, moment.UtcDateTime, new DateOnly(2026, 12, 18),
            new TimeOnly(9, 30), Guid.Empty, TimeSpan.FromSeconds(30)
        ];

        // Act
        var result = Sut.TryFromObject(plain, out var sut);

        // Assert
        result.ShouldBeTrue();
        sut.ShouldBe(Sut.List('c', (sbyte)-1, (byte)1, (short)-2, (ushort)2, 3u, -4L, 4ul, 0.5f, 0.25, moment, moment.UtcDateTime,
            new DateOnly(2026, 12, 18), new TimeOnly(9, 30), Guid.Empty, TimeSpan.FromSeconds(30)));
    }

    [Fact]
    public void TryFromObject_ListOrObjectWithAValueOfAnotherType_ReturnsFalse()
    {
        // Arrange
        var list = new List<object?> { 1, new Version(1, 0) };
        var members = new Dictionary<string, object?> { ["version"] = new Version(1, 0) };
        var nullName = new List<KeyValuePair<string, object?>> { new(null!, 1) };

        // Act & Assert
        Sut.TryFromObject(list, out _).ShouldBeFalse();
        Sut.TryFromObject(members, out _).ShouldBeFalse();
        Sut.TryFromObject(nullName, out _).ShouldBeFalse();
    }

    [Fact]
    public void TryParse_Json_ReadsTheValue()
    {
        // Act
        var result = Sut.TryParse("""{"limit":100}""", out var sut);

        // Assert
        result.ShouldBeTrue();
        sut.ShouldBe(Sut.Object(("limit", 100)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("{")]
    [InlineData("reports")]
    public void TryParse_TextThatIsNotJson_ReturnsFalse(string? text)
    {
        // Act
        var result = Sut.TryParse(text, out var sut);

        // Assert
        result.ShouldBeFalse();
        sut.ShouldBe(Sut.Null);
    }

    [Fact]
    public void ToPlainValue_NumberOutOfTheRangeOfInt64_ReturnsTheNarrowestTypeThatHoldsIt()
    {
        // Arrange
        using var document = JsonDocument.Parse("[18446744073709551615,79228162514264337593543950335,1E+400]");
        var sut = Sut.FromElement(document.RootElement);

        // Act
        var result = sut.ToPlainValue();

        // Assert
        result.ShouldBeAssignableTo<IReadOnlyList<object?>>().ShouldBe([ulong.MaxValue, decimal.MaxValue, "1E+400"]);
    }

    [Fact]
    public void TryFromObject_ValueOfAnotherType_ReturnsFalse()
    {
        // Act
        var result = Sut.TryFromObject(new Version(1, 0), out var sut);

        // Assert
        result.ShouldBeFalse();
        sut.ShouldBe(Sut.Null);
    }

    [Fact]
    public void ToPlainValue_EachKind_ReturnsAPlainValue()
    {
        // Arrange
        var sut = Sut.Object(("text", "a"), ("flag", true), ("count", 3), ("price", 1.50m), ("big", 1e300), ("nothing", Sut.Null), ("list", Sut.List(1)));

        // Act
        var result = sut.ToPlainValue();

        // Assert
        var members = result.ShouldBeAssignableTo<IReadOnlyDictionary<string, object?>>()!;
        members["text"].ShouldBe("a");
        members["flag"].ShouldBe(true);
        members["count"].ShouldBe(3L);
        members["price"].ShouldBe(1.50m);
        members["big"].ShouldBe(1e300);
        members["nothing"].ShouldBeNull();
        members["list"].ShouldBeAssignableTo<IReadOnlyList<object?>>().ShouldBe([1L]);
    }

    #endregion
}
