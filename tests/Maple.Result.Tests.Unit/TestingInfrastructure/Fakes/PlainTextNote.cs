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
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Maple.Results.Tests.Unit.TestingInfrastructure.Fakes;

/// <summary>
///     An extension item with the JSON helper that reads its value itself: the text alone, as an earlier version wrote it, or its JSON.
/// </summary>
internal sealed record PlainTextNote(string Text) : IJsonErrorExtension<PlainTextNote>
{
    public static JsonTypeInfo<PlainTextNote> JsonTypeInfo => ErrorExtensionJsonContext.Default.PlainTextNote;

    public static bool TryRead(string? value, [NotNullWhen(true)] out PlainTextNote? item)
    {
        item = null;
        if (value is null)
            return false;

        item = value.StartsWith('{')
            ? JsonSerializer.Deserialize(value, JsonTypeInfo)
            : new PlainTextNote(value);

        return item is not null;
    }
}
