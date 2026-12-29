// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

namespace Maple.Results.Tests.Aot.TestingInfrastructure.Helpers;

/// <summary>
///     Reads an error back from what it is written as, as a JSON converter does between two .NET services.
/// </summary>
internal static class RoundTripHelper
{
    /// <summary>
    ///     Builds a new error from the values of the <paramref name="error" />, with its extension items as unresolved entries: only the
    ///     name of the type and the written text of each.
    /// </summary>
    internal static Error Copy(Error error)
    {
        var builder = new ErrorBuilder(error.Category, ErrorUri.Parse(error.TypeUri.Value), error.Title)
            .WithDetail(error.Detail)
            .WithDetailTemplated(error.DetailTemplated)
            .WithInstanceUri(error.InstanceUri);

        foreach (var entry in error.Extensions.Entries)
            builder.SetUnresolved(entry.TypeName, entry.Value);

        foreach (var (name, value) in error.Extensions.RawMembers)
            builder.SetRawMember(name, value);

        return builder.Build();
    }
}
