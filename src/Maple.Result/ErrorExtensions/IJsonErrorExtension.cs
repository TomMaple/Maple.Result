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
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Maple.Results;

/// <summary>
///     An extension item of an <see cref="Error" /> of the type <typeparamref name="TSelf" /> whose written value is its JSON: the item names its
///     type information, and the interface writes and reads it.
/// </summary>
/// <typeparam name="TSelf">The type that implements the interface.</typeparam>
/// <remarks>
///     <para>
///         The item has one member to write, <see cref="JsonTypeInfo" />:
///     </para>
///     <code>
///     public sealed record AuditNote(string Text) : IJsonErrorExtension&lt;AuditNote&gt;
///     {
///         public static JsonTypeInfo&lt;AuditNote&gt; JsonTypeInfo =&gt; AppJsonContext.Default.AuditNote;
///     }
///     </code>
///     <para>
///         The type information comes from a source-generated <see cref="System.Text.Json.Serialization.JsonSerializerContext" />, so the item
///         works in a trimmed and in a Native AOT application, and its JSON does not depend on the options of the host.
///     </para>
///     <para>
///         An item that implements only this interface is internal: no response carries it. An item that a response may carry implements
///         <see cref="IPublicJsonErrorExtension{TSelf}" />.
///     </para>
/// </remarks>
public interface IJsonErrorExtension<TSelf> : IErrorExtension<TSelf>
    where TSelf : class, IJsonErrorExtension<TSelf>
{
    /// <summary>
    ///     The JSON type information of the item, e.g., <c>AppJsonContext.Default.AuditNote</c>.
    /// </summary>
    public static abstract JsonTypeInfo<TSelf> JsonTypeInfo { get; }

    /// <summary>
    ///     Returns the JSON of the item, written with <see cref="JsonTypeInfo" />.
    /// </summary>
    /// <returns>The JSON text of the item.</returns>
    string? IErrorExtension.Write()
    {
        var item = (TSelf)this;

        return JsonSerializer.Serialize(item, TSelf.JsonTypeInfo);
    }

    /// <summary>
    ///     Creates an item from its JSON, read with <see cref="JsonTypeInfo" />.
    /// </summary>
    /// <param name="value">The JSON text of an item.</param>
    /// <param name="item">
    ///     The item, or <see langword="null" /> if the <paramref name="value" /> is <see langword="null" />, is not JSON, or is not the JSON of
    ///     the item.
    /// </param>
    /// <returns><see langword="true" /> if the item was read; otherwise, <see langword="false" />.</returns>
    static bool IErrorExtension<TSelf>.TryRead(string? value, [NotNullWhen(true)] out TSelf? item)
    {
        item = JsonExtensionHelper.Read(value, TSelf.JsonTypeInfo);

        return item is not null;
    }
}
