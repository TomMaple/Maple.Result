// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

namespace Maple.Results.Tests.Unit.TestingInfrastructure.Fakes;

/// <summary>
///     A generic type of an application.
/// </summary>
public sealed record Bracket<T>(T Value)
{
    /// <summary>
    ///     A type of an application that is nested in a generic type, so it is generic too.
    /// </summary>
    public sealed record Label(string Text);
}
