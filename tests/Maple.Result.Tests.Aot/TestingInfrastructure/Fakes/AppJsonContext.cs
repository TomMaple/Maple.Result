// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System.Text.Json;
using System.Text.Json.Serialization;

namespace Maple.Results.Tests.Aot.TestingInfrastructure.Fakes;

/// <summary>
///     The type information of the types that the application writes as JSON, generated at compile time.
/// </summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(Money))]
[JsonSerializable(typeof(QuotaDetails))]
internal sealed partial class AppJsonContext : JsonSerializerContext;
