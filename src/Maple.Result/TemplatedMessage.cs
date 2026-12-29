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
using Maple.Results.Validators;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace Maple.Results;

/// <summary>
///     The structure for a templated message.
/// </summary>
/// <remarks>
///     <para>The purpose of this structure is to provide a way to generate client-side localized messages.</para>
///     <para>
///         The record is immutable: its properties are get-only, and the parameters are copied into a read-only dictionary when the instance is created,
///         so later changes to the source are not reflected. The <see cref="Parameters" /> of another message cannot change, so they are shared, not copied.
///     </para>
/// </remarks>
public sealed record TemplatedMessage
{
    #region constructors

    /// <summary>
    ///     Initializes a new instance of the <see cref="TemplatedMessage" /> record with the parameters given as key-value pairs (e.g., a dictionary).
    /// </summary>
    /// <param name="templateId">The identifier of the message template.</param>
    /// <param name="parameters">
    ///     The optional parameters (names and values) that might be required to generate a message from the template; values can be <see langword="null" />.
    ///     When <see langword="null" /> or empty, <see cref="Parameters" /> is <see langword="null" />.
    /// </param>
    /// <exception cref="ArgumentNullException">
    ///     If the <paramref name="templateId" /> or a parameter name is <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    ///     If the <paramref name="templateId" /> is empty, whitespace-only or starts or ends with white space, or a parameter name is empty,
    ///     starts or ends with white space, is repeated, or differs only in case from another parameter name.
    /// </exception>
    /// <remarks>
    ///     A <see langword="null" /> or an empty collection expression (<c>[]</c>) as the second argument binds to this constructor.
    /// </remarks>
    [OverloadResolutionPriority(1)]
    public TemplatedMessage(string templateId, IEnumerable<KeyValuePair<string, object?>>? parameters = null)
        : this(Validate(templateId, parameters, nameof(templateId), nameof(parameters)))
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="TemplatedMessage" /> record with the parameters given as name-value tuples,
    ///     e.g., <c>new TemplatedMessage("errors.length", ("min", 3), ("max", 10))</c>.
    /// </summary>
    /// <param name="templateId">The identifier of the message template.</param>
    /// <param name="parameters">
    ///     The parameters (names and values) that might be required to generate a message from the template; values can be <see langword="null" />.
    ///     When none are passed, <see cref="Parameters" /> is <see langword="null" />.
    /// </param>
    /// <exception cref="ArgumentNullException">
    ///     If the <paramref name="templateId" /> or a parameter name is <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    ///     If the <paramref name="templateId" /> is empty, whitespace-only or starts or ends with white space, or a parameter name is empty,
    ///     starts or ends with white space, is repeated, or differs only in case from another parameter name.
    /// </exception>
    public TemplatedMessage(string templateId, params ReadOnlySpan<(string Key, object? Value)> parameters)
        : this(Validate(templateId, parameters, nameof(templateId), nameof(parameters)))
    {
    }

    private TemplatedMessage(Validated validated)
    {
        TemplateId = validated.TemplateId;
        ParametersDictionary = validated.Parameters;
    }

    #endregion

    /// <summary>
    ///     The identifier of the message template (never <see langword="null" /> or empty, and without white space at the start or the end).
    /// </summary>
    public string TemplateId { get; }

    /// <summary>
    ///     The optional collection of parameters (names and values) that might be required to generate a message from the specific template.
    /// </summary>
    /// <remarks>
    ///     A read-only dictionary built from the parameters passed to the constructor, with keys compared ignoring case (in lookups, whatever the
    ///     comparer of the source); <see langword="null" /> when there are no parameters, so it is never empty. Values may be <see langword="null" />.
    ///     Two names never differ only in case (e.g., <c>Min</c> and <c>min</c>): they would be the same placeholder for a template engine that
    ///     ignores case, and the same member of <c>params</c> once a naming policy changes the case of the keys.
    /// </remarks>
    public IReadOnlyDictionary<string, object?>? Parameters => ParametersDictionary;

    internal ImmutableStringDictionary? ParametersDictionary { get; }

    #region factory methods

