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

namespace Maple.Results.Tests.Unit.TestingInfrastructure.Fakes;

/// <summary>
///     An extension item that counts how often it is written.
/// </summary>
internal sealed class CountingMarker(string text) : IErrorExtension<CountingMarker>
{
    internal int WriteCount { get; private set; }

    public string Write()
    {
        WriteCount++;

        return text;
    }

    public static bool TryRead(string? value, [NotNullWhen(true)] out CountingMarker? item)
    {
        item = value is null
            ? null
            : new CountingMarker(value);

        return item is not null;
    }
}
