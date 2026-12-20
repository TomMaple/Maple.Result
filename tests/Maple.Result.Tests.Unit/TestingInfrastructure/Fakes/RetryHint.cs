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
///     A public extension item with a format of its own: its value is a number, under the name <c>retryAfterSeconds</c>.
/// </summary>
internal sealed record RetryHint(int Seconds) : IPublicErrorExtension<RetryHint>
{
    public static string MemberName => "retryAfterSeconds";

    public object GetValue()
    {
        return Seconds;
    }

    public string Write()
    {
        return Seconds.ToString(CultureInfo.InvariantCulture);
    }

    public static bool TryRead(string? value, [NotNullWhen(true)] out RetryHint? item)
    {
        item = int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds)
            ? new RetryHint(seconds)
            : null;

        return item is not null;
    }

    public static bool TryReadValue(object? value, [NotNullWhen(true)] out RetryHint? item)
    {
        item = value is int seconds
            ? new RetryHint(seconds)
            : null;

        return item is not null;
    }
}
