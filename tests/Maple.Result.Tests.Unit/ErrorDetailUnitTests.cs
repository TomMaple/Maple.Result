// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Tests.Unit.TestingInfrastructure.Helpers;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace Maple.Results.Tests.Unit;

public class ErrorDetailUnitTests
{
    #region consts

    private const string SpreadHint = "To pass the elements of a collection as segments, spread it into a collection expression, e.g., "
        + "[.. segments] or [\"items\", .. segments]. (Parameter 'segments')";

    #endregion

    #region ctor

#if PENDING_393 // Waits for the ErrorDetails and Metadata items (#393).
    [Fact]
    public void Equals_DetailWithTemplateIdOnlyVsDetailAddedToError_AreEqual()
    {
        // Arrange
        var detail = new ErrorDetail("#/email", "The email is required.", new TemplatedMessage("errors.email.required"));
        var added = Error.Validation(ErrorUri.None, "Test title")
            .WithErrorDetail("#/email", "The email is required.", "errors.email.required")
            .ErrorDetails[0];

        // Act & Assert
        detail.Equals(added).ShouldBeTrue();
        detail.GetHashCode().ShouldBe(added.GetHashCode());
    }
#endif

    [Fact]
    public void Ctor_AllMembers_SetsThem()
    {
        // Arrange
        var detailTemplated = new TemplatedMessage("message-id");

        // Act
        var sut = new ErrorDetail("#/name", "The name is required.", detailTemplated);

        // Assert
        sut.PropertyPointer.ShouldBe("#/name");
        sut.Detail.ShouldBe("The name is required.");
        sut.DetailTemplated.ShouldBeSameAs(detailTemplated);
    }

    [Fact]
    public void Ctor_NullDetail_ThrowsArgumentNullException()
    {
        // Act
        var exception = Record.Exception(() => new ErrorDetail("#/name", null!));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
        var argumentNullException = exception as ArgumentNullException;
        argumentNullException.ShouldNotBeNull();
        argumentNullException.ParamName.ShouldBe("Detail");
    }

    [Fact]
    public void Ctor_NullPropertyPointerAndTemplate_IsAllowed()
    {
        // Act
        var sut = new ErrorDetail(null, "The request is invalid.");

        // Assert
        sut.PropertyPointer.ShouldBeNull();
        sut.DetailTemplated.ShouldBeNull();
    }

    [Theory]
    [InlineData("email")]
    [InlineData("Items[0].Name")]
    [InlineData("/a~2b")]
    [InlineData("#email")]
    public void Ctor_InvalidPropertyPointer_ThrowsArgumentException(string propertyPointer)
    {
        // Act
        var exception = Record.Exception(() => new ErrorDetail(propertyPointer, "The value is invalid."));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("PropertyPointer");
    }

    [Fact]
    public void Ctor_InvalidPropertyPointer_MessageShowsValue()
    {
        // Act
        var exception = Record.Exception(() => new ErrorDetail("Email", "The email address is required."));

        // Assert
        exception.ShouldNotBeNull();
        exception.Message.ShouldContain("‘Email’");
    }

    [Theory]
    [InlineData("")]
    [InlineData("/email")]
    [InlineData("#/email")]
    [InlineData("#")]
    public void Ctor_ValidPropertyPointer_StoresItUnchanged(string propertyPointer)
    {
        // Act
        var sut = new ErrorDetail(propertyPointer, "The value is invalid.");

        // Assert
        sut.PropertyPointer.ShouldBe(propertyPointer);
    }

