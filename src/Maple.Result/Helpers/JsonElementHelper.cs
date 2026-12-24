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
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace Maple.Results.Helpers;

/// <summary>
///     Handles the texts of a <see cref="JsonElement" /> that cannot be read: valid <i>JSON</i> syntax that is not valid Unicode, i.e., the
///     escape of a lone surrogate (e.g., <c>\ud800</c>) or invalid <i>UTF-8</i>.
/// </summary>
/// <remarks>
///     A <see cref="JsonDocument" /> accepts such a text, and only reading it throws an <see cref="InvalidOperationException" />.
/// </remarks>
internal static class JsonElementHelper
{
    /// <summary>
    ///     Determines whether the exception says that a text or a name of an element cannot be read.
    /// </summary>
    /// <returns>
    ///     <see langword="false" /> also for an <see cref="ObjectDisposedException" />: an element of a disposed document is a mistake of the
    ///     code that keeps it, and not a text that cannot be read.
    /// </returns>
    internal static bool IsUnreadableText(Exception exception)
    {
        return exception is InvalidOperationException and not ObjectDisposedException;
    }

    /// <summary>
    ///     Returns the text of the element as <see cref="JsonElement.ToString" /> does, or its <i>JSON</i> if it is a text that cannot be read
    ///     (e.g., <c>"\ud800"</c>, with the quotes and the escape). Invalid <i>UTF-8</i> becomes <c>U+FFFD</c>.
    /// </summary>
    internal static string ToText(JsonElement element)
    {
        try
        {
            return element.ToString();
        }
        catch (InvalidOperationException exception) when (IsUnreadableText(exception))
        {
            var json = JsonMarshal.GetRawUtf8Value(element);
            return Encoding.UTF8.GetString(json);
        }
    }

    /// <summary>
    ///     Gets the name of the member of an object.
    /// </summary>
    /// <returns><see langword="false" /> if the name cannot be read.</returns>
    internal static bool TryGetName(JsonProperty property, [NotNullWhen(true)] out string? name)
    {
        try
        {
            name = property.Name;
            return true;
        }
        catch (InvalidOperationException exception) when (IsUnreadableText(exception))
        {
            name = null;
            return false;
        }
    }
}