    /// <summary>
    ///     Tries to create a templated message with the rules of the constructor
    ///     <see cref="TemplatedMessage(string, IEnumerable{KeyValuePair{string, object}})" />.
    /// </summary>
    /// <param name="templateId">
    ///     The identifier of the message template, e.g., the <c>templateId</c> of problem details received from another service.
    /// </param>
    /// <param name="parameters">
    ///     The optional parameters (names and values); values can be <see langword="null" />. When <see langword="null" /> or empty,
    ///     <see cref="Parameters" /> is <see langword="null" />.
    /// </param>
    /// <param name="message">The created message, if the arguments are valid; otherwise, <see langword="null" />.</param>
    /// <returns>
    ///     <see langword="true" /> if the message was created; <see langword="false" /> if the <paramref name="templateId" /> is
    ///     <see langword="null" />, empty, whitespace-only or starts or ends with white space, or a parameter name is <see langword="null" />,
    ///     empty, starts or ends with white space, is repeated, or differs only in case from another parameter name.
    /// </returns>
    /// <remarks>
    ///     <para>
    ///         The identifier and the parameter names are checked together, as creating the message does, so the method creates the message
    ///         instead of only checking the arguments.
    ///     </para>
    ///     <para>
    ///         This method never throws, and rejected arguments are checked without throwing an exception internally. An exception thrown by
    ///         the enumeration of the <paramref name="parameters" /> itself is not caught.
    ///     </para>
    /// </remarks>
    public static bool TryCreate([NotNullWhen(true)] string? templateId, IEnumerable<KeyValuePair<string, object?>>? parameters,
        [NotNullWhen(true)] out TemplatedMessage? message)
    {
        message = null;

        if (!IsValidTemplateId(templateId))
            return false;

        var isCopied = TryCopyParameters(parameters, out var parametersCopy, out _);
        if (!isCopied)
            return false;

        var validated = new Validated(templateId, parametersCopy);
        message = new TemplatedMessage(validated);

        return true;
    }

    #endregion

    #region internal factory methods

    /// <summary>
    ///     Creates a templated message, reporting invalid arguments with the parameter names of the calling method.
    /// </summary>
    internal static TemplatedMessage Create(string templateId, ReadOnlySpan<(string Key, object? Value)> parameters,
        string templateIdParameterName, string parametersParameterName)
    {
        var validated = Validate(templateId, parameters, templateIdParameterName, parametersParameterName);
        return new TemplatedMessage(validated);
    }

    /// <summary>
    ///     Creates a templated message when <paramref name="templateId" /> is set;
    ///     otherwise returns <see langword="null" />, and throws if parameters were passed without a template identifier.
    /// </summary>
    internal static TemplatedMessage? CreateOptional(string? templateId,
        ReadOnlySpan<(string Key, object? Value)> parameters, string templateIdParameterName,
        string parametersParameterName)
    {
        if (templateId is not null)
            return Create(templateId, parameters, templateIdParameterName, parametersParameterName);

        if (!parameters.IsEmpty)
        {
            throw new ArgumentException(
                $"Parameters were passed without a template identifier. Set ‘{templateIdParameterName}’ or remove them.",
                parametersParameterName);
        }

        return null;
    }

    #endregion

    #region equality

    /// <summary>
    ///     Determines whether the specified <see cref="TemplatedMessage" /> is equal to the current one,
    ///     comparing the <see cref="Parameters" /> collection by its content rather than by reference.
    /// </summary>
    /// <param name="other">The <see cref="TemplatedMessage" /> to compare with the current instance.</param>
    /// <returns>
    ///     <see langword="true" /> if the specified <see cref="TemplatedMessage" /> is equal to the current one; otherwise, <see langword="false" />.
    /// </returns>
    public bool Equals(TemplatedMessage? other)
    {
        return other is not null
            && EqualityContract == other.EqualityContract
            && TemplateId == other.TemplateId
            && DictionaryHelper.Equal(ParametersDictionary, other.ParametersDictionary);
    }

