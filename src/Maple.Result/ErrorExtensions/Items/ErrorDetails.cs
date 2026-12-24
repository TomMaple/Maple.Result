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
using Maple.Results.Http;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;

namespace Maple.Results;

/// <summary>
///     The error details of an <see cref="Error" />: the occurrences of the error, e.g., one for each property that failed a validation.
/// </summary>
/// <remarks>
///     <para>
///         This is an extension item (see <see cref="IErrorExtension" />): an error has at most one, which holds the whole list. It is
///         a public item (<see cref="IPublicErrorExtension" />): a library that builds an output from an error gets the list as plain
///         values under the suggested name <c>errors</c>, or reads <see cref="Items" /> to build its own form of them.
///     </para>
///     <para>
///         The extension members of <see cref="ErrorDetailsExtensions" /> read and change the item of an error, e.g.,
///         <c>error.WithErrorDetail("#/email", "The email is required.")</c> and <c>error.GetErrorDetails()</c>.
///     </para>
///     <para>The item is immutable.</para>
/// </remarks>
public sealed class ErrorDetails : IPublicErrorExtension<ErrorDetails>
{
    #region consts

    // The level of a template parameter in the list that the item writes: the list, its error detail, the template and the parameters
    // are above it. A parameter is converted at this level, so that whatever a response gets is also written to the text.
    private const int ParameterDepth = 5;

    #endregion

    #region fields

    // Immutable for everything that can read the item: only a builder that is its only owner adds to the list (see ErrorBuilder.GetWritable).
    private readonly List<ErrorDetail> _items;
    private readonly ReadOnlyCollection<ErrorDetail> _readOnlyItems;

    #endregion

    #region constructors

    private ErrorDetails(List<ErrorDetail> items)
    {
        _items = items;
        _readOnlyItems = new ReadOnlyCollection<ErrorDetail>(items);
    }

    #endregion

    /// <summary>
    ///     The item without error details.
    /// </summary>
    public static ErrorDetails Empty { get; } = new([]);

    /// <summary>
    ///     The error details, in the order in which they were added.
    /// </summary>
    public IReadOnlyList<ErrorDetail> Items => _readOnlyItems;

    /// <summary>
    ///     The name that the item suggests for its value: <c>errors</c> (<see cref="ProblemDetailsMembers.Errors" />).
    /// </summary>
    public static string MemberName => ProblemDetailsMembers.Errors;

    /// <summary>
    ///     Returns the error details as plain values.
    /// </summary>
    /// <remarks>
    ///     A library that builds its own form of the error details (e.g., a dictionary of the messages of each property) reads
    ///     <see cref="Items" /> instead; one that does not know the type of the item writes this list under the suggested name
    ///     (<see cref="MemberName" />).
    /// </remarks>
    /// <returns>
    ///     A read-only list with a read-only dictionary for each error detail, which has its <c>detail</c>, its <c>pointer</c> if it has
    ///     one, and its <c>detailTemplated</c> (with <c>templateId</c> and <c>params</c>) if it has one.
    /// </returns>
    public IReadOnlyList<IReadOnlyDictionary<string, object?>> GetValue()
    {
        return ToPlainList();
    }

    /// <inheritdoc />
    object? IPublicErrorExtension.GetValue()
    {
        return GetValue();
    }

    /// <summary>
    ///     Reads an item from the text that <see cref="Write" /> returned.
    /// </summary>
    /// <param name="value">The written text: a JSON array.</param>
    /// <param name="item">
    ///     The item, or <see langword="null" /> if the <paramref name="value" /> is not a JSON array of error details, or has a text that is
    ///     not valid Unicode (e.g., a lone surrogate).
    /// </param>
    /// <returns><see langword="true" /> if the item was read; otherwise, <see langword="false" />. This method never throws.</returns>
    public static bool TryRead(string? value, [NotNullWhen(true)] out ErrorDetails? item)
    {
        item = null;

        return MetadataValue.TryParse(value, out var list)
            && TryCreate(list, true, out item);
    }

