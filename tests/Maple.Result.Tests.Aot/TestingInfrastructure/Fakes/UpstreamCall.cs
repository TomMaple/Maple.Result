// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Maple.Results.Tests.Aot.TestingInfrastructure.Fakes;

/// <summary>
///     An internal extension item with a text format of its own, as in the guide of the errors.
/// </summary>
internal sealed record UpstreamCall(string Service, int StatusCode) : IErrorExtension<UpstreamCall>
{
    #region serialization

    public static bool TryRead(string? value, [NotNullWhen(true)] out UpstreamCall? item)
    {
        item = null;
        var parts = value?.Split(';', 2);
        if (parts is not [var code, var service]
            || !int.TryParse(code, NumberStyles.None, CultureInfo.InvariantCulture, out var statusCode))
        {
            return false;
        }

        item = new UpstreamCall(service, statusCode);

        return true;
    }

    public string Write()
    {
        return string.Create(CultureInfo.InvariantCulture, $"{StatusCode};{Service}");
    }

    #endregion
}
