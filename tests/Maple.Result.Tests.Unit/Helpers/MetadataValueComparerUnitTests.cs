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
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Maple.Results.Tests.Unit.Helpers;

public sealed class MetadataValueComparerUnitTests
{
    #region Equal

    [Fact]
    public void Equal_SameInstance_ReturnsTrue()
    {
        // Arrange
        var value = new object();

        // Act
        var result = MetadataValueComparer.Equal(value, value);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void Equal_TwoNulls_ReturnsTrue()
    {
        // Act
        var result = MetadataValueComparer.Equal(null, null);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void Equal_NullAndAValue_ReturnsFalse()
    {
        // Act
        var nullFirst = MetadataValueComparer.Equal(null, "a");
        var nullSecond = MetadataValueComparer.Equal("a", null);

        // Assert
        nullFirst.ShouldBeFalse();
        nullSecond.ShouldBeFalse();
    }

    [Fact]
    public void Equal_ValuesThatEqualsFindsEqual_ReturnsTrue()
    {
        // Act
        var texts = MetadataValueComparer.Equal(new string('a', 2), new string('a', 2));
        var numbers = MetadataValueComparer.Equal(100, 100);
        var versions = MetadataValueComparer.Equal(new Version(1, 2), new Version(1, 2));

        // Assert
        texts.ShouldBeTrue();
        numbers.ShouldBeTrue();
        versions.ShouldBeTrue();
    }

    [Fact]
    public void Equal_ValuesThatEqualsFindsDifferent_ReturnsFalse()
    {
        // Act
        var texts = MetadataValueComparer.Equal("a", "A");
        var numberTypes = MetadataValueComparer.Equal(100, 100L);
        var versions = MetadataValueComparer.Equal(new Version(1, 2), new Version(1, 3));
        var instances = MetadataValueComparer.Equal(new object(), new object());

        // Assert
        texts.ShouldBeFalse();
        numberTypes.ShouldBeFalse();
        versions.ShouldBeFalse();
        instances.ShouldBeFalse();
    }

    // A text is a value, not a list of its characters.
    [Fact]
    public void Equal_TextAndTheListOfItsCharacters_ReturnsFalse()
    {
        // Act
        var textFirst = MetadataValueComparer.Equal("ab", new[] { 'a', 'b' });
        var textSecond = MetadataValueComparer.Equal(new[] { 'a', 'b' }, "ab");

        // Assert
        textFirst.ShouldBeFalse();
        textSecond.ShouldBeFalse();
    }

    [Fact]
    public void Equal_ListsOfDifferentTypesWithEqualElementsInTheSameOrder_ReturnsTrue()
    {
        // Arrange
        var array = new[] { 1, 2 };
        var list = new List<int> { 1, 2 };
        var readOnly = new ReadOnlyCollection<object?>([1, 2]);

        // Act
        var arrayAndList = MetadataValueComparer.Equal(array, list);
        var listAndReadOnly = MetadataValueComparer.Equal(list, readOnly);

        // Assert
        arrayAndList.ShouldBeTrue();
        listAndReadOnly.ShouldBeTrue();
    }

    [Fact]
    public void Equal_ListsWithAnotherCount_ReturnsFalse()
    {
        // Act
        var result = MetadataValueComparer.Equal(new[] { 1, 2 }, new[] { 1, 2, 3 });

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void Equal_ListsWithAnotherElementOrAnotherOrder_ReturnsFalse()
    {
        // Act
        var anotherElement = MetadataValueComparer.Equal(new[] { 1, 2 }, new[] { 1, 3 });
        var anotherOrder = MetadataValueComparer.Equal(new[] { 1, 2 }, new[] { 2, 1 });
        var anotherElementType = MetadataValueComparer.Equal(new[] { 1, 2 }, new[] { 1L, 2L });

        // Assert
        anotherElement.ShouldBeFalse();
        anotherOrder.ShouldBeFalse();
        anotherElementType.ShouldBeFalse();
    }

    [Fact]
    public void Equal_ListsOfListsAndDictionaries_ComparesThemByElement()
    {
        // Arrange
        var left = new object?[] { new[] { 1, 2 }, new Dictionary<string, object?> { ["a"] = null }, null };
        var equal = new List<object?> { new List<int> { 1, 2 }, new Dictionary<string, object?> { ["a"] = null }, null };
        var different = new List<object?> { new List<int> { 1, 3 }, new Dictionary<string, object?> { ["a"] = null }, null };

        // Act
        var equalResult = MetadataValueComparer.Equal(left, equal);
        var differentResult = MetadataValueComparer.Equal(left, different);

        // Assert
        equalResult.ShouldBeTrue();
        differentResult.ShouldBeFalse();
    }

    [Fact]
    public void Equal_ListAndAValueThatIsNotAList_ReturnsFalse()
    {
        // Act
        var listFirst = MetadataValueComparer.Equal(new[] { 1 }, 1);
        var listSecond = MetadataValueComparer.Equal(1, new[] { 1 });
        var listAndDictionary = MetadataValueComparer.Equal(new object[0], new Dictionary<string, object?>());
        var dictionaryAndList = MetadataValueComparer.Equal(new Dictionary<string, object?>(), new object[0]);

        // Assert
        listFirst.ShouldBeFalse();
        listSecond.ShouldBeFalse();
        listAndDictionary.ShouldBeFalse();
        dictionaryAndList.ShouldBeFalse();
    }

    [Fact]
    public void Equal_DictionariesWithEqualValuesUnderTheSameKeysInAnotherOrder_ReturnsTrue()
    {
        // Arrange
        var left = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 };
        var right = new Dictionary<string, object?> { ["b"] = 2, ["a"] = 1 };

        // Act
        var result = MetadataValueComparer.Equal(left, right);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void Equal_DictionariesWithAnotherCountKeyOrValue_ReturnsFalse()
    {
        // Arrange
        var left = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 };

        // Act
        var anotherCount = MetadataValueComparer.Equal(left, new Dictionary<string, int> { ["a"] = 1 });
        var anotherKey = MetadataValueComparer.Equal(left, new Dictionary<string, int> { ["a"] = 1, ["c"] = 2 });
        var anotherValue = MetadataValueComparer.Equal(left, new Dictionary<string, int> { ["a"] = 1, ["b"] = 3 });
        var anotherKeyType = MetadataValueComparer.Equal(left, new Dictionary<int, int> { [1] = 1, [2] = 2 });

        // Assert
        anotherCount.ShouldBeFalse();
        anotherKey.ShouldBeFalse();
        anotherValue.ShouldBeFalse();
        anotherKeyType.ShouldBeFalse();
    }

    [Fact]
    public void Equal_DictionariesWithListsAsValues_ComparesThemByElement()
    {
        // Arrange
        var left = new Dictionary<string, object?> { ["ids"] = new[] { 1, 2 } };
        var equal = new Dictionary<string, object?> { ["ids"] = new List<int> { 1, 2 } };
        var different = new Dictionary<string, object?> { ["ids"] = new List<int> { 2, 1 } };

        // Act
        var equalResult = MetadataValueComparer.Equal(left, equal);
        var differentResult = MetadataValueComparer.Equal(left, different);

        // Assert
        equalResult.ShouldBeTrue();
        differentResult.ShouldBeFalse();
    }

    // A sequence that cannot tell its count is not enumerated: it may be endless, or give its elements only once.
    [Fact]
    public void Equal_SequencesWithoutACount_ComparesThemWithEquals()
    {
        // Arrange
        var sequence = Enumerable.Range(1, 2).Where(static number => number > 0);
        var other = Enumerable.Range(1, 2).Where(static number => number > 0);

        // Act
        var result = MetadataValueComparer.Equal(sequence, other);

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void Equal_ListThatGivesFewerElementsThanItsCount_ReturnsFalse()
    {
        // Arrange
        var left = new[] { 1, 2 };
        var right = new ShortList(2, [1]);

        // Act
        var result = MetadataValueComparer.Equal(left, right);

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void Equal_ListsThatHoldThemselves_ReturnsFalse()
    {
        // Arrange
        var left = new List<object?>();
        left.Add(left);
        var right = new List<object?>();
        right.Add(right);

        // Act
        var result = MetadataValueComparer.Equal(left, right);

        // Assert
        result.ShouldBeFalse();
    }

    #endregion

    #region GetHashCode

    [Fact]
    public void GetHashCode_Null_ReturnsZero()
    {
        // Act
        var result = MetadataValueComparer.GetHashCode(null);

        // Assert
        result.ShouldBe(0);
    }

    [Fact]
    public void GetHashCode_ValueThatIsNotACollection_ReturnsItsHashCode()
    {
        // Arrange
        var value = new Version(1, 2);

        // Act
        var result = MetadataValueComparer.GetHashCode(value);

        // Assert
        result.ShouldBe(value.GetHashCode());
    }

    [Fact]
    public void GetHashCode_EqualListsOfDifferentTypes_ReturnsTheSameHashCode()
    {
        // Arrange
        var array = new object?[] { 1, "a", null, new[] { 2 } };
        var list = new List<object?> { 1, "a", null, new List<int> { 2 } };

        // Act
        var arrayHashCode = MetadataValueComparer.GetHashCode(array);
        var listHashCode = MetadataValueComparer.GetHashCode(list);

        // Assert
        arrayHashCode.ShouldBe(listHashCode);
    }

    [Fact]
    public void GetHashCode_ListsInAnotherOrder_ReturnsAnotherHashCode()
    {
        // Act
        var first = MetadataValueComparer.GetHashCode(new[] { 1, 2 });
        var second = MetadataValueComparer.GetHashCode(new[] { 2, 1 });

        // Assert
        first.ShouldNotBe(second);
    }

    [Fact]
    public void GetHashCode_EqualDictionariesInAnotherOrder_ReturnsTheSameHashCode()
    {
        // Arrange
        var left = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 };
        var right = new Dictionary<string, object?> { ["b"] = 2, ["a"] = 1 };

        // Act
        var leftHashCode = MetadataValueComparer.GetHashCode(left);
        var rightHashCode = MetadataValueComparer.GetHashCode(right);

        // Assert
        leftHashCode.ShouldBe(rightHashCode);
    }

    [Fact]
    public void GetHashCode_ListThatHoldsItself_ReturnsAHashCode()
    {
        // Arrange
        var list = new List<object?>();
        list.Add(list);

        // Act
        var exception = Record.Exception(() => MetadataValueComparer.GetHashCode(list));

        // Assert
        exception.ShouldBeNull();
    }

    #endregion

    #region nested types

    // A list that tells another count than the number of the elements that it gives, as one that is changed while it is compared.
    private sealed class ShortList(int count, object?[] elements) : ICollection
    {
        public int Count => count;

        public bool IsSynchronized => false;

        public object SyncRoot => this;

        public void CopyTo(Array array, int index)
        {
            elements.CopyTo(array, index);
        }

        public IEnumerator GetEnumerator()
        {
            return elements.GetEnumerator();
        }
    }

    #endregion
}
