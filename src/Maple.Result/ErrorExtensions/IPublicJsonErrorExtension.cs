// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Helpers;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Maple.Results;

/// <summary>
///     An extension item of an <see cref="Error" /> of the type <typeparamref name="TSelf" /> that the output of a service may carry, whose
///     value is the JSON of the item: the item names its type information and its member, and the interface writes and reads it.
/// </summary>
/// <typeparam name="TSelf">The type that implements the interface.</typeparam>
/// <remarks>
///     <para>
///         The item has two members to write, <see cref="IJsonErrorExtension{TSelf}.JsonTypeInfo" /> and
///         <see cref="IPublicErrorExtension{TSelf}.MemberName" />:
///     </para>
///     <code>
///     public sealed record QuotaDetails(int Limit, int Remaining) : IPublicJsonErrorExtension&lt;QuotaDetails&gt;
///     {
///         public static JsonTypeInfo&lt;QuotaDetails&gt; JsonTypeInfo =&gt; AppJsonContext.Default.QuotaDetails;
///
///         public static string MemberName =&gt; "quota";
///     }
///     </code>
///     <para>
///         A problem details response then has the member <c>"quota": { "Limit": 100, "Remaining": 0 }</c>. The names inside the value are
///         those of the type information of the item, not of the options of the host.
///     </para>
/// </remarks>
public interface IPublicJsonErrorExtension<TSelf> : IJsonErrorExtension<TSelf>, IPublicErrorExtension<TSelf>
    where TSelf : class, IPublicJsonErrorExtension<TSelf>
{
    /// <summary>
    ///     Returns the JSON of the item.
    /// </summary>
    /// <returns>A <see cref="JsonElement" />.</returns>
    object? IPublicErrorExtension.GetValue()
    {
        var item = (TSelf)this;

        return JsonSerializer.SerializeToElement(item, TSelf.JsonTypeInfo);
    }

    /// <summary>
    ///     Creates an item from its JSON.
    /// </summary>
    /// <param name="value">The value of the member of the item.</param>
    /// <param name="item">
    ///     The item, or <see langword="null" /> if the <paramref name="value" /> is not a <see cref="JsonElement" /> with the JSON of the
    ///     item.
    /// </param>
    /// <returns><see langword="true" /> if the item was read; otherwise, <see langword="false" />.</returns>
    static bool IPublicErrorExtension<TSelf>.TryReadValue(object? value, [NotNullWhen(true)] out TSelf? item)
    {
        item = value is JsonElement element
            ? JsonExtensionHelper.Read(element, TSelf.JsonTypeInfo)
            : null;

        return item is not null;
    }
}
