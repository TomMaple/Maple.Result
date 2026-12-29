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
using System.Text.Json.Serialization.Metadata;

namespace Maple.Results.Helpers;

// The values of the types of an application: the enums, and the types of a MetadataTypeRegistry.
internal readonly partial struct MetadataValue
{
    #region consts

    private const string EnumNumberFormat = "D";

    private const string ReflectionIsGuarded =
        "The call is guarded by JsonSerializer.IsReflectionEnabledByDefault, which is false in a trimmed or a Native AOT application.";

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
        var typeName = type.ToString();

        return UntypedBuiltInTypes.Contains(type)
            || TypedReaders.ContainsKey(typeName);
    }

    #region helper methods

    // The result is null for a value that is not written.
    private static MetadataValue? FromEnum(Enum value, int depth, MetadataConversion conversion)
    {
        if (!conversion.IsTyped)
            return FromPlainEnum(value, depth, conversion.Options);

        var text = conversion.Registry is { WriteEnumsAsNumbers: true }
            ? value.ToString(EnumNumberFormat)
            : value.ToString();

        var typeName = value.GetType().ToString();

        return new MetadataValue(MetadataValueKind.String, text, typeName);
    }

    // The value is what the options of the host write for the enum, or its number when they do not know its type.
    private static MetadataValue? FromPlainEnum(Enum value, int depth, JsonSerializerOptions? options)
    {
        try
        {
            var type = value.GetType();
            var typeInfo = GetTypeInfo(type, options);
            if (typeInfo is null)
            {
                var number = value.ToString(EnumNumberFormat);

                return new MetadataValue(MetadataValueKind.Number, number);
            }

            var element = JsonSerializer.SerializeToElement(value, typeInfo);

            return FromElement(element, depth);
        }
        catch (Exception)
        {
            // The converters are code of the application, and an error is written while a failure is handled: the value is left out. It
            // is not its number, as a client that expects the text of a converter could not read it.
            return null;
        }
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

    // Options without a resolver get the default one and become read-only, as when JsonSerializer uses them. Without reflection there is no
    // default one, so they know no type.
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = ReflectionIsGuarded)]
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = ReflectionIsGuarded)]
    private static JsonTypeInfo? GetTypeInfo(Type type, JsonSerializerOptions? options)
    {
        if (options is null)
            return null;

        if (options.TypeInfoResolver is null
            && JsonSerializer.IsReflectionEnabledByDefault)
        {
            options.MakeReadOnly(true);
        }

        options.TryGetTypeInfo(type, out var typeInfo);

        return typeInfo;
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
