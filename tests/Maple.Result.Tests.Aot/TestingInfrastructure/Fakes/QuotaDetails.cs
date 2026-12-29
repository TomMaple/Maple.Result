// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace Maple.Results.Tests.Aot.TestingInfrastructure.Fakes;

/// <summary>
///     A public extension item that is written as JSON with source-generated type information, as in the guide of the errors.
/// </summary>
internal sealed record QuotaDetails(int Limit, int Remaining) : IPublicErrorExtension<QuotaDetails>
{
    #region serialization

    public object? GetValue()
    {
        return JsonSerializer.SerializeToElement(this, AppJsonContext.Default.QuotaDetails);
    }

    public static string MemberName => "quota";

    public static bool TryRead(string? value, [NotNullWhen(true)] out QuotaDetails? item)
    {
        item = null;
        if (string.IsNullOrWhiteSpace(value))
            return false;

        try
        {
            item = JsonSerializer.Deserialize(value, AppJsonContext.Default.QuotaDetails);
        }
        catch (JsonException)
        {
            // Not the JSON of the item: reading does not throw.
        }

        return item is not null;
    }

    public static bool TryReadValue(object? value, [NotNullWhen(true)] out QuotaDetails? item)
    {
        item = null;
        if (value is not JsonElement element)
            return false;

        try
        {
            item = element.Deserialize(AppJsonContext.Default.QuotaDetails);
        }
        catch (JsonException)
        {
            // Not the JSON of the item: reading does not throw.
        }

        return item is not null;
    }

    public string Write()
    {
        return JsonSerializer.Serialize(this, AppJsonContext.Default.QuotaDetails);
    }

    #endregion
}
