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
///     Extension methods of <see cref="Error" /> and <see cref="ErrorBuilder" /> that read and change the internal metadata of an error: the values
///     of its <see cref="InternalMetadata" /> item, e.g., <c>error.WithInternalMetadata("upstreamStatus", 502)</c>.
/// </summary>
/// <remarks>
///     No value reaches a response; a value that a client may see goes to the metadata (<see cref="MetadataExtensions" />).
/// </remarks>
public static class InternalMetadataExtensions
{
    /// <summary>
    ///     The members that read and change the internal metadata of an <see cref="Error" />.
    /// </summary>
    /// <param name="error">The error.</param>
    extension(Error error)
    {
        /// <summary>
        ///     Gets the internal metadata of the error: the values of its <see cref="InternalMetadata" /> item by their keys.
        /// </summary>
        /// <returns>The values, in which a key is found whatever its case; an empty dictionary if the error has none.</returns>
        /// <exception cref="ArgumentNullException">If the <paramref name="error" /> is <see langword="null" />.</exception>
        public IReadOnlyDictionary<string, MetadataValue> GetInternalMetadata()
        {
            ArgumentNullException.ThrowIfNull(error);

            return MetadataItemHelper.GetValues<InternalMetadata>(error);
        }

        /// <summary>
        ///     Reads the value of a key of the internal metadata as a <typeparamref name="T" />.
        /// </summary>
        /// <remarks>
        ///     The value is read as <see cref="MetadataValue.TryGet{T}" /> reads it: a number as any numeric type that holds it, a text
        ///     also as the type whose invariant format it has (e.g., a <see cref="DateTimeOffset" /> or a <see cref="Guid" />). This is the
        ///     same before and after the error was written and read by another process.
        /// </remarks>
        /// <typeparam name="T">The type to read the value as.</typeparam>
        /// <param name="key">The key, which is found whatever its case.</param>
        /// <param name="value">
        ///     The value, or the default of <typeparamref name="T" /> if the internal metadata has no value under the <paramref name="key" /> or the
        ///     value cannot be read as a <typeparamref name="T" />.
        /// </param>
        /// <returns><see langword="true" /> if the value was read; otherwise, <see langword="false" />.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="error" /> or the <paramref name="key" /> is <see langword="null" />.
        /// </exception>
        public bool TryGetInternalMetadata<T>(string key, [MaybeNullWhen(false)] out T value)
        {
            ArgumentNullException.ThrowIfNull(error);
            ArgumentNullException.ThrowIfNull(key);

            return MetadataItemHelper.TryGet<InternalMetadata, T>(error, key, out value);
        }

        /// <summary>
        ///     Returns a copy of the error with the <paramref name="value" /> under the <paramref name="key" /> of its internal metadata.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Any key is stored, so that adding a value never throws while a failure is handled.
        ///     </para>
        ///     <para>
        ///         A value converts implicitly from a <see cref="string" />, a <see cref="bool" />, a number, a date, a time, a
        ///         <see cref="TimeSpan" /> and a <see cref="Guid" />; <see cref="MetadataValue.List(ReadOnlySpan{MetadataValue})" /> and
        ///         <see cref="MetadataValue.Object(ReadOnlySpan{ValueTuple{string, MetadataValue}})" /> create a list and an object.
        ///     </para>
        /// </remarks>
        /// <param name="key">The key. A key that differs only in case from a stored one replaces it, with its spelling.</param>
        /// <param name="value">The value.</param>
        /// <returns>A new error with the value.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="error" /> or the <paramref name="key" /> is <see langword="null" />.
        /// </exception>
        public Error WithInternalMetadata(string key, MetadataValue value)
        {
            ArgumentNullException.ThrowIfNull(error);

            return error.ToBuilder()
                .WithInternalMetadata(key, value)
                .Build();
        }

        /// <summary>
        ///     Returns a copy of the error with the values of a sequence under their keys of its internal metadata.
        /// </summary>
        /// <param name="metadata">
        ///     The keys and their values. A key that differs only in case from a stored or an earlier one replaces it, with its spelling.
        /// </param>
        /// <returns>A new error with the values.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="error" />, <paramref name="metadata" /> or one of the keys is <see langword="null" />.
        /// </exception>
        [OverloadResolutionPriority(1)]
        public Error WithInternalMetadata(IEnumerable<KeyValuePair<string, MetadataValue>> metadata)
        {
            ArgumentNullException.ThrowIfNull(error);

            return error.ToBuilder()
                .WithInternalMetadata(metadata)
                .Build();
        }

