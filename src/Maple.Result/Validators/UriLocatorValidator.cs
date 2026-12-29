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
using System.Text.RegularExpressions;

namespace Maple.Results.Validators;

internal static class UriLocatorValidator
{
    #region consts

    // A character that RFC 3986 allows: unreserved, reserved or pct-encoded = "%" HEXDIG HEXDIG.
    private const string Character = @"(?:[A-Za-z0-9\-._~:/?\[\]@!$&'()*+,;=]|%[0-9A-Fa-f]{2})";

    private const string Message = "The URI locator is not valid. Check https://datatracker.ietf.org/doc/html/rfc3986#section-3.1 for details.";

    // new Uri trims surrounding whitespace and escapes characters such as spaces, invalid percent-encoding and non-ASCII characters,
    // but ErrorUri stores the string as passed. So the raw string must already be a valid URI: only the RFC 3986 characters
    // (unreserved, reserved and "%" as pct-encoded = "%" HEXDIG HEXDIG), and at most one "#", which starts the fragment.
    // "[" and "]" are accepted in every part, though RFC 3986 allows them only around an IP address in the host: other services write them
    // (e.g., "?ids[]=1"), and a rejected address would be lost (#442). Uri.TryCreate checks the host.
    // NonBacktracking: the value can come from another service (ErrorUri.Parse and TryParse), and this engine runs in linear time
    // whatever the pattern (#189). [GeneratedRegex] cannot be used with NonBacktracking (SYSLIB1044); revisit in .NET 12.
    private static readonly Regex RawUriPattern = new(
        "^" + Character + "+(?:#" + Character + @"*)?\z",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);

    #endregion

    /// <summary>
    ///     Whether the value is a valid absolute <c>http</c> or <c>https</c> <i>URI</i>, stored as passed.
    /// </summary>
    internal static bool IsValid(string uriLocator)
    {
        return Uri.TryCreate(uriLocator, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            && RawUriPattern.IsMatch(uriLocator);
    }

    internal static void Validate(string uriLocator)
    {
        if (!IsValid(uriLocator))
            throw new UriFormatException(Message);
    }
}