    /// <summary>
    ///     Reads an item from the value that <see cref="GetValue" /> returned, e.g., the member <c>errors</c> of a response.
    /// </summary>
    /// <remarks>
    ///     The value has to be a list. An entry that has no <c>detail</c> is left out, and so is a <c>pointer</c> or a
    ///     <c>detailTemplated</c> that cannot be read: the response of another service is not trusted to follow the format. A
    ///     <see cref="System.Text.Json.JsonElement" /> that has a text that is not valid Unicode (e.g., a lone surrogate) is not read.
    /// </remarks>
    /// <param name="value">The list, with plain values or JSON elements, or a <see cref="System.Text.Json.JsonElement" /> that is an array.</param>
    /// <param name="item">The item, or <see langword="null" /> if no error detail was read.</param>
    /// <returns>
    ///     <see langword="true" /> if at least one error detail was read; otherwise, <see langword="false" />. This method never throws.
    /// </returns>
    public static bool TryReadValue(object? value, [NotNullWhen(true)] out ErrorDetails? item)
    {
        item = null;

        if (!MetadataValue.TryFromObject(value, out var list))
            return false;

        if (!TryCreate(list, false, out var read))
            return false;

        if (read.Items.Count == 0)
            return false;

        item = read;

        return true;
    }

    /// <summary>
    ///     Returns a copy of the item with the <paramref name="errorDetail" /> at the end.
    /// </summary>
    /// <param name="errorDetail">The error detail to add.</param>
    /// <returns>A new item with the error detail.</returns>
    /// <exception cref="ArgumentNullException">If the <paramref name="errorDetail" /> is <see langword="null" />.</exception>
    public ErrorDetails With(ErrorDetail errorDetail)
    {
        ArgumentNullException.ThrowIfNull(errorDetail);

        var copy = CopyOf(this);
        copy.Add(errorDetail);

        return copy;
    }

    /// <summary>
    ///     Writes the item as a text: a JSON array of the error details, in their order.
    /// </summary>
    /// <remarks>
    ///     The text is the JSON of the list that <see cref="GetValue" /> returns. An error detail is written with the names of the
    ///     format (<c>detail</c>, <c>pointer</c>, and <c>detailTemplated</c> with <c>templateId</c> and <c>params</c>). A parameter of a
    ///     template is written as JSON holds it: a number, a boolean, a text; a value of another type (e.g., an enum) is written as
    ///     its invariant text, and is a text when it is read back.
    /// </remarks>
    /// <returns>The text, which <see cref="TryRead" /> reads back.</returns>
    public string Write()
    {
        var errors = ToPlainList();
        return MetadataValue.ToJson(errors);
    }

    /// <summary>
    ///     Adds an error detail in place. Only for an item whose only owner is a builder (see <see cref="ErrorBuilder.GetWritable{T}" />).
    /// </summary>
    internal void Add(ErrorDetail errorDetail)
    {
        _items.Add(errorDetail);
    }

    /// <summary>
    ///     Creates an item with the error details of the <paramref name="source" />, which it shares no list with, and with room for one
    ///     more.
    /// </summary>
    internal static ErrorDetails CopyOf(ErrorDetails? source)
    {
        var count = source?._items.Count ?? 0;
        var items = new List<ErrorDetail>(count + 1);

        if (source is not null)
            items.AddRange(source._items);

        return new ErrorDetails(items);
    }

    #region helper methods

    private static ReadOnlyDictionary<string, object?> ToMembers(ErrorDetail errorDetail)
    {
        var members = new Dictionary<string, object?>(3, StringComparer.Ordinal) { [ProblemDetailsMembers.ErrorDetail] = errorDetail.Detail };

        if (errorDetail.PropertyPointer is not null)
            members[ProblemDetailsMembers.ErrorPointer] = errorDetail.PropertyPointer;

        if (errorDetail.DetailTemplated is not null)
            members[ProblemDetailsMembers.ErrorDetailTemplated] = ToMembers(errorDetail.DetailTemplated);

        return new ReadOnlyDictionary<string, object?>(members);
    }

    private static ReadOnlyDictionary<string, object?> ToMembers(TemplatedMessage template)
    {
        var members = new Dictionary<string, object?>(2, StringComparer.Ordinal) { [ProblemDetailsMembers.TemplateId] = template.TemplateId };

        if (template.Parameters is not null)
            members[ProblemDetailsMembers.TemplateParams] = ToPlainParameters(template.Parameters);

        return new ReadOnlyDictionary<string, object?>(members);
    }

    // The error details as plain values: the value of the item, and what its text is the JSON of.
    private ReadOnlyCollection<IReadOnlyDictionary<string, object?>> ToPlainList()
    {
        var errors = new IReadOnlyDictionary<string, object?>[_items.Count];

        for (var index = 0; index < errors.Length; index++)
            errors[index] = ToMembers(_items[index]);

        return new ReadOnlyCollection<IReadOnlyDictionary<string, object?>>(errors);
    }

