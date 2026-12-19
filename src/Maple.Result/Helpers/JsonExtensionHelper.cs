// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Maple.Results.Helpers;

/// <summary>
///     Reads an extension item from its JSON without throwing for a value that is not the JSON of the item: the value can come from another
///     process, so it can be damaged or of another version.
/// </summary>
internal static class JsonExtensionHelper
{
    /// <summary>
    ///     Returns the item read from the JSON <paramref name="element" />, or <see langword="null" /> if it is not the JSON of the item.
    /// </summary>
    internal static T? Read<T>(JsonElement element, JsonTypeInfo<T> typeInfo)
        where T : class
    {
        try
        {
            return element.Deserialize(typeInfo);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>
    ///     Returns the item read from the JSON text, or <see langword="null" /> if the <paramref name="json" /> is <see langword="null" />,
    ///     is not JSON, or is not the JSON of the item.
    /// </summary>
    internal static T? Read<T>(string? json, JsonTypeInfo<T> typeInfo)
        where T : class
    {
        // A text of white space only is never JSON: it is answered here, so that no exception is thrown and caught for it.
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            return JsonSerializer.Deserialize(json, typeInfo);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