    /// <summary>
    ///     Returns a hash code that is consistent with <see cref="Equals(TemplatedMessage)" />,
    ///     incorporating the content of the <see cref="Parameters" /> collection.
    /// </summary>
    /// <returns>A hash code for the current <see cref="TemplatedMessage" />.</returns>
    public override int GetHashCode()
    {
        var hashCode = new HashCode();

        hashCode.Add(EqualityContract);
        hashCode.Add(TemplateId);

        if (ParametersDictionary is not null)
        {
            var parametersHashCode = DictionaryHelper.GetHashCode(ParametersDictionary);
            hashCode.Add(parametersHashCode);
        }

        return hashCode.ToHashCode();
    }

    #endregion

    /// <summary>
    ///     Appends the members of the message to the <see cref="ToString" /> output,
    ///     writing the content of the <see cref="Parameters" /> dictionary instead of its type name.
    /// </summary>
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("TemplateId = ").Append(TemplateId);
        builder.Append(", Parameters = ");

        if (ParametersDictionary is not null)
            DictionaryHelper.Append(builder, ParametersDictionary);

        return true;
    }

    #region validation

    /// <summary>
    ///     Creates the exception for a parameter name that <c>TryCopyParameters</c> rejected.
    /// </summary>
    private static ArgumentException CreateParameterException(ParameterRejection rejection, string parameterName)
    {
        return rejection.Reason switch
        {
            ParameterRejectionReason.NullName => new ArgumentNullException(parameterName, "A parameter name must not be null."),

            ParameterRejectionReason.InvalidName => new ArgumentException(
                $"The parameter name ‘{rejection.Name}’ is empty, or starts or ends with white space. A name is not trimmed; remove the white space.",
                parameterName),

            ParameterRejectionReason.RepeatedName => new ArgumentException($"The parameter ‘{rejection.Name}’ is repeated.", parameterName),

            _ => new ArgumentException(
                $"The parameter names ‘{rejection.EarlierName}’ and ‘{rejection.Name}’ differ only in case. "
                + "Names that differ only in case would be the same placeholder and the same member of ‘params’; use one spelling.",
                parameterName)
        };
    }

    /// <summary>
    ///     Determines whether the template identifier is not <see langword="null" />, empty or whitespace-only, and does not start or end with
    ///     white space.
    /// </summary>
    private static bool IsValidTemplateId([NotNullWhen(true)] string? templateId)
    {
        return !string.IsNullOrWhiteSpace(templateId)
            && NameValidator.IsValid(templateId);
    }

    /// <summary>
    ///     Adds a parameter to the dictionary that is being built, unless its name is rejected; never throws.
    /// </summary>
    /// <remarks>
    ///     The dictionary compares the names ignoring case (#349), so a name that differs only in case from an earlier name is found with one
    ///     lookup, and the names of a message are checked in linear time. The stored spelling tells a repeated name from a name that differs
    ///     only in case: a message is created in one call and no parameter is replaced, so both are rejected.
    /// </remarks>
    private static bool TryAdd(Dictionary<string, object?> dictionary, string? key, object? value, out ParameterRejection rejection)
    {
        if (key is null)
        {
            rejection = new ParameterRejection(ParameterRejectionReason.NullName, null, null);
            return false;
        }

        if (!NameValidator.IsValid(key))
        {
            rejection = new ParameterRejection(ParameterRejectionReason.InvalidName, key, null);
            return false;
        }

        var lookup = dictionary.GetAlternateLookup<ReadOnlySpan<char>>();
        if (lookup.TryGetValue(key, out var earlierKey, out _))
        {
            var reason = string.Equals(earlierKey, key, StringComparison.Ordinal)
                ? ParameterRejectionReason.RepeatedName
                : ParameterRejectionReason.NameDifferingOnlyInCase;

            rejection = new ParameterRejection(reason, key, earlierKey);
            return false;
        }

        dictionary.Add(key, value);
        rejection = default;

        return true;
    }

    /// <summary>
    ///     Copies the parameters into a read-only dictionary (<see langword="null" /> when there are none), unless a name is rejected; never
    ///     throws, except for an exception of the enumeration of the <paramref name="parameters" /> itself.
    /// </summary>
    private static bool TryCopyParameters(IEnumerable<KeyValuePair<string, object?>>? parameters, out ImmutableStringDictionary? copy,
        out ParameterRejection rejection)
    {
        copy = null;
        rejection = default;

        if (parameters is null)
            return true;

        // The Parameters of another message, and the metadata or the raw members of an error, never change, so they are shared instead of
        // copied. No name in them is null or differs from another one only in case, but the metadata and the raw members have any other name.
        if (parameters is ImmutableStringDictionary shared)
        {
            foreach (var (key, _) in shared.Items)
            {
                if (NameValidator.IsValid(key))
                    continue;

                rejection = new ParameterRejection(ParameterRejectionReason.InvalidName, key, null);

                return false;
            }

            if (shared.Count > 0)
                copy = shared;

            return true;
        }

        // No dictionary for an empty collection; the size is known up front for most collections.
        var isCountKnown = parameters.TryGetNonEnumeratedCount(out var count);
        if (isCountKnown
            && count == 0)
        {
            return true;
        }

        Dictionary<string, object?>? dictionary = null;
        foreach (var (key, value) in parameters)
        {
            dictionary ??= new Dictionary<string, object?>(count, ImmutableStringDictionary.KeyComparer);

            var isAdded = TryAdd(dictionary, key, value, out rejection);
            if (!isAdded)
                return false;
        }

        if (dictionary is not null)
            copy = new ImmutableStringDictionary(dictionary);

        return true;
    }

    /// <summary>
    ///     Copies the parameters into a read-only dictionary (<see langword="null" /> when there are none), unless a name is rejected; never
    ///     throws.
    /// </summary>
    private static bool TryCopyParameters(ReadOnlySpan<(string Key, object? Value)> parameters, out ImmutableStringDictionary? copy,
        out ParameterRejection rejection)
    {
        copy = null;
        rejection = default;

        if (parameters.IsEmpty)
            return true;

        var dictionary = new Dictionary<string, object?>(parameters.Length, ImmutableStringDictionary.KeyComparer);
        foreach (var (key, value) in parameters)
        {
            var isAdded = TryAdd(dictionary, key, value, out rejection);
            if (!isAdded)
                return false;
        }

        copy = new ImmutableStringDictionary(dictionary);

        return true;
    }

    private static Validated Validate(string templateId, IEnumerable<KeyValuePair<string, object?>>? parameters,
        string templateIdParameterName, string parametersParameterName)
    {
        ValidateTemplateId(templateId, templateIdParameterName);

        var isCopied = TryCopyParameters(parameters, out var copy, out var rejection);
        if (!isCopied)
            throw CreateParameterException(rejection, parametersParameterName);

        return new Validated(templateId, copy);
    }

    private static Validated Validate(string templateId, ReadOnlySpan<(string Key, object? Value)> parameters,
        string templateIdParameterName, string parametersParameterName)
    {
        ValidateTemplateId(templateId, templateIdParameterName);

        var isCopied = TryCopyParameters(parameters, out var copy, out var rejection);
        if (!isCopied)
            throw CreateParameterException(rejection, parametersParameterName);

        return new Validated(templateId, copy);
    }

    /// <summary>
    ///     Throws if the template identifier is rejected by <see cref="IsValidTemplateId" />.
    /// </summary>
    private static void ValidateTemplateId(string templateId, string parameterName)
    {
        if (IsValidTemplateId(templateId))
            return;

        ArgumentException.ThrowIfNullOrWhiteSpace(templateId, parameterName);

        throw new ArgumentException(
            $"The template identifier ‘{templateId}’ starts or ends with white space. An identifier is not trimmed; remove the white space.",
            parameterName);
    }

    #endregion

    #region nested types

    /// <summary>
    ///     A rejected parameter name and the reason; <see cref="EarlierName" /> is the name that it repeats or differs from only in case.
    /// </summary>
    private readonly record struct ParameterRejection(ParameterRejectionReason Reason, string? Name, string? EarlierName);

    private enum ParameterRejectionReason
    {
        NullName,
        InvalidName,
        RepeatedName,
        NameDifferingOnlyInCase
    }

    private readonly record struct Validated(string TemplateId, ImmutableStringDictionary? Parameters);

    #endregion
}
