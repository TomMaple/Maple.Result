// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

namespace Maple.Results.Tests.Aot.TestingInfrastructure.Fakes;

/// <summary>
///     A type of the application that is registered for the metadata with its JSON type information.
/// </summary>
internal sealed record Money(decimal Amount, string Currency);
