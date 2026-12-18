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
///     A public extension item with the JSON helper: it writes the member <c>quota</c>.
/// </summary>
internal sealed record QuotaDetails(int Limit, int Remaining) : IPublicJsonErrorExtension<QuotaDetails>
{
    public static JsonTypeInfo<QuotaDetails> JsonTypeInfo => ErrorExtensionJsonContext.Default.QuotaDetails;

    public static string MemberName => "quota";
}