    [Fact]
    public void Equals_StringFormVsUriFragmentForm_AreNotEqual()
    {
        // Arrange
        var stringForm = new ErrorDetail("/email", "The email address is required.");
        var uriFragmentForm = new ErrorDetail("#/email", "The email address is required.");

        // Act
        var result = stringForm.Equals(uriFragmentForm);

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void Deconstruct_Always_ReturnsAllMembers()
    {
        // Arrange
        var sut = new ErrorDetail("#/name", "The name is required.");

        // Act
        var (propertyPointer, detail, detailTemplated) = sut;

        // Assert
        propertyPointer.ShouldBe("#/name");
        detail.ShouldBe("The name is required.");
        detailTemplated.ShouldBeNull();
    }

    #endregion

    #region empty texts

    // See issue #203.

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\n")]
    public void Ctor_EmptyOrWhitespaceDetail_ThrowsArgumentException(string detail)
    {
        // Act
        var exception = Record.Exception(() => new ErrorDetail("/name", detail));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("Detail");
    }

    [Fact]
    public void Ctor_DetailWithSurroundingWhiteSpace_StoresItUnchanged()
    {
        // Act
        var sut = new ErrorDetail("/name", " Too short. ");

        // Assert
        sut.Detail.ShouldBe(" Too short. ");
    }

    #endregion

    #region IsValidPointer

    // A reader of problem details drops an invalid pointer of another service and keeps the detail (RFC 6901, section 7): it checks the pointer
    // with the rules of the constructor, without catching an exception (#355).

    public static TheoryData<string> Pointers => new()
    {
        "",
        "/",
        "/email",
        "/items/0/name",
        "/a~1b",
        "/m~0n",
        "/first name",
        "#",
        "#/",
        "#/email",
        "#/first%20name",
        "#/a%7E0b",
        "email",
        "Email",
        "Items[0].Name",
        "$.email",
        " /email",
        "/a~",
        "/a~2b",
        "#email",
        "##/a",
        "#/a%2",
        "#/a%zz",
        "#/a%7E2"
    };

    [Theory]
    [InlineData("")]                        // the whole input
    [InlineData("/")]                       // a member with an empty name
    [InlineData("/email")]
    [InlineData("/items/0/name")]
    [InlineData("/a~1b")]
    [InlineData("/m~0n")]
    [InlineData("/first name")]
    [InlineData("/Idempotency-Key")]
    public void IsValidPointer_StringForm_ReturnsTrue(string pointer)
    {
        // Act
        var result = ErrorDetail.IsValidPointer(pointer);

        // Assert
        result.ShouldBeTrue();
    }

    [Theory]
    [InlineData("#")]                       // the whole input
    [InlineData("#/")]
    [InlineData("#/email")]
    [InlineData("#/first%20name")]
    [InlineData("#/a%7E0b")]                // "/a~0b"
    public void IsValidPointer_UriFragmentForm_ReturnsTrue(string pointer)
    {
        // Act
        var result = ErrorDetail.IsValidPointer(pointer);

        // Assert
        result.ShouldBeTrue();
    }

    [Theory]
    [InlineData("email")]
    [InlineData("Email")]
    [InlineData("Items[0].Name")]
    [InlineData("$.email")]
    [InlineData(" /email")]
    [InlineData("/a~")]
    [InlineData("/a~2b")]
    public void IsValidPointer_InvalidStringForm_ReturnsFalse(string pointer)
    {
        // Act
        var result = ErrorDetail.IsValidPointer(pointer);

        // Assert
        result.ShouldBeFalse();
    }

    [Theory]
    [InlineData("#email")]
    [InlineData("##/a")]
    [InlineData("#/a%2")]
    [InlineData("#/a%zz")]
    [InlineData("#/a%7E2")]                 // "/a~2"
    public void IsValidPointer_InvalidUriFragmentForm_ReturnsFalse(string pointer)
    {
        // Act
        var result = ErrorDetail.IsValidPointer(pointer);

        // Assert
        result.ShouldBeFalse();
    }

    // null is "no pointer", which the constructor accepts, but there is nothing to check.
    [Fact]
    public void IsValidPointer_Null_ReturnsFalse()
    {
        // Act
        var result = ErrorDetail.IsValidPointer(null);

        // Assert
        result.ShouldBeFalse();
    }

    [Theory]
    [MemberData(nameof(Pointers))]
    public void IsValidPointer_AnyPointer_AgreesWithConstructor(string pointer)
    {
        // Arrange
        var exception = Record.Exception(() => new ErrorDetail(pointer, "Test detail"));

        // Act
        var result = ErrorDetail.IsValidPointer(pointer);

        // Assert
        result.ShouldBe(exception is null);
    }

    [Fact]
    public void IsValidPointer_ResultOfPointer_ReturnsTrue()
    {
        // Arrange
        var pointer = ErrorDetail.Pointer("items", 0, "a/b~c");

        // Act
        var result = ErrorDetail.IsValidPointer(pointer);

        // Assert
        result.ShouldBeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Items[0].Name")]
    [InlineData("/a~2b")]
    [InlineData("#/a%zz")]
    [InlineData("#/a%7E2")]
    public void IsValidPointer_RejectedPointer_ThrowsNoExceptionInternally(string? pointer)
    {
        // Act
        var thrown = FirstChanceExceptionHelper.CountThrown(() => _ = ErrorDetail.IsValidPointer(pointer));

        // Assert
        thrown.ShouldBe(0);
    }

    #endregion

    #region Pointer

    // See issue #230.

    [Fact]
    public void Pointer_NamesAndIndex_JoinsThemWithSlashes()
    {
        // Act
        var pointer = ErrorDetail.Pointer("items", 0, "name");

        // Assert
        pointer.ShouldBe("/items/0/name");
    }

    [Fact]
    public void Pointer_NoSegments_ReturnsEmptyPointer()
    {
        ErrorDetail.Pointer().ShouldBe(string.Empty);
    }

    [Fact]
    public void Pointer_EmptyName_IsAValidSegment()
    {
        ErrorDetail.Pointer("").ShouldBe("/");
    }

    [Theory]
    [InlineData("a/b", "/a~1b")]
    [InlineData("a~b", "/a~0b")]
    [InlineData("~1", "/~01")]
    [InlineData("~/", "/~0~1")]
    [InlineData("a b", "/a b")]
    public void Pointer_NameWithSpecialCharacters_EscapesTildeBeforeSlash(string name, string expected)
    {
        ErrorDetail.Pointer(name).ShouldBe(expected);
    }

    [Fact]
    public void Pointer_LongIndex_IsWrittenInDecimal()
    {
        ErrorDetail.Pointer("ids", 3_000_000_000L).ShouldBe("/ids/3000000000");
    }

    [Theory]
    [InlineData("a/b")]
    [InlineData("a~b")]
    [InlineData("~1/~0")]
    public void Pointer_Result_IsAcceptedByTheConstructor(string name)
    {
        // Act
        var sut = new ErrorDetail(ErrorDetail.Pointer("items", 1, name), "Invalid.");

        // Assert
        sut.PropertyPointer.ShouldNotBeNull();
    }

    [Fact]
    public void Pointer_NullSegment_ThrowsArgumentNullException()
    {
        var exception = Record.Exception(() => ErrorDetail.Pointer("items", null!));

        exception.ShouldBeOfType<ArgumentNullException>();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Pointer_NegativeIndex_ThrowsArgumentOutOfRangeException(int index)
    {
        var exception = Record.Exception(() => ErrorDetail.Pointer("items", index));

        exception.ShouldBeOfType<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Pointer_NegativeLongIndex_ThrowsArgumentOutOfRangeException()
    {
        var exception = Record.Exception(() => ErrorDetail.Pointer("items", -1L));

        exception.ShouldBeOfType<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Pointer_SegmentOfAnotherType_ThrowsArgumentException()
    {
        var exception = Record.Exception(() => ErrorDetail.Pointer("items", 1.5));

        exception.ShouldBeOfType<ArgumentException>();
    }

    #endregion

    #region Pointer with an index of any integer type

    // See issue #236.

    [Fact]
    public void Pointer_SByteIndex_IsWrittenInDecimal()
    {
        ErrorDetail.Pointer("items", sbyte.MaxValue).ShouldBe("/items/127");
    }

    [Fact]
    public void Pointer_ByteIndex_IsWrittenInDecimal()
    {
        ErrorDetail.Pointer("items", byte.MaxValue).ShouldBe("/items/255");
    }

    [Fact]
    public void Pointer_Int16Index_IsWrittenInDecimal()
    {
        ErrorDetail.Pointer("items", short.MaxValue).ShouldBe("/items/32767");
    }

    [Fact]
    public void Pointer_UInt16Index_IsWrittenInDecimal()
    {
        ErrorDetail.Pointer("items", ushort.MaxValue).ShouldBe("/items/65535");
    }

    [Fact]
    public void Pointer_UInt32Index_IsWrittenInDecimal()
    {
        ErrorDetail.Pointer("items", uint.MaxValue).ShouldBe("/items/4294967295");
    }

    [Fact]
    public void Pointer_UInt64Index_IsWrittenInDecimal()
    {
        ErrorDetail.Pointer("items", ulong.MaxValue).ShouldBe("/items/18446744073709551615");
    }

    [Fact]
    public void Pointer_NIntIndex_IsWrittenInDecimal()
    {
        ErrorDetail.Pointer("items", (nint)42).ShouldBe("/items/42");
    }

    [Fact]
    public void Pointer_NUIntIndex_IsWrittenInDecimal()
    {
        ErrorDetail.Pointer("items", (nuint)42).ShouldBe("/items/42");
    }

    [Fact]
    public void Pointer_NegativeSByteIndex_ThrowsArgumentOutOfRangeException()
    {
        var exception = Record.Exception(() => ErrorDetail.Pointer("items", (sbyte)-1));

        exception.ShouldBeOfType<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Pointer_NegativeInt16Index_ThrowsArgumentOutOfRangeException()
    {
        var exception = Record.Exception(() => ErrorDetail.Pointer("items", (short)-1));

        exception.ShouldBeOfType<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Pointer_NegativeNIntIndex_ThrowsArgumentOutOfRangeException()
    {
        var exception = Record.Exception(() => ErrorDetail.Pointer("items", (nint)(-1)));

        exception.ShouldBeOfType<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Pointer_CharSegment_ThrowsArgumentExceptionThatNamesTheType()
    {
        // Arrange
        const string ExpectedMessage = "A segment of a JSON Pointer must be a string or an integer (e.g., an int or a long), not ‘System.Char’. "
            + "(Parameter 'segments')";

        // Act
        var exception = Record.Exception(() => ErrorDetail.Pointer("items", '1'));

        // Assert
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.Message.ShouldBe(ExpectedMessage);
    }

    [Fact]
    public void Pointer_EnumSegment_ThrowsArgumentException()
    {
        var exception = Record.Exception(() => ErrorDetail.Pointer("items", ErrorCategory.Validation));

        exception.ShouldBeOfType<ArgumentException>();
    }

    [Fact]
    public void Pointer_Int128Segment_ThrowsArgumentException()
    {
        var exception = Record.Exception(() => ErrorDetail.Pointer("items", (Int128)1));

        exception.ShouldBeOfType<ArgumentException>();
    }

    #endregion

    #region Pointer with a collection

    // See issue #364.

    [Fact]
    public void Pointer_ListOfObjects_JoinsItsElements()
    {
        // Arrange
        var segments = new List<object> { "items", 0, "name" };

        // Act
        var pointer = ErrorDetail.Pointer(segments);

        // Assert
        pointer.ShouldBe("/items/0/name");
    }

    [Fact]
    public void Pointer_SequenceOfObjects_JoinsItsElements()
    {
        // Arrange
        var segments = new List<object> { "items", 0, "name" }.Where(segment => segment is not null);

        // Act
        var pointer = ErrorDetail.Pointer(segments);

        // Assert
        pointer.ShouldBe("/items/0/name");
    }

    [Fact]
    public void Pointer_ListOfStrings_JoinsTheNames()
    {
        // Arrange
        var names = new List<string> { "address", "city" };

        // Act
        var pointer = ErrorDetail.Pointer(names);

        // Assert
        pointer.ShouldBe("/address/city");
    }

    [Fact]
    public void Pointer_ImmutableArrayOfObjects_JoinsItsElements()
    {
        // Arrange
        var segments = ImmutableArray.Create<object>("items", 1L);

        // Act
        var pointer = ErrorDetail.Pointer(segments);

        // Assert
        pointer.ShouldBe("/items/1");
    }

    [Fact]
    public void Pointer_EmptyCollection_ReturnsEmptyPointer()
    {
        ErrorDetail.Pointer(new List<object>()).ShouldBe(string.Empty);
    }

    [Fact]
    public void Pointer_CollectionWithSpecialCharacters_EscapesTheNames()
    {
        // Arrange
        var names = new List<string> { "a/b", "~1" };

        // Act
        var pointer = ErrorDetail.Pointer(names);

        // Assert
        pointer.ShouldBe("/a~1b/~01");
    }

    [Fact]
    public void Pointer_Sequence_IsEnumeratedOnce()
    {
        // Arrange
        var enumerations = 0;
        IEnumerable<object> Segments()
        {
            enumerations++;
            yield return "items";
            yield return 0;
        }

        // Act
        _ = ErrorDetail.Pointer(Segments());

        // Assert
        enumerations.ShouldBe(1);
    }

    [Fact]
    public void Pointer_NullCollection_ThrowsArgumentNullException()
    {
        // Act
        var exception = Record.Exception(() => ErrorDetail.Pointer((IEnumerable<object>)null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>();
        var argumentException = exception as ArgumentNullException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("segments");
    }

    [Fact]
    public void Pointer_CollectionWithNullSegment_ThrowsArgumentNullException()
    {
        // Arrange
        var segments = new List<object> { "items", null! };

        // Act
        var exception = Record.Exception(() => ErrorDetail.Pointer(segments));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>();
    }

    [Fact]
    public void Pointer_CollectionWithNegativeIndex_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var segments = new List<object> { "items", -1 };

        // Act
        var exception = Record.Exception(() => ErrorDetail.Pointer(segments));

        // Assert
        exception.ShouldBeOfType<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Pointer_CollectionWithSegmentOfAnotherType_ThrowsArgumentException()
    {
        // Arrange
        var segments = new List<object> { "items", 1.5 };

        // Act
        var exception = Record.Exception(() => ErrorDetail.Pointer(segments));

        // Assert
        exception.ShouldBeOfType<ArgumentException>();
    }

    [Fact]
    public void Pointer_ListOfIntegersAsOneSegment_ThrowsArgumentExceptionThatShowsHowToSpreadIt()
    {
        // Arrange
        var indexes = new List<int> { 1, 2 };
        const string ExpectedMessage = "A segment of a JSON Pointer must be a string or an integer (e.g., an int or a long), not "
            + "‘System.Collections.Generic.List`1[System.Int32]’. " + SpreadHint;

        // Act
        var exception = Record.Exception(() => ErrorDetail.Pointer(indexes));

        // Assert
        exception.ShouldBeOfType<ArgumentException>();
        exception.Message.ShouldBe(ExpectedMessage);
    }

    [Fact]
    public void Pointer_ArrayOfIntegersAsOneSegment_ThrowsArgumentExceptionThatShowsHowToSpreadIt()
    {
        // Arrange
        var indexes = new[] { 1, 2 };
        const string ExpectedMessage = "A segment of a JSON Pointer must be a string or an integer (e.g., an int or a long), not "
            + "‘System.Int32[]’. " + SpreadHint;

        // Act
        var exception = Record.Exception(() => ErrorDetail.Pointer(indexes));

        // Assert
        exception.ShouldBeOfType<ArgumentException>();
        exception.Message.ShouldBe(ExpectedMessage);
    }

    [Fact]
    public void Pointer_CollectionAfterAName_ThrowsArgumentExceptionThatShowsHowToSpreadIt()
    {
        // Arrange
        var path = new List<object> { 0, "name" };
        const string ExpectedMessage = "A segment of a JSON Pointer must be a string or an integer (e.g., an int or a long), not "
            + "‘System.Collections.Generic.List`1[System.Object]’. " + SpreadHint;

        // Act
        var exception = Record.Exception(() => ErrorDetail.Pointer("items", path));

        // Assert
        exception.ShouldBeOfType<ArgumentException>();
        exception.Message.ShouldBe(ExpectedMessage);
    }

    #endregion
}
