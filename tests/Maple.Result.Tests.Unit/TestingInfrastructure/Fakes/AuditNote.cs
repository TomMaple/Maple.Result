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
///     An internal extension item that is written as JSON: no response carries it.
/// </summary>
internal sealed record AuditNote(string Text) : IErrorExtension<AuditNote>
{
    public static bool TryRead(string? value, [NotNullWhen(true)] out AuditNote? item)
    {
        item = JsonItemHelper.Read(value, ErrorExtensionJsonContext.Default.AuditNote);

        return item is not null;
    }

    public string Write()
    {
        return JsonSerializer.Serialize(this, ErrorExtensionJsonContext.Default.AuditNote);
    }
}
