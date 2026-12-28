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
using System.Runtime.CompilerServices;

namespace Maple.Results;

/// <summary>
///     Extension methods of <see cref="Error" /> and <see cref="ErrorBuilder" /> that read and change the metadata of an error: the values
///     of its <see cref="Metadata" /> item, e.g., <c>error.WithMetadata("limit", 100)</c>.
/// </summary>
/// <remarks>
///     Every value is part of the response that tells a client about the error; a value that must stay inside the service goes to the
///     internal metadata (<see cref="InternalMetadataExtensions" />).
/// </remarks>
public static class MetadataExtensions
{
    /// <summary>
    ///     The members that read and change the metadata of an <see cref="Error" />.
    /// </summary>
    /// <param name="error">The error.</param>
    extension(Error error)
    {
        /// <summary>
        ///     Gets the metadata of the error: the values of its <see cref="Metadata" /> item by their keys.
        /// </summary>
        /// <returns>
        ///     The values as they were given, in which a key is found whatever its case; an empty dictionary if the error has none.
        /// </returns>
        /// <exception cref="ArgumentNullException">If the <paramref name="error" /> is <see langword="null" />.</exception>
        public IReadOnlyDictionary<string, object?> GetMetadata()
        {
            ArgumentNullException.ThrowIfNull(error);

            return MetadataErrorExtensionHelper.GetValues<Metadata>(error);
        }

        /// <summary>
        ///     Reads the value of a key of the metadata as a <typeparamref name="T" />.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         A value that is a <typeparamref name="T" /> is returned as it is, e.g., an object of a type of the application, or any
        ///         value as an <see cref="object" />.
        ///     </para>
        ///     <para>
        ///         A value of another type is converted, so that a value that was read from a response is read too: a number as any
        ///         numeric type that holds it without a loss (e.g., an <see cref="int" /> as a <see cref="long" />), a text also as the
        ///         type whose invariant format it has (a <see cref="char" />, a <see cref="DateTimeOffset" />, a <see cref="DateTime" />,
        ///         a <see cref="DateOnly" />, a <see cref="TimeOnly" />, a <see cref="TimeSpan" /> or a <see cref="Guid" />) and such a
        ///         value as its text, a list as an <see cref="IReadOnlyList{T}" /> of <see cref="object" />, and a dictionary with text
        ///         keys as an <see cref="IReadOnlyDictionary{TKey, TValue}" /> of <see cref="string" /> and <see cref="object" />, both
        ///         with plain values. A value type is also read as its nullable form.
        ///     </para>
        ///     <para>
        ///         An enum is read from the name of a member, in any case, and from its number, and it is converted to its name as a
        ///         text. An <see cref="UnresolvedMetadataValue" /> is converted as its text is.
        ///     </para>
        ///     <para>
        ///         A number is never read as a text, and a text of digits never as a number. A <see langword="null" /> is not read.
        ///     </para>
        /// </remarks>
        /// <typeparam name="T">The type to read the value as.</typeparam>
        /// <param name="key">The key, which is found whatever its case.</param>
        /// <param name="value">
        ///     The value, or the default of <typeparamref name="T" /> if the metadata has no value under the <paramref name="key" /> or the
        ///     value cannot be read as a <typeparamref name="T" />.
        /// </param>
        /// <returns><see langword="true" /> if the value was read; otherwise, <see langword="false" />.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="error" /> or the <paramref name="key" /> is <see langword="null" />.
        /// </exception>
        public bool TryGetMetadata<T>(string key, [MaybeNullWhen(false)] out T value)
        {
            ArgumentNullException.ThrowIfNull(error);
            ArgumentNullException.ThrowIfNull(key);

            return MetadataErrorExtensionHelper.TryGet<Metadata, T>(error, key, out value);
        }