    // A parameter is an object of any type. One that a response can have becomes its plain value (e.g., a date becomes its text), and
    // any other one its invariant text; an element that cannot be converted becomes its JSON.
    private static object? ToPlainParameter(object? parameter)
    {
        if (MetadataValue.TryFromObject(parameter, out var value, ParameterDepth))
            return value.ToPlainValue();

        if (parameter is JsonElement element)
            return JsonElementHelper.ToText(element);

        return Convert.ToString(parameter, CultureInfo.InvariantCulture);
    }

    private static ReadOnlyDictionary<string, object?> ToPlainParameters(IReadOnlyDictionary<string, object?> parameters)
    {
        var plain = new Dictionary<string, object?>(parameters.Count, StringComparer.Ordinal);

        foreach (var (name, parameter) in parameters)
            plain[name] = ToPlainParameter(parameter);

        return new ReadOnlyDictionary<string, object?>(plain);
    }

    private static bool TryCreate(MetadataValue list, bool isStrict, [NotNullWhen(true)] out ErrorDetails? item)
    {
        item = null;

        if (!list.TryGet<IReadOnlyList<MetadataValue>>(out var entries))
            return false;

        var items = new List<ErrorDetail>(entries.Count);

        foreach (var entry in entries)
        {
            if (TryCreateDetail(entry, isStrict, out var errorDetail))
                items.Add(errorDetail);
            else if (isStrict)
                return false;
        }

        item = new ErrorDetails(items);

        return true;
    }

    private static bool TryCreateDetail(MetadataValue entry, bool isStrict, [NotNullWhen(true)] out ErrorDetail? errorDetail)
    {
        errorDetail = null;

        if (!entry.TryGet<IReadOnlyDictionary<string, MetadataValue>>(out var members))
            return false;

        var hasDetail = TryGetText(members, ProblemDetailsMembers.ErrorDetail, out var detail, out _)
            && !string.IsNullOrWhiteSpace(detail);

        if (!hasDetail)
            return false;

        var isPointerRead = TryGetText(members, ProblemDetailsMembers.ErrorPointer, out var pointer, out var hasPointer)
            && ErrorDetail.IsValidPointer(pointer);

        var isTemplateRead = TryGetTemplate(members, out var template, out var hasTemplate);
        var isWhatWasWritten = (isPointerRead || !hasPointer)
            && (isTemplateRead || !hasTemplate);

        var isRejected = isStrict
            && !isWhatWasWritten;

        if (isRejected)
            return false;

        var validPointer = isPointerRead
            ? pointer
            : null;

        errorDetail = new ErrorDetail(validPointer, detail!, template);

        return true;
    }

    private static bool TryCreateTemplate(MetadataValue value, [NotNullWhen(true)] out TemplatedMessage? template)
    {
        template = null;

        if (!value.TryGet<IReadOnlyDictionary<string, MetadataValue>>(out var members))
            return false;

        if (!TryGetText(members, ProblemDetailsMembers.TemplateId, out var templateId, out _))
            return false;

        Dictionary<string, object?>? parameters = null;
        var hasParameters = members.TryGetValue(ProblemDetailsMembers.TemplateParams, out var parametersValue)
            && parametersValue.Kind != MetadataValueKind.Null;

        if (hasParameters)
        {
            if (!parametersValue.TryGet<IReadOnlyDictionary<string, MetadataValue>>(out var named))
                return false;

            parameters = new Dictionary<string, object?>(named.Count, StringComparer.Ordinal);

            foreach (var (name, parameter) in named)
                parameters[name] = parameter.ToPlainValue();
        }

        return TemplatedMessage.TryCreate(templateId, parameters, out template);
    }

    // hasTemplate tells whether the member is there with a value, also one that is no template.
    private static bool TryGetTemplate(IReadOnlyDictionary<string, MetadataValue> members, out TemplatedMessage? template, out bool hasTemplate)
    {
        template = null;
        hasTemplate = members.TryGetValue(ProblemDetailsMembers.ErrorDetailTemplated, out var value)
            && value.Kind != MetadataValueKind.Null;

        return hasTemplate
            && TryCreateTemplate(value, out template);
    }

    // hasMember tells whether the member is there with a value, also one that is no text.
    private static bool TryGetText(IReadOnlyDictionary<string, MetadataValue> members, string name, [NotNullWhen(true)] out string? text,
        out bool hasMember)
    {
        text = null;
        hasMember = members.TryGetValue(name, out var value)
            && value.Kind != MetadataValueKind.Null;

        return hasMember
            && value.TryGet(out text);
    }

    #endregion
}
