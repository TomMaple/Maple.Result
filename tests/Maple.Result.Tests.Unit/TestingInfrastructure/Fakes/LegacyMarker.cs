// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Maple.Results.Tests.Unit.TestingInfrastructure.Fakes;

/// <summary>
///     An internal extension item with an encoding of its own (<c>100;0</c>).
/// </summary>
internal sealed record LegacyMarker(int Limit, int Remaining) : IErrorExtension<LegacyMarker>
{
    public string Write()
    {
        return string.Create(CultureInfo.InvariantCulture, $"{Limit};{Remaining}");
    }

    public static bool TryRead(string? value, [NotNullWhen(true)] out LegacyMarker? item)
    {
        item = null;

        var parts = value?.Split(';');
        if (parts is not { Length: 2 })
            return false;

        var isRead = int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var limit)
            & int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var remaining);

        if (!isRead)
            return false;

        item = new LegacyMarker(limit, remaining);

        return true;
    }
}
