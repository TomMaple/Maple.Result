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

public class IErrorExtensionUnitTests
{
    #region TryReadMembers

    [Fact]
    public void TryReadMembers_ItemThatIsNotPublic_ReturnsFalse()
    {
        // Arrange
        var members = new Dictionary<string, object?> { ["marker"] = "100;0" };

        // Act
        var result = TryReadMembers<LegacyMarker>(members, out var item);

        // Assert
        result.ShouldBeFalse();
        item.ShouldBeNull();
    }

    #endregion

    #region helper methods

    private static bool TryReadMembers<T>(IReadOnlyDictionary<string, object?> members, out T? item)
        where T : class, IErrorExtension<T>
    {
        return T.TryReadMembers(members, out item);
    }

    #endregion
}
