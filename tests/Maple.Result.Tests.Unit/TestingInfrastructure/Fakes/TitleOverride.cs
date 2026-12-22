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
///     A public extension item that suggests the name of a standard member of problem details, <c>title</c>.
/// </summary>
internal sealed record TitleOverride(string Text) : IPublicErrorExtension<TitleOverride>
{
    public static string MemberName => "title";

    public object GetValue()
    {
        return JsonSerializer.SerializeToElement(this, ErrorExtensionJsonContext.Default.TitleOverride);
    }

    public static bool TryRead(string? value, [NotNullWhen(true)] out TitleOverride? item)
    {
        item = JsonItemHelper.Read(value, ErrorExtensionJsonContext.Default.TitleOverride);

        return item is not null;
    }

    public static bool TryReadValue(object? value, [NotNullWhen(true)] out TitleOverride? item)
    {
        item = JsonItemHelper.ReadValue(value, ErrorExtensionJsonContext.Default.TitleOverride);

        return item is not null;
    }

    public string Write()
    {
        return JsonSerializer.Serialize(this, ErrorExtensionJsonContext.Default.TitleOverride);
    }
}
