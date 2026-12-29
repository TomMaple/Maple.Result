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
using System.Collections.Generic;

namespace Maple.Results.Tests.Unit.ErrorExtensions;

public sealed class IErrorExtensionUnitTests
{
    #region TryReadRawMembers

    [Fact]
    public void TryReadRawMembers_ItemThatIsNotPublic_ReturnsFalse()
    {
        // Arrange
        var members = new Dictionary<string, object?> { ["marker"] = "100;0" };

        // Act
        var result = TryReadRawMembers<LegacyMarker>(members, out var item);

        // Assert
        result.ShouldBeFalse();
        item.ShouldBeNull();
    }

    #endregion

    #region helper methods

    private static bool TryReadRawMembers<T>(IReadOnlyDictionary<string, object?> members, out T? item)
        where T : class, IErrorExtension<T>
    {
        return T.TryReadRawMembers(members, out item);
    }

    #endregion
}
