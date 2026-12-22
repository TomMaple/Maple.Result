// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace Maple.Results.Helpers;

// The values of the types of an application: the enums, and the types of a MetadataTypeRegistry.
internal readonly partial struct MetadataValue
{
    #region consts

    private const string EnumNumberFormat = "D";

    // The types that JSON holds as they are, and the one of a value that was not read: they are written without the name of a type of
    // their own, so they are not among the typed readers.
    private static readonly HashSet<Type> UntypedBuiltInTypes = [typeof(string), typeof(bool), typeof(JsonElement), typeof(UnresolvedMetadataValue)];

    #endregion

    /// <summary>
    ///     Determines whether the values of the type are written without a registration. An enum is not a built-in type: it is written
    ///     without a registration too, but can have one.
    /// </summary>
    internal static bool IsBuiltIn(Type type)
    {
        return UntypedBuiltInTypes.Contains(type)
            || TypedReaders.ContainsKey(type.ToString());
    }

    #region helper methods

    // The result is null for a value that is not written.
    private static MetadataValue? FromEnum(Enum value, int depth, MetadataConversion conversion)
    {
        var number = value.ToString(EnumNumberFormat);

        if (!conversion.IsTyped)
        {
            if (!TryGetEnumElement(value, conversion.Options, out var element))
                return new MetadataValue(MetadataValueKind.Number, number);

            return element is null
                ? null
                : FromElement(element.Value, depth);
        }

        var text = conversion.Registry is { WriteEnumsAsNumbers: true }
            ? number
            : value.ToString();

        var typeName = value.GetType().ToString();

        return new MetadataValue(MetadataValueKind.String, text, typeName);
    }

    private static MetadataValue? FromRegistered(object value, RegisteredMetadataType registered, int depth, bool isTyped)
    {
        if (!isTyped
            && registered.IsJson)
        {
            var element = registered.ToElement(value);

            return element is null
                ? null
                : FromElement(element.Value, depth);
        }

        var text = registered.Format(value);
        if (text is null)
            return null;

        return new MetadataValue(MetadataValueKind.String, text, registered.TypeName);
    }

    private static MetadataValue FromUnresolved(UnresolvedMetadataValue value)
    {
        return new MetadataValue(MetadataValueKind.String, value.Text, value.TypeName);
    }

    /// <summary>
    ///     Converts a value of an enum or of a registered type.
    /// </summary>
    /// <returns>
    ///     <see langword="false" /> if the value is of another type; otherwise, <see langword="true" />, with a <paramref name="result" />
    ///     of <see langword="null" /> when the value is not written.
    /// </returns>
    private static bool TryConvert(object value, int depth, MetadataConversion conversion, out MetadataValue? result)
    {
        var type = value.GetType();

        if (conversion.Registry is { } registry
            && registry.TryGet(type, out var registered))
        {
            result = FromRegistered(value, registered, depth, conversion.IsTyped);
            return true;
        }

        if (value is Enum enumValue)
        {
            result = FromEnum(enumValue, depth, conversion);
            return true;
        }

        result = null;

        return false;
    }

    /// <summary>
    ///     Writes the value as the options say. The element is <see langword="null" /> when its converter failed.
    /// </summary>
    /// <returns><see langword="false" /> if the options do not know the type of the value, or there are none.</returns>
    private static bool TryGetEnumElement(Enum value, JsonSerializerOptions? options, out JsonElement? element)
    {
        element = null;

        if (options is null)
            return false;

        try
        {
            var type = value.GetType();
            if (!options.TryGetTypeInfo(type, out var typeInfo))
                return false;

            element = JsonSerializer.SerializeToElement(value, typeInfo);
        }
        catch (Exception)
        {
            // The converter is code of the application, and an error is written while a failure is handled: the value is left out.
        }

        return true;
    }

    // An enum is read from the name of a member in any case, as a naming policy may have changed it, from several names when the enum has
    // flags, and from a number, also of a value that has no name.
    private bool TryReadEnum(Type type, [NotNullWhen(true)] out object? result)
    {
        result = null;

        if (Kind is not (MetadataValueKind.String or MetadataValueKind.Number))
            return false;

        var text = Text!;
        var isCombined = text.Contains(',');

        if (isCombined
            && !type.IsDefined(typeof(FlagsAttribute), false))
        {
            return false;
        }

        return Enum.TryParse(type, text, true, out result);
    }

    #endregion
}
