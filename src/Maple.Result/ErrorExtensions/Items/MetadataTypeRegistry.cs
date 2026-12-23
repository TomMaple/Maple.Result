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
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Maple.Results;

/// <summary>
///     The types of an application whose values are written when they are metadata of an <see cref="Error" />, each with the way to write a
///     value as a text and to read it back.
/// </summary>
/// <remarks>
///     <para>
///         A metadata value of any type is stored as it is. The values of the built-in types (e.g., a number, a date or a
///         <see cref="Guid" />) and of the enums are written without a registration; a value of any other type is left out, unless its type
///         is registered. A value is matched by its exact type, not by a base type or an interface.
///     </para>
///     <para>
///         The packages that serialize an error or write it as a response have a registry in their options. A library registers its types in
///         a method of its own (e.g., an extension method of the registry), which the application calls.
///     </para>
///     <para>
///         Register the types when the application starts: the registry becomes read-only when it is first used
///         (<see cref="IsReadOnly" />). A read-only registry can be used by several threads.
///     </para>
/// </remarks>
public sealed class MetadataTypeRegistry
{
    #region fields

    private readonly Dictionary<string, RegisteredMetadataType> _typesByName = new(StringComparer.Ordinal);
    private readonly Dictionary<Type, RegisteredMetadataType> _typesByType = [];

    private volatile bool _isReadOnly;
    private bool _writeEnumsAsNumbers;

    #endregion

    /// <summary>
    ///     Whether the registry can no longer be changed: after it was first used to write or read values, or after
    ///     <see cref="MakeReadOnly" />.
    /// </summary>
    public bool IsReadOnly => _isReadOnly;

    /// <summary>
    ///     Whether an enum is written for another .NET process by its number instead of its name (<see langword="false" /> by default).
    /// </summary>
    /// <remarks>
    ///     A name is read in a log, and stays right when the members are numbered again; a number stays right when a member is renamed.
    ///     <see cref="MetadataExtensions.TryGetMetadata{T}" /> reads both. A response is not affected: there, an enum is written as the
    ///     <see cref="JsonSerializerOptions" /> say (see
    ///     <see cref="Metadata.GetValue(MetadataTypeRegistry, JsonSerializerOptions)" />).
    /// </remarks>
    /// <exception cref="InvalidOperationException">If the property is set when the registry is read-only.</exception>
    public bool WriteEnumsAsNumbers
    {
        get => _writeEnumsAsNumbers;
        set
        {
            ThrowIfReadOnly();

            _writeEnumsAsNumbers = value;
        }
    }

    /// <summary>
    ///     Makes the registry read-only. Nothing happens if it is read-only already.
    /// </summary>
    public void MakeReadOnly()
    {
        _isReadOnly = true;
    }

    /// <summary>
    ///     Registers a type that formats and parses itself. Its text, in the invariant culture, is what is written.
    /// </summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <returns>This registry.</returns>
    /// <remarks>A type that is registered already gets the new registration.</remarks>
    /// <exception cref="ArgumentException">If <typeparamref name="T" /> is a built-in type, which is written without a registration.</exception>
    /// <exception cref="InvalidOperationException">If the registry is read-only.</exception>
    public MetadataTypeRegistry Register<T>()
        where T : IParsable<T>, IFormattable
    {
        return Add<T>(
            static value => ((T)value).ToString(null, CultureInfo.InvariantCulture),
            static text => T.TryParse(text, CultureInfo.InvariantCulture, out var value)
                ? value
                : null);
    }

    /// <summary>
    ///     Registers a type that is written as JSON: its JSON is a part of a response, and the text of the value for another .NET process.
    /// </summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="jsonTypeInfo">The type information, e.g., of a source-generated context, which also works under Native AOT.</param>
    /// <returns>This registry.</returns>
    /// <remarks>A type that is registered already gets the new registration.</remarks>
    /// <exception cref="ArgumentNullException">If <paramref name="jsonTypeInfo" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">If <typeparamref name="T" /> is a built-in type, which is written without a registration.</exception>
    /// <exception cref="InvalidOperationException">If the registry is read-only.</exception>
    public MetadataTypeRegistry Register<T>(JsonTypeInfo<T> jsonTypeInfo)
        where T : notnull
    {
        ArgumentNullException.ThrowIfNull(jsonTypeInfo);

        return Add<T>(
            value => JsonSerializer.Serialize((T)value, jsonTypeInfo),
            text => JsonSerializer.Deserialize(text, jsonTypeInfo),
            value => JsonSerializer.SerializeToElement((T)value, jsonTypeInfo));
    }

    /// <summary>
    ///     Registers a type with the functions that write a value as a text and read it back.
    /// </summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="format">Writes a value as a text, which does not depend on the culture of the thread.</param>
    /// <param name="parse">Reads the text of a value. It may throw for a text that it cannot read.</param>
    /// <returns>This registry.</returns>
    /// <remarks>
    ///     <para>A type that is registered already gets the new registration.</para>
    ///     <para>
    ///         An exception of a function is not passed on, as an error is written while a failure is handled: a value that cannot be
    ///         written is left out, and a text that cannot be read is an <see cref="UnresolvedMetadataValue" />.
    ///     </para>
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    ///     If <paramref name="format" /> or <paramref name="parse" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">If <typeparamref name="T" /> is a built-in type, which is written without a registration.</exception>
    /// <exception cref="InvalidOperationException">If the registry is read-only.</exception>
    public MetadataTypeRegistry Register<T>(Func<T, string> format, Func<string, T> parse)
        where T : notnull
    {
        ArgumentNullException.ThrowIfNull(format);
        ArgumentNullException.ThrowIfNull(parse);

        return Add<T>(
            value => format((T)value),
            text => parse(text));
    }

    /// <summary>
    ///     Gets the registration of the exact type.
    /// </summary>
    internal bool TryGet(Type type, [NotNullWhen(true)] out RegisteredMetadataType? registered)
    {
        return _typesByType.TryGetValue(type, out registered);
    }

    /// <summary>
    ///     Gets the registration of the type with the name, which is only compared with the names of the registered types.
    /// </summary>
    internal bool TryGet(string typeName, [NotNullWhen(true)] out RegisteredMetadataType? registered)
    {
        return _typesByName.TryGetValue(typeName, out registered);
    }

    #region helper methods

    private MetadataTypeRegistry Add<T>(Func<object, string?> format, Func<string, object?> parse, Func<object, JsonElement>? toElement = null)
    {
        ThrowIfReadOnly();

        var type = typeof(T);
        if (MetadataValue.IsBuiltIn(type))
            throw new ArgumentException($"The type {type} is a built-in type of the metadata values: it is written without a registration.");

        var typeName = type.ToString();
        var registered = new RegisteredMetadataType(typeName, format, parse, toElement);
        _typesByName[typeName] = registered;
        _typesByType[type] = registered;

        return this;
    }

    private void ThrowIfReadOnly()
    {
        if (_isReadOnly)
            throw new InvalidOperationException("The registry is read-only: register the types before it is first used.");
    }

    #endregion
}
