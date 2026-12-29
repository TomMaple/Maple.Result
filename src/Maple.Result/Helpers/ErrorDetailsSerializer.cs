// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Http;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;

namespace Maple.Results.Helpers;

/// <summary>
///     Writes and reads an <see cref="ErrorDetails" /> as a list with an object for each error detail, which has its <c>detail</c>, its
///     <c>pointer</c> if it has one, and its <c>detailTemplated</c> (with <c>templateId</c> and <c>params</c>) if it has one. No value makes
///     a reader throw: it can come from another service.
/// </summary>
internal static class ErrorDetailsSerializer
{
    #region consts

    // The level of a template parameter in the list that is written: the list, its error detail, the template and the parameters are above
    // it. A parameter is converted at this level, so that whatever a response gets is also written to the text.
    private const int ParameterDepth = 5;

    #endregion

    /// <summary>
    ///     Returns the error details as plain values: the value of the item, and what its text is the JSON of.
    /// </summary>
    internal static ReadOnlyCollection<IReadOnlyDictionary<string, object?>> ToPlainList(List<ErrorDetail> items)
    {
        var errors = new IReadOnlyDictionary<string, object?>[items.Count];

        for (var index = 0; index < errors.Length; index++)
            errors[index] = ToMembers(items[index]);

        return new ReadOnlyCollection<IReadOnlyDictionary<string, object?>>(errors);
    }

    /// <summary>
    ///     Reads the text that <see cref="Write" /> returned, all or nothing: an entry that is no error detail, or has a member that is not
    ///     valid, makes the text unreadable.
    /// </summary>
    /// <returns><see langword="true" /> if the list was read, also an empty one.</returns>
    internal static bool TryRead(string? text, [NotNullWhen(true)] out List<ErrorDetail>? items)
    {
        items = null;

        return MetadataValue.TryParse(text, out var list)
            && TryCreateList(list, true, out items);
    }

    /// <summary>
    ///     Reads the value that <see cref="ToPlainList" /> returned, or what another service wrote in its place: an entry that is no error
    ///     detail is left out, and so is a pointer or a template that is not valid.
    /// </summary>
    /// <returns><see langword="true" /> if at least one error detail was read.</returns>
    internal static bool TryReadValue(object? value, [NotNullWhen(true)] out List<ErrorDetail>? items)
    {
        items = null;

        if (!MetadataValue.TryFromObject(value, out var list))
            return false;

        if (!TryCreateList(list, false, out var read))
            return false;

        if (read.Count == 0)
            return false;

        items = read;

        return true;
    }

    /// <summary>
    ///     Writes the error details as JSON: an array, in their order.
    /// </summary>
    internal static string Write(List<ErrorDetail> items)
    {
        var errors = ToPlainList(items);
        return MetadataValue.ToJson(errors);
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

    // A parameter is an object of any type. One that a response can have becomes its plain value (e.g., a date becomes its text), and
    // any other one its invariant text, or null if it throws; an element that cannot be converted becomes its JSON.
    private static object? ToPlainParameter(object? parameter)
    {
        if (MetadataValue.TryFromObject(parameter, out var value, ParameterDepth))
            return value.ToPlainValue();

        if (parameter is JsonElement element)
            return JsonElementHelper.ToText(element);

        try
        {
            return Convert.ToString(parameter, CultureInfo.InvariantCulture);
        }
        catch (Exception)
        {
            // The method is code of the application, and an error is written while a failure is handled.
            return null;
        }
    }

    private static ReadOnlyDictionary<string, object?> ToPlainParameters(IReadOnlyDictionary<string, object?> parameters)
    {
        var plain = new Dictionary<string, object?>(parameters.Count, StringComparer.Ordinal);

        foreach (var (name, parameter) in parameters)
            plain[name] = ToPlainParameter(parameter);

        return new ReadOnlyDictionary<string, object?>(plain);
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

    private static bool TryCreateList(MetadataValue list, bool isStrict, [NotNullWhen(true)] out List<ErrorDetail>? items)
    {
        items = null;

        if (!list.TryGet<IReadOnlyList<MetadataValue>>(out var entries))
            return false;

        var read = new List<ErrorDetail>(entries.Count);

        foreach (var entry in entries)
        {
            if (TryCreateDetail(entry, isStrict, out var errorDetail))
                read.Add(errorDetail);
            else if (isStrict)
                return false;
        }

        items = read;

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
