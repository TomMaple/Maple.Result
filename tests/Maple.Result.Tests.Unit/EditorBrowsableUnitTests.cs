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
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace Maple.Results.Tests.Unit;

/// <summary>
///     The methods that write and read an extension item are for libraries, which call them through the interfaces: an editor does not offer
///     them after the name of an item. The members of the interfaces stay visible, for the authors of an item or of a library.
/// </summary>
public sealed class EditorBrowsableUnitTests
{
    [Theory]
    [InlineData(typeof(ErrorDetails), nameof(ErrorDetails.MemberName))]
    [InlineData(typeof(Metadata), nameof(Metadata.MemberName))]
    public void MemberName_OfItem_IsVisibleInEditors(Type itemType, string propertyName)
    {
        // Arrange
        var property = itemType.GetProperty(propertyName)!;

        // Act
        var attribute = property.GetCustomAttribute<EditorBrowsableAttribute>();

        // Assert
        attribute.ShouldBeNull();
    }

    [Theory]
    [InlineData(typeof(IErrorExtension))]
    [InlineData(typeof(IErrorExtension<>))]
    [InlineData(typeof(IPublicErrorExtension))]
    [InlineData(typeof(IPublicErrorExtension<>))]
    public void Members_OfInterface_AreVisibleInEditors(Type interfaceType)
    {
        // Arrange
        var members = interfaceType.GetMembers();

        // Act
        var hiddenMembers = members.Where(member => member.IsDefined(typeof(EditorBrowsableAttribute)));

        // Assert
        members.ShouldNotBeEmpty();
        hiddenMembers.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(typeof(ErrorDetails), nameof(ErrorDetails.GetValue), 1)]
    [InlineData(typeof(ErrorDetails), nameof(ErrorDetails.TryRead), 1)]
    [InlineData(typeof(ErrorDetails), nameof(ErrorDetails.TryReadValue), 1)]
    [InlineData(typeof(ErrorDetails), nameof(ErrorDetails.Write), 1)]
    [InlineData(typeof(InternalMetadata), nameof(InternalMetadata.TryRead), 2)]
    [InlineData(typeof(InternalMetadata), nameof(InternalMetadata.Write), 2)]
    [InlineData(typeof(Metadata), nameof(Metadata.GetValue), 2)]
    [InlineData(typeof(Metadata), nameof(Metadata.TryRead), 2)]
    [InlineData(typeof(Metadata), nameof(Metadata.TryReadValue), 1)]
    [InlineData(typeof(Metadata), nameof(Metadata.Write), 2)]
    public void Method_ThatWritesOrReadsTheItem_IsHiddenInEditorsWithEveryOverload(Type itemType, string methodName, int overloadCount)
    {
        // Arrange
        var overloads = itemType.GetMember(methodName, MemberTypes.Method, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);

        // Act
        var states = overloads.Select(method => method.GetCustomAttribute<EditorBrowsableAttribute>()?.State);

        // Assert
        states.ShouldBe(Enumerable.Repeat<EditorBrowsableState?>(EditorBrowsableState.Never, overloadCount));
    }
}
