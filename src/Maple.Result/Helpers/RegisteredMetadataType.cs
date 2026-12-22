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
using System.Text.Json;

namespace Maple.Results.Helpers;

/// <summary>
///     A type of a <see cref="MetadataTypeRegistry" />, with the functions that write and read its values. The functions are code of the
///     application: whatever they throw is a value that is not written or not read, as an error is written while a failure is handled.
/// </summary>
internal sealed class RegisteredMetadataType(
    string typeName,
    Func<object, string?> format,
    Func<string, object?> parse,
    Func<object, JsonElement>? toElement)
{
    /// <summary>
    ///     Whether the values are JSON in a response, and not a text.
    /// </summary>
    internal bool IsJson => toElement is not null;

    internal string TypeName => typeName;

    internal string? Format(object value)
    {
        try
        {
            return format(value);
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    ///     Returns the JSON of a value of a type whose values are JSON (<see cref="IsJson" />).
    /// </summary>
    internal JsonElement? ToElement(object value)
    {
        try
        {
            return toElement!(value);
        }
        catch (Exception)
        {
            return null;
        }
    }

    internal bool TryParse(string text, [NotNullWhen(true)] out object? value)
    {
        try
        {
            value = parse(text);
        }
        catch (Exception)
        {
            value = null;
        }

        return value is not null;
    }
}