        /// <summary>
        ///     Returns a copy of the error with the values under their keys of its internal metadata, e.g.,
        ///     <c>error.WithInternalMetadata(("limit", 100), ("unit", "reports"))</c>.
        /// </summary>
        /// <param name="metadata">
        ///     The keys and their values. A key that differs only in case from a stored or an earlier one replaces it, with its spelling.
        /// </param>
        /// <returns>A new error with the values.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="error" /> or one of the keys is <see langword="null" />.
        /// </exception>
        public Error WithInternalMetadata(params ReadOnlySpan<(string Key, MetadataValue Value)> metadata)
        {
            ArgumentNullException.ThrowIfNull(error);

            return error.ToBuilder()
                .WithInternalMetadata(metadata)
                .Build();
        }

        /// <summary>
        ///     Returns a copy of the error without internal metadata: without its <see cref="InternalMetadata" /> item.
        /// </summary>
        /// <returns>A new error without internal metadata.</returns>
        /// <exception cref="ArgumentNullException">If the <paramref name="error" /> is <see langword="null" />.</exception>
        public Error WithoutInternalMetadata()
        {
            ArgumentNullException.ThrowIfNull(error);

            return error.Without<InternalMetadata>();
        }

        /// <summary>
        ///     Returns a copy of the error without the value of the <paramref name="key" /> of its internal metadata.
        /// </summary>
        /// <param name="key">The key, which is found whatever its case.</param>
        /// <returns>A new error without the value; an equal error if the internal metadata has no value under the <paramref name="key" />.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="error" /> or the <paramref name="key" /> is <see langword="null" />.
        /// </exception>
        public Error WithoutInternalMetadata(string key)
        {
            ArgumentNullException.ThrowIfNull(error);

            return error.ToBuilder()
                .WithoutInternalMetadata(key)
                .Build();
        }
    }

    /// <summary>
    ///     The members that change the internal metadata of the error that an <see cref="ErrorBuilder" /> builds.
    /// </summary>
    /// <param name="builder">The builder.</param>
    extension(ErrorBuilder builder)
    {
        /// <summary>
        ///     Sets the <paramref name="value" /> under the <paramref name="key" /> of the internal metadata.
        /// </summary>
        /// <remarks>
        ///     Any key is stored, so that adding a value never throws while a failure is handled.
        /// </remarks>
        /// <param name="key">The key. A key that differs only in case from a stored one replaces it, with its spelling.</param>
        /// <param name="value">The value.</param>
        /// <returns>The same builder.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="builder" /> or the <paramref name="key" /> is <see langword="null" />.
        /// </exception>
        public ErrorBuilder WithInternalMetadata(string key, MetadataValue value)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(key);

            MetadataItemHelper.Set<InternalMetadata>(builder, key, value);

            return builder;
        }

        /// <summary>
        ///     Sets the values of a sequence under their keys of the internal metadata.
        /// </summary>
        /// <param name="metadata">
        ///     The keys and their values. A key that differs only in case from a stored or an earlier one replaces it, with its spelling.
        /// </param>
        /// <returns>The same builder.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="builder" />, <paramref name="metadata" /> or one of the keys is <see langword="null" />; no value
        ///     is set then.
        /// </exception>
        [OverloadResolutionPriority(1)]
        public ErrorBuilder WithInternalMetadata(IEnumerable<KeyValuePair<string, MetadataValue>> metadata)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(metadata);

            MetadataItemHelper.SetAll<InternalMetadata>(builder, metadata, nameof(metadata));

            return builder;
        }

        /// <summary>
        ///     Sets the values under their keys of the internal metadata, e.g., <c>builder.WithInternalMetadata(("limit", 100), ("unit", "reports"))</c>.
        /// </summary>
        /// <param name="metadata">
        ///     The keys and their values. A key that differs only in case from a stored or an earlier one replaces it, with its spelling.
        /// </param>
        /// <returns>The same builder.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="builder" /> or one of the keys is <see langword="null" />; no value is set then.
        /// </exception>
        public ErrorBuilder WithInternalMetadata(params ReadOnlySpan<(string Key, MetadataValue Value)> metadata)
        {
            ArgumentNullException.ThrowIfNull(builder);

            MetadataItemHelper.SetAll<InternalMetadata>(builder, metadata, nameof(metadata));

            return builder;
        }

        /// <summary>
        ///     Removes the internal metadata: the <see cref="InternalMetadata" /> item.
        /// </summary>
        /// <returns>The same builder.</returns>
        /// <exception cref="ArgumentNullException">If the <paramref name="builder" /> is <see langword="null" />.</exception>
        public ErrorBuilder WithoutInternalMetadata()
        {
            ArgumentNullException.ThrowIfNull(builder);

            return builder.Remove<InternalMetadata>();
        }

        /// <summary>
        ///     Removes the value of the <paramref name="key" /> of the internal metadata.
        /// </summary>
        /// <param name="key">The key, which is found whatever its case.</param>
        /// <returns>The same builder.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="builder" /> or the <paramref name="key" /> is <see langword="null" />.
        /// </exception>
        public ErrorBuilder WithoutInternalMetadata(string key)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(key);

            MetadataItemHelper.Remove<InternalMetadata>(builder, key);

            return builder;
        }
    }
}
