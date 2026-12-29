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

internal static class UriUrnValidator
{
    #region consts

    // RFC 8141: f-component = fragment = *( pchar / "/" / "?" ), after a "#"
    private const string FComponent = "(?:#(?:" + PChar + "|[/?])*)?";

    private const string Message = "The URN is not valid. Check https://datatracker.ietf.org/doc/html/rfc8141#section-2 for details.";

    // RFC 8141: NID = (alphanum) 0*30(ldh) (alphanum)
    private const string Nid = "[A-Za-z0-9][A-Za-z0-9-]{0,30}[A-Za-z0-9]";

    // RFC 8141: NSS = pchar *( pchar / "/" )
    private const string Nss = PChar + "(?:" + PChar + "|/)*";

    // RFC 3986: pchar = unreserved / pct-encoded / sub-delims / ":" / "@"
    private const string PChar = @"(?:[A-Za-z0-9\-._~!$&'()*+,;=:@]|%[0-9A-Fa-f]{2})";

    // pchar without a literal "=" (a percent-encoded "%3D" stays allowed); used to end the r-component at "?=".
    private const string PCharWithoutEquals = @"(?:[A-Za-z0-9\-._~!$&'()*+,;:@]|%[0-9A-Fa-f]{2})";

    // RFC 8141: q-component = pchar *( pchar / "/" / "?" ), after a "?="
    private const string QComponent = @"(?:\?=" + PChar + "(?:" + PChar + "|[/?])*)?";

    // RFC 8141: r-component = pchar *( pchar / "/" / "?" ), after a "?+"
    // "The r-component ends with a "?=" sequence (which begins a q-component) or a "#" character" (RFC 8141, section 2.3.1), so
    // the r-component cannot contain "?=". It is written without a lookahead, which NonBacktracking does not support: a run of
    // "?" is followed by a character that is neither "?" nor "=", or ends the r-component.
    private const string RComponent = @"(?:\?\+" + PChar + "(?:" + PCharWithoutEquals + @"|/|=|\?+(?:" + PCharWithoutEquals + @"|/))*\?*)?";

    // RFC 8141: namestring    = assigned-name [ rq-components ] [ "#" f-component ]
    //           assigned-name = "urn" ":" NID ":" NSS
    //           rq-components = [ "?+" r-component ] [ "?=" q-component ]
    // The "urn" scheme is case-insensitive.
    // NonBacktracking: the value can come from another service (ErrorUri.Parse and TryParse), and this engine runs in linear time
    // whatever the pattern (#189). [GeneratedRegex] cannot be used with NonBacktracking (SYSLIB1044); revisit in .NET 12.
    private static readonly Regex UrnPattern = new(
        "^(?i:urn):" + Nid + ":" + Nss + RComponent + QComponent + FComponent + @"\z",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);

    #endregion

    /// <summary>
    ///     Whether the value matches the <i>RFC 8141</i> grammar.
    /// </summary>
    internal static bool IsValid(string urn)
    {
        return UrnPattern.IsMatch(urn);
    }

    internal static void Validate(string urn)
    {
        if (!IsValid(urn))
            throw new UriFormatException(Message);
    }
}
