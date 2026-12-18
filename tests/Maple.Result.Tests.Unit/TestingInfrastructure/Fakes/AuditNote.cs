// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System.Text.Json.Serialization.Metadata;

namespace Maple.Results.Tests.Unit.TestingInfrastructure.Fakes;

/// <summary>
///     An internal extension item with the JSON helper: it is not written to a response.
/// </summary>
internal sealed record AuditNote(string Text) : IJsonErrorExtension<AuditNote>
{
    public static JsonTypeInfo<AuditNote> JsonTypeInfo => ErrorExtensionJsonContext.Default.AuditNote;
}
