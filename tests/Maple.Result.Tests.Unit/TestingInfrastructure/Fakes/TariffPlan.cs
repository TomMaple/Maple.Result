// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System.Text.Json.Serialization;

namespace Maple.Results.Tests.Unit.TestingInfrastructure.Fakes;

/// <summary>
///     A value of an application that is written as its JSON.
/// </summary>
public sealed record TariffPlan(string Name, int Limit);

/// <summary>
///     The type information of the values of the tests that are written as JSON.
/// </summary>
[JsonSerializable(typeof(Bracket<TariffPlan>))]
[JsonSerializable(typeof(TariffPlan))]
internal sealed partial class MetadataValueJsonContext : JsonSerializerContext;
