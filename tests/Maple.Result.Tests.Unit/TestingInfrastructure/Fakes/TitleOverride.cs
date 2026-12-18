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
///     A public extension item that writes a member named like a standard member of problem details, <c>title</c>.
/// </summary>
internal sealed record TitleOverride(string Text) : IPublicJsonErrorExtension<TitleOverride>
{
    public static JsonTypeInfo<TitleOverride> JsonTypeInfo => ErrorExtensionJsonContext.Default.TitleOverride;

    public static string MemberName => "title";
}