        /// <summary>
        ///     Returns a copy of the error with the <paramref name="value" /> under the <paramref name="key" /> of its metadata.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Any key is stored, so that adding a value never throws while a failure is handled; a package that writes a response
        ///         leaves out a member that the response cannot have (e.g., a blank key, or the name of a standard member such as
        ///         <c>type</c>).
        ///     </para>
        ///     <para>
        ///         A value of any type is stored, as it is. Which types are written, and how values are compared, is described with the
        ///         item: <see cref="Metadata" />.
        ///     </para>
        ///     <para>
        ///         The value takes the place of the raw member with that name (<see cref="ErrorExtensionCollection.RawMembers" />), which is
        ///         removed, and with it an item that is only read from it (e.g., the <see cref="ErrorDetails" /> of a response for the key
        ///         <c>errors</c>).
        ///     </para>
        ///     <para>
        ///         Each call copies the error and the values that its metadata has so far. To set several values, pass them in one
        ///         call (the overloads that take several values), or use <see cref="Error.ToBuilder" />, which changes the values in
        ///         place and builds the error once.
        ///     </para>
        /// </remarks>
        /// <param name="key">The key. A key that differs only in case from a stored one replaces it, with its spelling.</param>
        /// <param name="value">The value, of any type.</param>
        /// <returns>A new error with the value.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="error" /> or the <paramref name="key" /> is <see langword="null" />.
        /// </exception>
        public Error WithMetadata(string key, object? value)
        {
            ArgumentNullException.ThrowIfNull(error);

            return error.ToBuilder()
                .WithMetadata(key, value)
                .Build();
        }

        /// <summary>
        ///     Returns a copy of the error with the values of a sequence under their keys of its metadata.
        /// </summary>
        /// <remarks>
        ///     <para>The error is copied once, whatever the number of values.</para>
        ///     <para>
        ///         Each value takes the place of the raw member with its name (<see cref="ErrorExtensionCollection.RawMembers" />), which is
        ///         removed, and with it an item that is only read from it (e.g., the <see cref="ErrorDetails" /> of a response for the key
        ///         <c>errors</c>).
        ///     </para>
        /// </remarks>
        /// <param name="metadata">
        ///     The keys and their values. A key that differs only in case from a stored or an earlier one replaces it, with its spelling.
        /// </param>
        /// <returns>A new error with the values.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="error" />, <paramref name="metadata" /> or one of the keys is <see langword="null" />.
        /// </exception>
        [OverloadResolutionPriority(1)]
        public Error WithMetadata(IEnumerable<KeyValuePair<string, object?>> metadata)
        {
            ArgumentNullException.ThrowIfNull(error);

            return error.ToBuilder()
                .WithMetadata(metadata)
                .Build();
        }

        /// <summary>
        ///     Returns a copy of the error with the values under their keys of its metadata, e.g.,
        ///     <c>error.WithMetadata(("limit", 100), ("unit", "reports"))</c>.
        /// </summary>
        /// <remarks>
        ///     <para>The error is copied once, whatever the number of values.</para>
        ///     <para>
        ///         Each value takes the place of the raw member with its name (<see cref="ErrorExtensionCollection.RawMembers" />), which is
        ///         removed, and with it an item that is only read from it (e.g., the <see cref="ErrorDetails" /> of a response for the key
        ///         <c>errors</c>).
        ///     </para>
        /// </remarks>
        /// <param name="metadata">
        ///     The keys and their values. A key that differs only in case from a stored or an earlier one replaces it, with its spelling.
        /// </param>
        /// <returns>A new error with the values.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="error" /> or one of the keys is <see langword="null" />.
        /// </exception>
        public Error WithMetadata(params ReadOnlySpan<(string Key, object? Value)> metadata)
        {
            ArgumentNullException.ThrowIfNull(error);

            return error.ToBuilder()
                .WithMetadata(metadata)
                .Build();
        }

