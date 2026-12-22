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
///     A generic extension item: each constructed type is an item type of its own.
/// </summary>
internal sealed record GenericMarker<TValue>(TValue Value) : IErrorExtension<GenericMarker<TValue>>
{
    public string? Write()
    {
        return Value?.ToString();
    }

    public static bool TryRead(string? value, [NotNullWhen(true)] out GenericMarker<TValue>? item)
    {
        item = null;

        return false;
    }
}
