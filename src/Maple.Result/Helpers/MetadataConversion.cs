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

namespace Maple.Results.Helpers;

/// <summary>
///     How the metadata values of the types of an application are converted: the enums, and the types of a registry.
/// </summary>
/// <param name="IsTyped">
///     Whether the values are written with their types, for another .NET process; otherwise, they are plain values for a response.
/// </param>
/// <param name="Registry">The registered types, or <see langword="null" /> if there are none.</param>
/// <param name="Options">The options that an enum is written with in a response, or <see langword="null" /> to write its number.</param>
internal sealed record MetadataConversion(bool IsTyped, MetadataTypeRegistry? Registry = null, JsonSerializerOptions? Options = null)
{
    #region consts

    internal static readonly MetadataConversion Plain = new(false);

    internal static readonly MetadataConversion Typed = new(true);

    #endregion
}
