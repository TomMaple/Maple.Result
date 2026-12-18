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
///     The JSON type information of the extension items of the tests.
/// </summary>
[JsonSerializable(typeof(QuotaDetails))]
[JsonSerializable(typeof(QuotaSummary))]
[JsonSerializable(typeof(TitleOverride))]
[JsonSerializable(typeof(AuditNote))]
[JsonSerializable(typeof(PlainTextNote))]
internal sealed partial class ErrorExtensionJsonContext : JsonSerializerContext;