        /// <summary>
        ///     Returns a copy of the error without metadata: without its <see cref="Metadata" /> item.
        /// </summary>
        /// <remarks>
        ///     The metadata is also read from the <see cref="ErrorExtensionCollection.RawMembers" />, so all of them are removed too, and with
        ///     them every other item that is only read from a raw member (e.g., the <see cref="ErrorDetails" /> of a response).
        /// </remarks>
        /// <returns>A new error without metadata.</returns>
        /// <exception cref="ArgumentNullException">If the <paramref name="error" /> is <see langword="null" />.</exception>
        public Error WithoutMetadata()
        {
            ArgumentNullException.ThrowIfNull(error);

            return error.Without<Metadata>();
        }

        /// <summary>
        ///     Returns a copy of the error without the value of the <paramref name="key" /> of its metadata.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         The raw member with that name (<see cref="ErrorExtensionCollection.RawMembers" />) is removed too, and with it an item that is
        ///         only read from it (e.g., the <see cref="ErrorDetails" /> of a response for the key <c>errors</c>).
        ///     </para>
        ///     <para>
        ///         Each call copies the error and its metadata. To change several values, use <see cref="Error.ToBuilder" />, which changes
        ///         them in place and builds the error once.
        ///     </para>
        /// </remarks>
        /// <param name="key">The key, which is found whatever its case.</param>
        /// <returns>A new error without the value; an equal error if the metadata has no value under the <paramref name="key" />.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="error" /> or the <paramref name="key" /> is <see langword="null" />.
        /// </exception>
        public Error WithoutMetadata(string key)
        {
            ArgumentNullException.ThrowIfNull(error);

            return error.ToBuilder()
                .WithoutMetadata(key)
                .Build();
        }
    }

    /// <summary>
    ///     The members that change the metadata of the error that an <see cref="ErrorBuilder" /> builds.
    /// </summary>
    /// <param name="builder">The builder.</param>
    extension(ErrorBuilder builder)
    {
        /// <summary>
        ///     Adds the <paramref name="value" /> under the <paramref name="key" /> of the metadata, unless the metadata has the key.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Use it for a default that must not replace what another layer or another service has set. The key is there when
        ///         <see cref="GetMetadata" /> of the built error would have it, also when it is only read from the
        ///         <see cref="ErrorExtensionCollection.RawMembers" /> or when its value is <see langword="null" />.
        ///     </para>
        ///     <para>
        ///         Unlike <see cref="ErrorBuilder.TryAdd{T}" /> with a <see cref="Metadata" /> item, it looks only for the key, so the other
        ///         values are kept and do not keep it from being added. A value is added as <c>WithMetadata</c> adds it.
        ///     </para>
        /// </remarks>
        /// <param name="key">The key, which is found whatever its case.</param>
        /// <param name="value">The value, of any type. It is stored as it is.</param>
        /// <returns>
        ///     <see langword="true" /> if the value was added; <see langword="false" /> if the metadata has the key, and then nothing is changed.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="builder" /> or the <paramref name="key" /> is <see langword="null" />.
        /// </exception>
        public bool TryAddMetadata(string key, object? value)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(key);

            return MetadataErrorExtensionHelper.TryAdd<Metadata>(builder, key, value);
        }

        /// <summary>
        ///     Sets the <paramref name="value" /> under the <paramref name="key" /> of the metadata.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Any key is stored, so that adding a value never throws while a failure is handled; a package that writes a response
        ///         leaves out a member that the response cannot have (e.g., a blank key, or the name of a standard member such as
        ///         <c>type</c>).
        ///     </para>
        ///     <para>
        ///         The value takes the place of the raw member with that name (<see cref="ErrorExtensionCollection.RawMembers" />), which is
        ///         removed, and with it an item that is only read from it (e.g., the <see cref="ErrorDetails" /> of a response for the key
        ///         <c>errors</c>).
        ///     </para>
        /// </remarks>
        /// <param name="key">The key. A key that differs only in case from a stored one replaces it, with its spelling.</param>
        /// <param name="value">The value, of any type. It is stored as it is.</param>
        /// <returns>The same builder.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="builder" /> or the <paramref name="key" /> is <see langword="null" />.
        /// </exception>
        public ErrorBuilder WithMetadata(string key, object? value)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(key);

