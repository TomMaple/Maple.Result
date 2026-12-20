// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Tests.Unit.TestingInfrastructure.Helpers;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace Maple.Results.Tests.Unit.TestingInfrastructure.Fakes;

/// <summary>
///     A public extension item whose text and value are its JSON, under the name <c>quota</c>.
/// </summary>
internal sealed record QuotaDetails(int Limit, int Remaining) : IPublicErrorExtension<QuotaDetails>
{
    public static string MemberName => "quota";

    public object GetValue()
    {
        return JsonSerializer.SerializeToElement(this, ErrorExtensionJsonContext.Default.QuotaDetails);
    }

    public static bool TryRead(string? value, [NotNullWhen(true)] out QuotaDetails? item)
    {
        item = JsonItemHelper.Read(value, ErrorExtensionJsonContext.Default.QuotaDetails);

        return item is not null;
    }

    public static bool TryReadValue(object? value, [NotNullWhen(true)] out QuotaDetails? item)
    {
        item = JsonItemHelper.ReadValue(value, ErrorExtensionJsonContext.Default.QuotaDetails);

        return item is not null;
    }

    public string Write()
    {
        return JsonSerializer.Serialize(this, ErrorExtensionJsonContext.Default.QuotaDetails);
    }
}
