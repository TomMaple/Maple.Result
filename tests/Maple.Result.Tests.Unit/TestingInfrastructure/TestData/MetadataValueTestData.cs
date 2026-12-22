// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System;

namespace Maple.Results.Tests.Unit.TestingInfrastructure.TestData;

/// <summary>
///     The values of the built-in types of the metadata of an error, each with the JSON that the text of a metadata item has for it.
/// </summary>
internal static class MetadataValueTestData
{
    /// <summary>
    ///     A value of each built-in type, and how the text of an item writes it.
    /// </summary>
    public static TheoryData<object?, string> WrittenValues
        => new()
        {
            { null, "null" },
            { "reports", "\"reports\"" },
            { true, "true" },
            { 'c', Typed("System.Char", "c") },
            { (sbyte)-1, Typed("System.SByte", "-1") },
            { (byte)1, Typed("System.Byte", "1") },
            { (short)-2, Typed("System.Int16", "-2") },
            { (ushort)2, Typed("System.UInt16", "2") },
            { 3, Typed("System.Int32", "3") },
            { 3u, Typed("System.UInt32", "3") },
            { -4L, Typed("System.Int64", "-4") },
            { 4ul, Typed("System.UInt64", "4") },
            { 0.5f, Typed("System.Single", "0.5") },
            { float.NegativeInfinity, Typed("System.Single", "-Infinity") },
            { 0.25, Typed("System.Double", "0.25") },
            { double.NaN, Typed("System.Double", "NaN") },
            { 12.50m, Typed("System.Decimal", "12.50") },
            { new DateTimeOffset(2026, 12, 18, 9, 30, 15, TimeSpan.FromHours(1)), Typed("System.DateTimeOffset", "2026-12-18T09:30:15+01:00") },
            { new DateTime(2026, 12, 18, 9, 30, 15, DateTimeKind.Utc), Typed("System.DateTime", "2026-12-18T09:30:15Z") },
            { new DateOnly(2026, 12, 18), Typed("System.DateOnly", "2026-12-18") },
            { new TimeOnly(9, 30), Typed("System.TimeOnly", "09:30:00") },
            { TimeSpan.FromSeconds(30), Typed("System.TimeSpan", "00:00:30") },
            { Guid.Parse("6f9619ff-8b86-d011-b42d-00c04fc964ff"), Typed("System.Guid", "6f9619ff-8b86-d011-b42d-00c04fc964ff") }
        };

    /// <summary>
    ///     Returns the JSON of a value that is written with its type.
    /// </summary>
    public static string Typed(string typeName, string text)
    {
        return $$"""{"$type":"{{typeName}}","$text":"{{text}}"}""";
    }
}
