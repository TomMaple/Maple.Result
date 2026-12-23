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
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Maple.Results.Tests.Unit.TestingInfrastructure.Fakes;

/// <summary>
///     A value of an application that formats and parses itself, e.g., <c>12.50 CAD</c>.
/// </summary>
public readonly record struct Money(decimal Amount, string Currency) : IParsable<Money>, IFormattable
{
    public static Money Parse(string s, IFormatProvider? provider)
    {
        return TryParse(s, provider, out var result)
            ? result
            : throw new FormatException("The text is not an amount with a currency.");
    }

    public override string ToString()
    {
        return ToString(null, null);
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        return string.Create(formatProvider, $"{Amount} {Currency}");
    }

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Money result)
    {
        result = default;

        if (s?.Split(' ') is not [var amountText, var currency]
            || !decimal.TryParse(amountText, NumberStyles.Number, provider, out var amount))
        {
            return false;
        }

        result = new Money(amount, currency);

        return true;
    }
}
