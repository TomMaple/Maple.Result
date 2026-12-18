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
///     A public extension item that writes the same member as <see cref="QuotaDetails" />, <c>quota</c>.
/// </summary>
internal sealed record QuotaSummary(string Text) : IPublicJsonErrorExtension<QuotaSummary>
{
    public static JsonTypeInfo<QuotaSummary> JsonTypeInfo => ErrorExtensionJsonContext.Default.QuotaSummary;

    public static string MemberName => "quota";
}
