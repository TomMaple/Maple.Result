// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

namespace Maple.Results.Helpers;

/// <summary>
///     What a <see cref="MetadataValue" /> holds.
/// </summary>
internal enum MetadataValueKind
{
    /// <summary>
    ///     No value: the value of JSON <c>null</c>, and the default of a <see cref="MetadataValue" />.
    /// </summary>
    Null,

    /// <summary>
    ///     <see langword="true" /> or <see langword="false" />.
    /// </summary>
    Boolean,

    /// <summary>
    ///     A number: an integer, or a number with a fraction or an exponent.
    /// </summary>
    Number,

    /// <summary>
    ///     A text. A character, a date, a time, a duration and an identifier are texts too.
    /// </summary>
    String,

    /// <summary>
    ///     A list of values, in their order.
    /// </summary>
    List,

    /// <summary>
    ///     An object: values by the names of its members.
    /// </summary>
    Object
}