            MetadataErrorExtensionHelper.Set<Metadata>(builder, key, value);

            return builder;
        }

        /// <summary>
        ///     Sets the values of a sequence under their keys of the metadata.
        /// </summary>
        /// <remarks>
        ///     Each value takes the place of the raw member with its name (<see cref="ErrorExtensionCollection.RawMembers" />), which is
        ///     removed, and with it an item that is only read from it (e.g., the <see cref="ErrorDetails" /> of a response for the key
        ///     <c>errors</c>).
        /// </remarks>
        /// <param name="metadata">
        ///     The keys and their values. A key that differs only in case from a stored or an earlier one replaces it, with its spelling.
        /// </param>
        /// <returns>The same builder.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="builder" />, <paramref name="metadata" /> or one of the keys is <see langword="null" />; no value
        ///     is set then.
        /// </exception>
        [OverloadResolutionPriority(1)]
        public ErrorBuilder WithMetadata(IEnumerable<KeyValuePair<string, object?>> metadata)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(metadata);

            MetadataErrorExtensionHelper.SetAll<Metadata>(builder, metadata, nameof(metadata));

            return builder;
        }

        /// <summary>
        ///     Sets the values under their keys of the metadata, e.g., <c>builder.WithMetadata(("limit", 100), ("unit", "reports"))</c>.
        /// </summary>
        /// <remarks>
        ///     Each value takes the place of the raw member with its name (<see cref="ErrorExtensionCollection.RawMembers" />), which is
        ///     removed, and with it an item that is only read from it (e.g., the <see cref="ErrorDetails" /> of a response for the key
        ///     <c>errors</c>).
        /// </remarks>
        /// <param name="metadata">
        ///     The keys and their values. A key that differs only in case from a stored or an earlier one replaces it, with its spelling.
        /// </param>
        /// <returns>The same builder.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="builder" /> or one of the keys is <see langword="null" />; no value is set then.
        /// </exception>
        public ErrorBuilder WithMetadata(params ReadOnlySpan<(string Key, object? Value)> metadata)
        {
            ArgumentNullException.ThrowIfNull(builder);

            MetadataErrorExtensionHelper.SetAll<Metadata>(builder, metadata, nameof(metadata));

            return builder;
        }

        /// <summary>
        ///     Removes the metadata: the <see cref="Metadata" /> item.
        /// </summary>
        /// <remarks>
        ///     The metadata is also read from the <see cref="ErrorExtensionCollection.RawMembers" />, so all of them are removed too, and with
        ///     them every other item that is only read from a raw member (e.g., the <see cref="ErrorDetails" /> of a response).
        /// </remarks>
        /// <returns>The same builder.</returns>
        /// <exception cref="ArgumentNullException">If the <paramref name="builder" /> is <see langword="null" />.</exception>
        public ErrorBuilder WithoutMetadata()
        {
            ArgumentNullException.ThrowIfNull(builder);

            return builder.Remove<Metadata>();
        }

        /// <summary>
        ///     Removes the value of the <paramref name="key" /> of the metadata.
        /// </summary>
        /// <remarks>
        ///     The raw member with that name (<see cref="ErrorExtensionCollection.RawMembers" />) is removed too, and with it an item that is
        ///     only read from it (e.g., the <see cref="ErrorDetails" /> of a response for the key <c>errors</c>).
        /// </remarks>
        /// <param name="key">The key, which is found whatever its case.</param>
        /// <returns>The same builder.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="builder" /> or the <paramref name="key" /> is <see langword="null" />.
        /// </exception>
        public ErrorBuilder WithoutMetadata(string key)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(key);

            MetadataErrorExtensionHelper.Remove<Metadata>(builder, key);

            return builder;
        }
    }
}
