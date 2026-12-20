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

namespace Maple.Results.Tests.Unit.TestingInfrastructure.Helpers;

/// <summary>
///     Reads the extension items of the tests that are written as JSON, without throwing for a value that is not the item.
/// </summary>
internal static class JsonItemHelper
{
    internal static T? Read<T>(string? json, JsonTypeInfo<T> typeInfo)
        where T : class
    {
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

    internal static T? ReadValue<T>(object? value, JsonTypeInfo<T> typeInfo)
        where T : class
    {
        if (value is not JsonElement element)
            return null;

        try
        {
            return element.Deserialize(typeInfo);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
